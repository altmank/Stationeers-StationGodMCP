#nullable enable

using System;
using System.IO;
using Assets.Scripts.Networking;
using Assets.Scripts.Objects;
using BepInEx;
using BepInEx.Configuration;
using HarmonyLib;
using StationeersMods.Interface;
using StationGodMCP.Api;
using StationGodMCP.Api.Shared.Game;
using Assets.Scripts;
using Assets.Scripts.GridSystem;
using Assets.Scripts.Serialization;
using StationGodMCP.Protocol;
using StationGodMCP.Pure;
using StationGodMCP.Pure.Profiling;
using StationGodMCP.Pure.Scheduling;
using StationGodMCP.Pure.Subscriptions;
using StationGodMCP.Verbs;
using UnityEngine;

namespace StationGodMCP;

/// <summary>
/// The mod: at load it checks every reflected game member (GameMembers.CheckAll), applies each Harmony patch class,
/// reads the pipe and remote settings, registers its multiplayer messages (Net/StationGodNet) and the gateway prefab.
/// Every frame on a host (NetworkManager.IsServer) it keeps the named pipe (and, when configured, the TCP transport)
/// listening and runs the queued requests on the main thread. On a client of a server it serves no requests: it shares
/// its player's view with a server that runs StationGod (ViewReporter) and draws what that server sends it.
/// </summary>
[StationeersMod(ModId, DisplayName, Version)]
public sealed class StationGodMod : ModBehaviour
{
    public const string ModId = "net.xceled.stationeers.stationgodmcp";
    public const string DisplayName = "StationGod MCP";
    public const string Version = "2.23.0";

    private static readonly DeadlineWatch Deadlines = new DeadlineWatch();

    private StationGodRequestDispatcher _dispatcher =
        new StationGodRequestDispatcher(Deadlines, new LaneScheduler(SchedulerSettings.Default, world: CallWorld));
    private Harmony? _harmony;
    private PipeListener? _pipeListener;
    private bool _pipeUnavailable;
    private string? _publishedState;
    private string _publishedWorld = string.Empty;
    private TcpAcceptor? _tcpListener;
    private RemoteSettings? _remote;
    private ServerSettings _server = ServerSettings.Defaults;
    private SubscriptionHub? _subscriptions;

    /// <summary>Real time since the mod loaded (server info runtime uptime_s).</summary>
    internal static System.Diagnostics.Stopwatch SinceLoad { get; } = System.Diagnostics.Stopwatch.StartNew();

    /// <summary>StationGod's whole Update per frame, job steps included: server info's update_ms.</summary>
    internal static UpdateStats Updates { get; } = new UpdateStats();

    /// <summary>The game's whole frame time (Time.unscaledDeltaTime) over the last 60 s: server info's game_frame_ms.</summary>
    internal static GameFrameWindow GameFrames { get; } = new GameFrameWindow();

    // The parts of Update a long frame's log line names (LongFrames, review D R-D-28).
    private const int StoresPart = 0, FactsPart = 1, WorldPart = 2, RequestsPart = 3, AfterPart = 4;

    private static readonly LongFrames LongFrameNotes = new LongFrames("world stores", "subscriptions and facts",
        "world model", "requests, slices and jobs", "previews, highlights and flight recorder");

    /// <summary>The local pipe's name, read once at load ([Pipe] Name, STATIONGODMCP_PIPE_NAME).</summary>
    internal static PipeName Pipe { get; private set; } = PipeName.Default;

    /// <summary>The overlapped pipe's connections while it listens; null otherwise.</summary>
    internal static ProtocolHost? Connections { get; private set; }

    /// <summary>The TCP listener's connections while it listens; null otherwise.</summary>
    internal static ProtocolHost? TcpConnections { get; private set; }

    /// <summary>The subscription hub once the mod has loaded (server info's per-connection counts).</summary>
    internal static SubscriptionHub? Hub { get; private set; }

    /// <summary>
    /// The resume tokens ([Server] ResumeWindowSeconds) once the mod has loaded, shared by the pipe's and TCP's hosts;
    /// WorldStores ends every held token's state on a world change.
    /// </summary>
    internal static ResumeHolds? Holds { get; private set; }

    /// <summary>
    /// The streams' held restores (hold_restore) once the mod has loaded: applied at an owner's abrupt end, cleared at a
    /// normal one, dropped on a world change (StreamStores.Main); write logic tells it each stream's last written value.
    /// </summary>
    internal static HeldRestores? Restores { get; private set; }

