using KneeFit.Basketball;
using NUnit.Framework;
using Step = KneeFit.Basketball.BasketballTutorial.Step;

public class BasketballTutorialTests
{
    [Test]
    public void StepFollowsTheRepetitionCycle()
    {
        Assert.AreEqual(Step.Grab, BasketballTutorial.NextStep(false, true, false, true), "seated, empty hands");
        Assert.AreEqual(Step.StandUp, BasketballTutorial.NextStep(true, true, false, false), "holding, still low");
        Assert.AreEqual(Step.Throw, BasketballTutorial.NextStep(true, true, true, false), "holding, up high");
        Assert.AreEqual(Step.SitDown, BasketballTutorial.NextStep(false, false, false, false), "just threw");
        Assert.AreEqual(Step.SitDown, BasketballTutorial.NextStep(false, true, false, false), "dropped it standing");
    }
}
