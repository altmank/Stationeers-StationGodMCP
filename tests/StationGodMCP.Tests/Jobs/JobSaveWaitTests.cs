#nullable enable

using StationGodMCP.Pure.Jobs;
using Xunit;

namespace StationGodMCP.Tests.Jobs;

/// <summary>A job that needs the held tick waits for a save to end, and then for the tick to stop again.</summary>
public sealed class JobSaveWaitTests
{
    [Theory]
    [InlineData(true, true)]
    [InlineData(true, false)]
    public void NoStepIsTakenWhileASaveRuns(bool saving, bool tickPaused) =>
        Assert.Equal(SaveWaitStep.Wait, JobSaveWait.Next(true, saving, tickPaused));

    [Fact]
    public void AfterTheSaveTheTickIsTakenAgainBeforeTheNextStep()
    {
        Assert.Equal(SaveWaitStep.TakeTick, JobSaveWait.Next(true, saving: false, tickPaused: false));
        Assert.Equal(SaveWaitStep.Step, JobSaveWait.Next(true, saving: false, tickPaused: true));
    }

    [Theory]
    [InlineData(true, false)]
    [InlineData(false, false)]
    [InlineData(false, true)]
    public void AStateThatHandlesASaveItselfAlwaysSteps(bool saving, bool tickPaused) =>
        Assert.Equal(SaveWaitStep.Step, JobSaveWait.Next(false, saving, tickPaused));
}