    /// <summary>Every open connection on the pipe and over TCP.</summary>
    internal static System.Collections.Generic.IEnumerable<StationGodMCP.Protocol.Connection> AllConnections()
    {
        if (Connections != null)
        {
            foreach (StationGodMCP.Protocol.Connection connection in Connections.Open)
            {
                yield return connection;
            }
        }

        if (TcpConnections != null)
        {
            foreach (StationGodMCP.Protocol.Connection connection in TcpConnections.Open)
            {
                yield return connection;
            }
        }
    }

    public override void OnLoaded(ContentHandler contentHandler)
    {
        base.OnLoaded(contentHandler);

        try
        {
            _harmony = new Harmony(ModId);
            GameMembers.CheckAll();
            PatchEachClass(_harmony);
            WorldModel.ThingIndex.Enable(ModId);
            WorldModel.WorldEvents.Enable(ModId);
            ConfigFile configuration = new ConfigFile(ConfigPath, true);
            Pipe = PipeSettings.Load(configuration);
            _remote = RemoteSettings.Load(configuration);
            _server = ServerSettings.Load(configuration);
            ProtocolLog.InfoSink = Log;
            ProtocolLog.WarningSink = LogWarning;
            Pure.Scheduling.WorkSteps.Long = LongWorkStep;
            ProtocolLog.ReplyWritten = MethodStats.RecordReply;
            Api.Shared.Game.Runs.LayoutSettings.Load(configuration);
            PerformanceSettings.Load(configuration);
            int? fpsCap = Pure.FrameCap.Choose(configuration.Bind("Rig", "MaxFps", Pure.FrameCap.DefaultMaxFps,
                "Limits frames per second for rendered runs, to lower the graphics card's load. Turns off vertical sync while " +
                "set. 0 = no limit. -sgfps N on the command line overrides it. Restart the game to apply.").Value,
                Environment.GetCommandLineArgs());
            if (fpsCap != null)
            {
                QualitySettings.vSyncCount = 0;
                Application.targetFrameRate = fpsCap.Value;
                Log($"Frame cap: {fpsCap.Value} fps.");
            }

            ProfilingControl.Load(typeof(StationGodMod).Assembly, PerformanceSettings.Profiling);
            WorldModel.ThingIndex.Verify = PerformanceSettings.VerifyWorldIndex;
            WorldModel.FrameFaces.Verify = PerformanceSettings.VerifyFacts;
            WorldModel.DamagedThings.Verify = PerformanceSettings.VerifyFacts;
            Api.Shared.Game.GatewayMaps.Verify = PerformanceSettings.VerifyFacts;
            Net.StationGodNet.Register(MultiplayerSettings.ShareViews(configuration));
            GhostSettings.Load(configuration);
            Api.Shared.Game.Show.PictureSettings.Load(configuration);
            Api.Shared.Game.PressSettings.Load(configuration);
            GhostControls.LoadTint();
            LaneScheduler scheduler = new LaneScheduler(PerformanceSettings.Scheduler, world: CallWorld);
            _dispatcher = new StationGodRequestDispatcher(Deadlines, scheduler);
            _subscriptions = new SubscriptionHub(Subscriptions.ReadDevicesReader.Instance,
                Subscriptions.SampleReader.Instance, SubscriptionLimits.From(PerformanceSettings.Scheduler.SubscriptionBudgetMs, PerformanceSettings.RequestBudgetMs),
                scheduler.Costs, finds: Subscriptions.FindEvaluator.Instance, news: WorldModel.WorldNews.Instance);
            _dispatcher.Subscriptions = _subscriptions;
            Hub = _subscriptions;
            SubscriptionHub jobsHub = _subscriptions;
            HeldTickJobs.Ended = view => jobsHub.JobEnded(view, Time.frameCount);
            Holds = new ResumeHolds(_server.ResumeWindowSeconds * 1000, _dispatcher);
            Restores = new HeldRestores(Api.Shared.Game.RestoreDevices.Instance, static () => WorldStores.WorldId);
            StreamStores.Main.Register(Restores);
            StreamStores.Main.Register(HeldJobSessionEnds.Instance);
            _dispatcher.Restores = Restores;
            Api.ApiHost.Prepare();
            Api.Shared.Game.Cheats.Register();
            Prefab.OnPrefabsLoaded += RegisterPrefabs;
            if (WorldModel.World.PrefabsLoaded)
            {
                RegisterPrefabs();
            }

            Log("Loaded and waiting for vanilla prefabs.");
        }
        catch (Exception exception)
        {
            // BepInEx's ConfigFile and the game's Prefab list at load: the mod logs it and does nothing more.
            LogError("Failed during mod initialization", exception);
        }
    }

