#nullable enable

using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using StationGodMCP.Pure;
using StationGodMCP.Pure.Ui;
using Xunit;

namespace StationGodMCP.Tests.Ui;

/// <summary>Publishing, unsubscribing and deleting a mod: no agent does it, whatever it is allowed.</summary>
public sealed class PlayersOnlyTests
{
    // Stand-ins with the names of the game's own, as the button's code would call them.
    private static class SteamTransport
    {
        internal static Task Workshop_PublishItemAsync() => Task.CompletedTask;

        internal static Task Workshop_UnsubscribeAsync() => Task.CompletedTask;

        internal static Task Workshop_DeleteItemAsync() => Task.CompletedTask;

        internal static Task Workshop_ItemExists() => Task.CompletedTask;
    }

    private static class Handed
    {
        internal static Action? OnSubmit;

        internal static void PublishToWorkshop(TaskCompletionSource<int> note) => OnSubmit = () => note.TrySetResult(1);
    }

    private static async void RightButton() => await SteamTransport.Workshop_PublishItemAsync();

    private static void Answer() => Worker();

    private static async void Worker()
    {
        await Task.Delay(1);
        await SteamTransport.Workshop_DeleteItemAsync();
    }

    private static async void Leaves() => await SteamTransport.Workshop_UnsubscribeAsync();

    private static async void Looks() => await SteamTransport.Workshop_ItemExists();

    private static void PublishButtonClicked()
    {
    }

    private static MethodBase[] Wired(string name) =>
        [typeof(PlayersOnlyTests).GetMethod(name, BindingFlags.Static | BindingFlags.NonPublic)!];

    // The Workshop menu's right button carries the word LaunchPad gives it, "Update" for a mod already published.
    [Theory]
    [InlineData(nameof(RightButton), "Update", true)]
    [InlineData(nameof(Answer), "Yes", true)]
    [InlineData(nameof(Leaves), "Ja", true)]
    [InlineData(nameof(PublishButtonClicked), "Hochladen", true)]
    [InlineData(nameof(Looks), "Refresh", false)]
    public void WhatTheButtonRunsDecidesWhateverItSays(string wired, string label, bool held) =>
        Assert.Equal(held, PlayersOnly.Applies(Wired(wired), [label]));

    // The box that asks for a change note only hands it on; the method it belongs to says what for.
    [Fact]
    public void TheAnswerToTheChangeNoteIsHeldByTheMethodThatAsked()
    {
        Handed.PublishToWorkshop(new TaskCompletionSource<int>());
        Assert.True(PlayersOnly.Applies([Handed.OnSubmit!.Method], ["Accept"]));
    }

    [Theory]
    [InlineData("Publish", true)]
    [InlineData("Re-publish", true)]
    [InlineData("Publish to Workshop", true)]
    [InlineData("Unsubscribe", true)]
    [InlineData("_unsubscribeButton", true)]
    [InlineData("PublishButton", true)]
    [InlineData("ButtonPublish", true)]
    [InlineData("SelectedModButtonRight", true)]
    [InlineData("Uninstall", true)]
    [InlineData("Delete mod", true)]
    [InlineData("Remove this mod", true)]
    [InlineData("Delete", false)]
    [InlineData("Remove", false)]
    [InlineData("Remove module", false)]
    [InlineData("Mod settings", false)]
    [InlineData("SelectedModButtonLeft", false)]
    [InlineData("Subscribe to alarms", false)]
    [InlineData("Update", false)]
    public void TheWordsHoldItToo(string name, bool held) => Assert.Equal(held, PlayersOnly.Applies([], [name]));

