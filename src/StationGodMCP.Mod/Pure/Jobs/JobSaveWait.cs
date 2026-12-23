#nullable enable

namespace StationGodMCP.Pure.Jobs;

/// <summary>What the runner does with the running job this frame (JobSaveWait).</summary>
internal enum SaveWaitStep
{
    Step,
    Wait,
    TakeTick
}

/// <summary>
/// The game's save lets the tick go once it has read the world and again when it ends, so a job that needs the tick held
/// takes no step while a save runs, and none after it until the tick has been taken again and has stopped.
/// </summary>
internal static class JobSaveWait
{
    internal static SaveWaitStep Next(bool waitsOutSave, bool saving, bool tickPaused) =>
        !waitsOutSave ? SaveWaitStep.Step
        : saving ? SaveWaitStep.Wait
        : tickPaused ? SaveWaitStep.Step
        : SaveWaitStep.TakeTick;
}