    // Each patch class on its own, so a missing target (already logged by GameMembers.CheckAll) costs only the patch
    // that needs it; PatchAll would stop at the first failure and leave the rest unpatched. The types come from
    // LoadableTypes, not AccessTools.GetTypesFromAssembly: no patch class is under LatticeLink, so those are never read,
    // and a type that cannot load is skipped quietly rather than logged as a HarmonyX warning (2.16.1, without Lattice).
    private static void PatchEachClass(Harmony harmony)
    {
        foreach (Type type in LoadableTypes.Readable(typeof(StationGodMod).Assembly, latticeLoaded: false))
        {
            if (!type.IsDefined(typeof(HarmonyPatch), false))
            {
                continue;
            }

            try
            {
                harmony.CreateClassProcessor(type).Patch();
            }
            catch (Exception exception)
            {
                // Harmony's PatchClassProcessor.Patch on a target this game build changed: that patch is skipped.
                LogWarning($"Could not apply patch {type.Name}: {exception.Message}");
            }
        }
    }

    // Every piece runs in a profiler scope (Prof): with profiling off each costs one field read.
    private void Update()
    {
        ProfilingControl.Tick();
        int gcNow = GC.CollectionCount(0);
        double gameFrameMs = Time.unscaledDeltaTime * 1000.0;
        GameFrames.Add(gameFrameMs, Time.realtimeSinceStartup);
        string? longFrame = LongFrameNotes.Check(gameFrameMs, gcNow, Time.realtimeSinceStartup);
        if (longFrame != null)
        {
            Log(longFrame);
        }

        LongFrames.Main = LongFrameNotes;
        LongFrameNotes.Begin(Time.frameCount, gcNow);
        long updateStarted = System.Diagnostics.Stopwatch.GetTimestamp();
        long partStarted = updateStarted;
        long frameStarted = Prof.BeginFrame();
        try
        {
            using (Prof.Scope(ProfId.WorldStores))
            {
                WorldStores.Tick();
            }

            partStarted = Part(StoresPart, partStarted);

            // Before the hub's frame begins, so a passed window's end reaches it and the stores this frame.
            Holds?.Tick();
            using (Prof.Scope(ProfId.SubscriptionsBeginFrame))
            {
                _subscriptions?.BeginFrame(new SamplingTick(Time.frameCount, Time.time),
                    new Pure.Sampling.RealTimeTick(Time.frameCount, SinceLoad.Elapsed.TotalSeconds, DateTimeOffset.UtcNow));
            }

            using (Prof.Scope(ProfId.PublishFacts))
            {
                PublishFacts();
            }

            using (Prof.Scope(ProfId.ObserveGameState))
            {
                _subscriptions?.ObserveGameState(ReportedGameState());
            }

            partStarted = Part(FactsPart, partStarted);

            if (!NetworkManager.IsServer)
            {
                StopServers("world_unloaded");
                Net.ViewReporter.Tick();
                Alone("previews", static () => Previews.Tick());
                GhostBoardStore.Tick(); // takes this game's Lattice; nothing is loaded or saved on a client
                Alone("ghosts", static () => Ghosts.Tick());
                Alone("ghost controls", static () => GhostControls.Tick());
                Alone("highlights", static () => Highlights.Tick());
                return;
            }

            using (Prof.Scope(ProfId.RemoteViews))
            {
                Net.RemoteViews.Tick();
            }

            WorldModel.ThingIndex.Tick();
            WorldModel.DamagedThings.Tick();
            WorldModel.WaterSweep.Tick();
            WorldModel.FrameFaces.Tick();
            WorldModel.LoadWarmup.Tick();
            partStarted = Part(WorldPart, partStarted);

            if (_pipeListener == null && !_pipeUnavailable)
            {
                StartPipe();
            }

            if (_remote != null && _tcpListener == null && TcpAcceptor.ShouldListen(_remote.Enabled, _remote.Secret))
            {
                StartTcpServer(_remote);
            }

            // The budget counts from the Update's start, so StationGod's work before the scheduler is inside it too.
            _dispatcher.RunFrame(HeldTickJobs.HoldsTick, _subscriptions, HeldTickJobs.Lane,
                updateStarted * 1000.0 / System.Diagnostics.Stopwatch.Frequency);
            partStarted = Part(RequestsPart, partStarted);

            using (Prof.Scope(ProfId.Previews))
            {
                Alone("previews", static () => Previews.Tick());
                SaveFolders.Tick();
                GhostBoardStore.Tick();
                Alone("ghosts", static () => Ghosts.Tick());
                Alone("ghost controls", static () => GhostControls.Tick());
            }

            using (Prof.Scope(ProfId.Highlights))
            {
                Alone("highlights", static () => Highlights.Tick());
            }

            using (Prof.Scope(ProfId.RocketFlightRecorder))
            {
                RocketFlightRecorder.Tick();
            }
        }
        catch (Exception exception)
        {
            // The pipe's start and the request queue, every frame: logged, and tried again next frame.
            LogWarning($"MCP bridge update failed: {exception.Message}");
        }
        finally
        {
            Prof.EndFrame(frameStarted, Time.frameCount);
            Part(AfterPart, partStarted);
            long updateTicks = System.Diagnostics.Stopwatch.GetTimestamp() - updateStarted;
            double updateMs = updateTicks * 1000.0 / System.Diagnostics.Stopwatch.Frequency;
            Updates.Frame(Time.frameCount, updateMs, PerformanceSettings.RequestBudgetMs);
            LongFrameNotes.End(updateMs, GC.CollectionCount(0));
        }
    }