    [Theory]
    [InlineData("slp repomods remove Aegis", true)]
    [InlineData("SLP RepoMods Remove 1 version=2", true)]
    [InlineData("slp \"repomods\" \"remove\" 1", true)]
    [InlineData("serverrun slp repomods remove 1", true)]
    [InlineData("-slp repomods remove 1", true)]
    [InlineData("--slp repomods remove 1", true)]
    [InlineData("serverrun \"slp repomods remove 1\"", true)]
    [InlineData("-serverrun -slp repomods remove 1", true)]
    [InlineData("slp \"repomods \" remove 1", true)]
    [InlineData("bpworkshop Base", true)]
    [InlineData("-BPWorkshop \"My Base\"", true)]
    [InlineData("bpworkshop", true)]
    [InlineData("serverrun bpworkshop Base", true)]
    [InlineData("bpworkshoplist", false)]
    [InlineData("bpworkshopload Base", false)]
    [InlineData("say bpworkshop Base", false)]
    [InlineData("slp repomods list", false)]
    [InlineData("slp repos remove 1", false)]
    [InlineData("thing delete 5", false)]
    [InlineData("", false)]
    public void TheConsoleCommandsKnownByNameAreHeld(string line, bool held) =>
        Assert.Equal(held, ConsoleCheats.OnlyForPlayers(line));

    // A command as the game keeps it: one class for all, the method handed to it (BasicCommand), or a class of its own.
    private abstract class CommandBase
    {
        public abstract string? Execute(string[] args);
    }

    private sealed class HandedCommand(Func<string[], string?> execute) : CommandBase
    {
        private readonly Func<string[], string?> _execute = execute;

        public override string? Execute(string[] args) => _execute(args);
    }

    private sealed class UploadCommand : CommandBase
    {
        public override string? Execute(string[] args)
        {
            Task.Run(() => SteamTransport.Workshop_PublishItemAsync());
            return null;
        }
    }

    private sealed class TableCommand : CommandBase
    {
        private static readonly Dictionary<string, Func<string[], string?>> Table = new() { ["up"] = Share, ["ls"] = List };

        public override string? Execute(string[] args) => Table[args[0]](args);
    }

    private sealed class ListCommand : CommandBase
    {
        public override string? Execute(string[] args) => List(args);
    }

    private sealed class WindowCommand : CommandBase
    {
        internal static UnityAction? Clicked;

        public override string? Execute(string[] args)
        {
            Clicked = new UnityAction(RightButton);
            return null;
        }
    }

    private delegate void UnityAction();

    private static string? Share(string[] args) => Far1(args);

    private static string? Far1(string[] args) => Far2(args);

    private static string? Far2(string[] args) => Far3(args);

    private static string? Far3(string[] args) => Far4(args);

    private static string? Far4(string[] args)
    {
        Worker();
        return null;
    }

    private static string? List(string[] args)
    {
        Looks();
        return null;
    }

    public static IEnumerable<object[]> Commands()
    {
        Func<string[], string?> inner = Share;
        return
        [
            ["handed on", new HandedCommand(Share), true],
            ["handed on by another method", new HandedCommand(args => inner(args)), true],
            ["a class of its own", new UploadCommand(), true],
            ["a table of methods", new TableCommand(), true],
            ["only lists", new HandedCommand(List), false],
            ["only lists, its own class", new ListCommand(), false],
            ["only opens a window with such a button", new WindowCommand(), false]
        ];
    }

    [Theory]
    [MemberData(nameof(Commands))]
    public void ACommandIsHeldByTheMethodsItIsRegisteredWith(string what, object command, bool held)
    {
        Assert.NotEmpty(what);
        Assert.Equal(held, PlayersOnly.Command(command, "base"));
    }

    [Fact]
    public void ACommandThatCallsItselfPublishIsHeldByItsName() =>
        Assert.True(PlayersOnly.Command(new HandedCommand(List), "publish"));

    // Nothing can be read of it: it stays a command StationGod does not know, which is a cheat.
    [Fact]
    public void ACommandWhoseCodeCannotBeReadStaysAnUnknownOne()
    {
        Assert.False(PlayersOnly.Command(new HandedCommand(Unread()), "mystery"));
        Assert.NotNull(ConsoleCheats.Why("mystery"));
    }

    private static Func<string[], string?> Unread()
    {
        System.Linq.Expressions.ParameterExpression args = System.Linq.Expressions.Expression.Parameter(typeof(string[]));
        return System.Linq.Expressions.Expression.Lambda<Func<string[], string?>>(
            System.Linq.Expressions.Expression.Constant(null, typeof(string)), args).Compile();
    }
}