    // A drawing part of Update: one that fails (the game's drawing calls, a changed game member) leaves the parts after
    // it running, and is logged once instead of every frame.
    private static void Alone(string part, Action tick)
    {
        try
        {
            tick();
        }
        catch (Exception exception)
        {
            Net.OnceLog.Warning($"update:{part}:{exception.GetType().Name}",
                $"Drawing the {part} failed and is tried again each frame: {exception.Message}");
        }
    }

    // A part of Update ended now: its time noted for a long frame's log line; the next part starts now.
    private static long Part(int part, long started)
    {
        long now = System.Diagnostics.Stopwatch.GetTimestamp();
        LongFrameNotes.Section(part, (now - started) * 1000.0 / System.Diagnostics.Stopwatch.Frequency);
        return now;
    }

    private void RegisterPrefabs()
    {
        PrefabRegistrar.TryRegister(this);
    }

    private void OnDestroy()
    {
        Prefab.OnPrefabsLoaded -= RegisterPrefabs;
        StopServers("shutting_down");
        GatewayRegistry.Clear();
        IcExecutionController.Clear();
        HeldTickJobs.Ended = null;
        HeldTickJobs.Abandon();
        Previews.Clear();
        Ghosts.ClearAll();
        Highlights.Clear();
        ProfilingControl.Shutdown();
        _harmony?.UnpatchSelf();
    }

    // reason goes to clients in their goodbye: world_unloaded when the host leaves the world, shutting_down
    // when the mod stops.
    private void StopServers(string reason)
    {
        _pipeListener?.ShutDown(reason);
        _pipeListener = null;
        Connections = null;
        _tcpListener?.ShutDown(reason);
        _tcpListener = null;
        TcpConnections = null;
    }

    // The overlapped pipe: one reader and one writer per connection. It needs Windows' overlapped pipe calls; where
    // they are missing the pipe stays off (logged once) and only TCP serves.
    private void StartPipe()
    {
        if (Environment.OSVersion.Platform != PlatformID.Win32NT)
        {
            PipeUnavailable("this platform is not Windows");
            return;
        }

        try
        {
            ProtocolHost host = new ProtocolHost(
                new ProtocolSettings(_server.MaxPipeConnections, strictArguments: _server.StrictArguments), _dispatcher,
                Deadlines, ApiHost.Catalogue, subscriptions: _subscriptions, holds: Holds, restores: Restores,
                verbs: VerbHandlers.Dispatcher);
            PipeListener listener = new PipeListener(Pipe.Value, host);
            listener.Start();
            _pipeListener = listener;
            Connections = host;
        }
        catch (Exception exception) when (exception is DllNotFoundException || exception is EntryPointNotFoundException)
        {
            PipeUnavailable(exception.Message);
        }
    }

    // The world a call that names one must match as it starts: the one welcome names, published this frame before the
    // calls run; none while no world runs (the menu, a load in progress), so an old id never matches mid-load.
    private static WorldFacts CallWorld() => WorldStores.Running ? ServerFacts.Current.World : WorldFacts.None;

    private void PipeUnavailable(string reason)
    {
        _pipeUnavailable = true;
        LogWarning($"The named pipe is not available ({reason}); only the TCP listener can serve clients.");
    }

    // What welcome says about the server, published when it changes; a world that starts running is announced to every
    // connection.
    private void PublishFacts()
    {
        string state = ReportedGameState();
        string worldId = WorldStores.WorldId;
        if (state == _publishedState && worldId == _publishedWorld)
        {
            return;
        }

        bool entered = worldId != _publishedWorld;
        _publishedState = state;
        _publishedWorld = worldId;
        WorldFacts world = new WorldFacts(worldId, SaveName(), WorldStores.Epoch, SaveId());
        ServerFacts.Current = new ServerFacts(Version, Pipe.Value, Application.isBatchMode, world, state);
        if (entered)
        {
            if (worldId.Length > 0)
            {
                _subscriptions?.WorldChanged(worldId);
            }

            foreach (StationGodMCP.Protocol.Connection connection in AllConnections())
            {
                connection.Session?.OnWorldChanged(world);
            }
        }
    }

    // The game never sets GameState.Paused (CODE: no assignment of it); a pause only sets WorldManager.IsGamePaused.
    private static string ReportedGameState() =>
        GameManager.GameState == GameState.Running && WorldManager.IsGamePaused
            ? nameof(GameState.Paused)
            : GameManager.GameState.ToString();

    private static string? SaveName()
    {
        string? name = XmlSaveLoad.Instance != null ? XmlSaveLoad.Instance.CurrentStationName : null;
        return string.IsNullOrEmpty(name) ? null : name;
    }

    // The game's own id of the world, written into every save of it and read back by a load (WorldData.Id).
    private static string? SaveId() => string.IsNullOrWhiteSpace(Assets.Scripts.Objects.World.CurrentId)
        ? null
        : Assets.Scripts.Objects.World.CurrentId;

    private void StartTcpServer(RemoteSettings remote)
    {
        TcpAcceptor? server = null;
        try
        {
            ProtocolHost host = new ProtocolHost(
                new ProtocolSettings(_server.MaxTcpConnections, strictArguments: _server.StrictArguments),
                _dispatcher, Deadlines, ApiHost.Catalogue, remote.Secret, _subscriptions, Holds, Restores,
                VerbHandlers.Dispatcher);
            server = new TcpAcceptor(remote.BindAddress, remote.Port, _server.MaxTcpConnections, host);
            server.Start();
            _tcpListener = server;
            TcpConnections = host;
        }
        catch (Exception exception)
        {
            // TcpListener.Start on a taken port or a bad address: remote stays off until the mod reloads.
            server?.Dispose();
            remote.Disable();
            LogWarning("Remote MCP listener could not start and has been disabled until the mod reloads: " +
                       exception.Message);
        }
    }

    internal static string ConfigPath => Path.Combine(Paths.ConfigPath, $"{ModId}.cfg");

    // BepInEx writes a source's lines to LogOutput.log and, on a player's game, to Player.log, under the source's name;
    // a line given to Unity's log never reaches LogOutput.log.
    private static readonly BepInEx.Logging.ManualLogSource Lines = BepInEx.Logging.Logger.CreateLogSource(DisplayName);

    internal static void Log(string message)
    {
        Lines.LogInfo(message);
    }

    private static readonly Pure.Profiling.SlowFrameGate LongStepGate = new Pure.Profiling.SlowFrameGate(1.0);

    // A step of work over frames longer than WorkSteps.LongStepMs, logged at most once per gate interval.
    private static void LongWorkStep(string body, double ms)
    {
        if (LongStepGate.Allow(UnityEngine.Time.realtimeSinceStartup, out int passed))
        {
            LogWarning(LogText.WorkStep(body, ms, Pure.Scheduling.WorkSteps.LongStepMs, passed));
        }
    }

    internal static void LogWarning(string message)
    {
        Lines.LogWarning(message);
    }

    internal static void LogError(string message, Exception? exception = null)
    {
        string details = exception == null ? message : $"{message}: {exception}";
        Lines.LogError(details);

        // The game's own console (F3) shows Unity's errors only, so an error is written there as well.
        Debug.LogError($"{DisplayName}: {details}");
    }
}

/// <summary>
/// The remote TCP transport's settings: BepInEx config (Remote MCP section of net.xceled.stationeers.stationgodmcp.cfg), each
/// overridable by an environment variable. Off without a secret.
/// </summary>
internal sealed class RemoteSettings
{
    private const string Section = "Remote MCP";
    private const string DefaultBindAddress = "0.0.0.0";
    private const int DefaultPort = 8765;
    private const int MinimumPort = 1;
    private const int MaximumPort = 65535;

    private RemoteSettings(bool enabled, string bindAddress, int port, string secret)
    {
        Enabled = enabled;
        BindAddress = bindAddress;
        Port = port;
        Secret = secret;
    }

    internal bool Enabled { get; private set; }

    internal string BindAddress { get; }

    internal int Port { get; }

    internal string Secret { get; }

    internal void Disable()
    {
        Enabled = false;
    }

    internal static RemoteSettings Load(ConfigFile configuration)
    {
        ConfigEntry<bool> enabled = configuration.Bind(Section, "Enabled", false,
            "Let AI agents on other computers connect to this game over the network. Only turn this on for the server " +
            "that runs the world.");
        ConfigEntry<string> bindAddress = configuration.Bind(Section, "BindAddress", DefaultBindAddress,
            "The network address this game listens on for agents on other computers.");
        ConfigEntry<int> port = configuration.Bind(Section, "Port", DefaultPort,
            "The network port agents on other computers connect to.");
        ConfigEntry<string> secret = configuration.Bind(Section, "Secret", string.Empty,
            "Password every agent on another computer must send. It travels unencrypted, so use a long random one.");
        RemoteSettings settings = new RemoteSettings(
            EnvironmentBoolean("STATIONGODMCP_REMOTE_ENABLED", enabled.Value),
            EnvironmentString("STATIONGODMCP_REMOTE_BIND_ADDRESS", bindAddress.Value),
            EnvironmentPort("STATIONGODMCP_REMOTE_PORT", port.Value),
            EnvironmentString("STATIONGODMCP_REMOTE_SECRET", secret.Value));
        if (settings.Enabled && string.IsNullOrEmpty(settings.Secret))
        {
            StationGodMod.Log(
                "Remote MCP is enabled without a shared secret: TCP listens once the clients file holds a key whose " +
                "transports include tcp, and the old sign-in stays refused.");
        }

        return settings;
    }

    private static bool EnvironmentBoolean(string name, bool fallback)
    {
        string? value = Environment.GetEnvironmentVariable(name);
        if (string.IsNullOrWhiteSpace(value))
        {
            return fallback;
        }

        if (bool.TryParse(value, out bool parsed))
        {
            return parsed;
        }

        StationGodMod.LogWarning($"Ignoring invalid {name} value '{value}'. Expected true or false.");
        return fallback;
    }

    private static int EnvironmentPort(string name, int fallback)
    {
        string? value = Environment.GetEnvironmentVariable(name);
        if (string.IsNullOrWhiteSpace(value))
        {
            return fallback;
        }

        if (int.TryParse(value, out int parsed) && parsed >= MinimumPort && parsed <= MaximumPort)
        {
            return parsed;
        }

        StationGodMod.LogWarning(
            $"Ignoring invalid {name} value '{value}'. Expected a port between 1 and 65535.");
        return fallback;
    }

    private static string EnvironmentString(string name, string fallback)
    {
        string? value = Environment.GetEnvironmentVariable(name);
        return string.IsNullOrEmpty(value) ? fallback : value!;
    }
}

/// <summary>
/// [Server]: how clients connect. MaxPipeConnections is the most pipe connections at once (each agent session, the
/// dashboard and every script keep one); MaxTcpConnections the most TCP connections, counted apart; StrictArguments
/// whether calls are checked against the catalogue in full. Read once at load.
/// </summary>
internal sealed class ServerSettings
{
    private const string Section = "Server";

    internal const int DefaultMaxTcpConnections = 8;

    private ServerSettings(int maxPipeConnections, bool strictArguments, int maxTcpConnections = DefaultMaxTcpConnections,
        int resumeWindowSeconds = ResumeHolds.DefaultWindowSeconds)
    {
        ResumeWindowSeconds = resumeWindowSeconds;
        MaxTcpConnections = maxTcpConnections;
        MaxPipeConnections = maxPipeConnections;
        StrictArguments = strictArguments;
    }

    internal static ServerSettings Defaults { get; } = new ServerSettings(ProtocolSettings.DefaultMaxPipeConnections, true);

    internal int MaxPipeConnections { get; }

    /// <summary>Whether calls are checked against the catalogue in full.</summary>
    internal bool StrictArguments { get; }

    /// <summary>The most TCP connections at once, counted apart from the pipe's.</summary>
    internal int MaxTcpConnections { get; }

    /// <summary>How long a resume token's state is held after its connection closes; 0 turns resuming off.</summary>
    internal int ResumeWindowSeconds { get; }

    internal static ServerSettings Load(ConfigFile configuration)
    {
        ConfigEntry<int> connections = configuration.Bind(Section, "MaxPipeConnections",
            ProtocolSettings.DefaultMaxPipeConnections,
            new ConfigDescription(
                "The most agents that can connect at once from this computer; one past it waits until another disconnects. " +
                "Restart the game to apply.",
                new AcceptableValueRange<int>(ProtocolSettings.MinimumPipeConnections, ProtocolSettings.MaximumPipeConnections)));
        ConfigEntry<bool> strict = configuration.Bind(Section, "StrictArguments", true,
            "Check every agent request in full before running it. Off checks only the top-level names. Restart the " +
            "game to apply.");
        ConfigEntry<int> tcp = configuration.Bind(Section, "MaxTcpConnections", DefaultMaxTcpConnections,
            new ConfigDescription(
                "The most agents that can connect at once over the network, counted apart from this computer's, so they " +
                "never take a local agent's place. Restart the game to apply.",
                new AcceptableValueRange<int>(1, 64)));
        ConfigEntry<int> resume = configuration.Bind(Section, "ResumeWindowSeconds", ResumeHolds.DefaultWindowSeconds,
            new ConfigDescription(
                "Seconds the game remembers an agent that lost its connection, so it can carry on where it was. " +
                "Requests it was waiting on are lost. 0 = forget at once. Restart the game to apply.",
                new AcceptableValueRange<int>(0, ResumeHolds.MaximumWindowSeconds)));
        int maximum = connections.Value;
        if (maximum < ProtocolSettings.MinimumPipeConnections || maximum > ProtocolSettings.MaximumPipeConnections)
        {
            StationGodMod.LogWarning($"Ignoring invalid [Server] MaxPipeConnections {maximum}; using " +
                                     $"{ProtocolSettings.DefaultMaxPipeConnections}.");
            maximum = ProtocolSettings.DefaultMaxPipeConnections;
        }

        int window = resume.Value;
        if (window < 0 || window > ResumeHolds.MaximumWindowSeconds)
        {
            StationGodMod.LogWarning($"Ignoring invalid [Server] ResumeWindowSeconds {window}; using " +
                                     $"{ResumeHolds.DefaultWindowSeconds}.");
            window = ResumeHolds.DefaultWindowSeconds;
        }

        return new ServerSettings(maximum, strict.Value,
            tcp.Value >= 1 && tcp.Value <= 64 ? tcp.Value : DefaultMaxTcpConnections, window);
    }
}

/// <summary>
/// [Multiplayer]: whether StationGod shares views between games (a client's view to the server, the server's drawings
/// back). Read once at load.
/// </summary>
internal static class MultiplayerSettings
{
    internal static bool ShareViews(ConfigFile configuration) =>
        configuration.Bind("Multiplayer", "ShareViews", true,
            "Let a joined player's game tell the server where they look, so the agent's camera tools and highlights " +
            "work for them. Turn off if players can't join because their game lacks a networking mod. Restart the " +
            "game to apply.").Value;
}

/// <summary>
/// [Performance]: the main-thread milliseconds one frame may spend on requests (FrameBudget), the subscription lane's
/// share of them, the heavy lane's threshold and waiting bound (SchedulerSettings), and whether the profiler starts on
/// at load. Read once at load; a negative or unreadable value falls back to its default with a warning.
/// </summary>
internal static class PerformanceSettings
{
    private const string Section = "Performance";

    /// <summary>The configured budget; 0 = unlimited.</summary>
    internal static double RequestBudgetMs { get; private set; } = FrameBudget.DefaultMs;

    /// <summary>Whether the profiler starts on at load ([Performance] Profiling).</summary>
    internal static bool Profiling { get; private set; }

    /// <summary>
    /// Whether every query the world index answers also walks the game's list and logs a difference
    /// ([Performance] VerifyWorldIndex, a debug switch).
    /// </summary>
    internal static bool VerifyWorldIndex { get; private set; }

    /// <summary>
    /// Whether every read of a followed fact (frames' faces, damaged things, gateways' device maps) also reads it again
    /// from the game and logs a difference ([Performance] VerifyFacts, a debug switch).
    /// </summary>
    internal static bool VerifyFacts { get; private set; }

    /// <summary>The frame scheduler's settings, from every [Performance] value.</summary>
    internal static SchedulerSettings Scheduler { get; private set; } = SchedulerSettings.Default;

    internal static void Load(ConfigFile configuration)
    {
        ConfigEntry<double> budget = configuration.Bind(Section, "RequestBudgetMs", FrameBudget.DefaultMs,
            "How many milliseconds of each game frame the AI agent's requests may use; the rest wait for the next " +
            "frame. Lower keeps the game smoother, higher answers faster. The first request of a frame always runs. " +
            $"0 = no limit. While a build is pausing the game's clock it is at most {FrameBudget.JobHeldMs} ms. " +
            "Restart the game to apply.");
        double? configured = FrameBudget.Configured(budget.Value);
        if (configured == null)
        {
            StationGodMod.LogWarning(
                LogText.Ignored("Performance", "RequestBudgetMs", budget.Value, FrameBudget.DefaultMs, " ms"));
        }

        RequestBudgetMs = configured ?? FrameBudget.DefaultMs;
        double subscriptions = NonNegative(configuration.Bind(Section, "SubscriptionBudgetMs",
            SchedulerSettings.DefaultSubscriptionBudgetMs,
            "Milliseconds of each frame for the agent's live watches, at most half of RequestBudgetMs. 0 turns them " +
            "off. Restart the game to apply."), SchedulerSettings.DefaultSubscriptionBudgetMs);
        double heavy = NonNegative(configuration.Bind(Section, "HeavyThresholdMs", SchedulerSettings.DefaultHeavyThresholdMs,
            "A request expected to take longer than this runs alone, one per frame, so the game doesn't stutter. " +
            "Restart the game to apply."), SchedulerSettings.DefaultHeavyThresholdMs);
        ConfigEntry<int> wait = configuration.Bind(Section, "HeavyMaxWaitFrames", SchedulerSettings.DefaultHeavyMaxWaitFrames,
            "A slow request that has waited this many frames runs even if the frame is busy. Restart the game to apply.");
        int frames = wait.Value >= 0 ? wait.Value : SchedulerSettings.DefaultHeavyMaxWaitFrames;
        if (wait.Value < 0)
        {
            StationGodMod.LogWarning(
                $"Ignoring invalid [Performance] HeavyMaxWaitFrames {wait.Value}; using {SchedulerSettings.DefaultHeavyMaxWaitFrames}.");
        }

        Scheduler = new SchedulerSettings(RequestBudgetMs, subscriptions, heavy, frames, Protocol.CallSession.MaxInFlight,
            Protocol.CallSession.MaxInFlightPerConnection);
        Profiling = configuration.Bind(Section, "Profiling", false,
            "Records how much frame time StationGod uses, for bug reports. Starts when the game loads. Restart the " +
            "game to apply.").Value;
        VerifyWorldIndex = configuration.Bind(Section, "VerifyWorldIndex", false,
            "Debug only, slows the game: double-checks StationGod's lookups against the game and logs any difference. " +
            "Restart the game to apply.").Value;
        VerifyFacts = configuration.Bind(Section, "VerifyFacts", false,
            "Debug only, slows the game: double-checks StationGod's lookups against the game and logs any difference. " +
            "Restart the game to apply.").Value;
    }

    private static double NonNegative(ConfigEntry<double> entry, double fallback)
    {
        if (entry.Value >= 0.0 && !double.IsInfinity(entry.Value) && !double.IsNaN(entry.Value))
        {
            return entry.Value;
        }

        StationGodMod.LogWarning(LogText.Ignored(entry.Definition.Section, entry.Definition.Key, entry.Value, fallback));
        return fallback;
    }
}

/// <summary>
/// The local named pipe's name: BepInEx config section Pipe, key Name, overridden by STATIONGODMCP_PIPE_NAME. Read
/// once at load; an invalid name falls back to the default with a warning.
/// </summary>
internal static class PipeSettings
{
    private const string EnvironmentName = "STATIONGODMCP_PIPE_NAME";

    internal static PipeName Load(ConfigFile configuration)
    {
        ConfigEntry<string> name = configuration.Bind("Pipe", "Name", PipeName.DefaultValue,
            "Name the AI agent's program uses to find this game. Give a second game or server on this computer its own " +
            @"name, or agents reach whichever started first. Must not be empty or contain \, / or :. Restart the game to apply.");
        PipeNameChoice choice = PipeName.Choose(Environment.GetEnvironmentVariable(EnvironmentName), EnvironmentName,
            name.Value);
        if (choice.Warning != null)
        {
            StationGodMod.LogWarning(choice.Warning);
        }

        StationGodMod.Log($"Pipe name: {choice.Name.Value}.");
        return choice.Name;
    }
}
