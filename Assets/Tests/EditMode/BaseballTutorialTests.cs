using KneeFit.Baseball;
using NUnit.Framework;
using UnityEngine;
using Step = KneeFit.Baseball.BaseballTutorial.Step;

public class BaseballTutorialTests
{
    [Test]
    public void StepFollowsTheRepetitionCycle()
    {
        Assert.AreEqual(Step.HeelsDown, BaseballTutorial.NextStep(false, false, false, false, false), "just caught: heels down");
        Assert.AreEqual(Step.HeelsDown, BaseballTutorial.NextStep(true, false, false, false, false), "up before the pitch");
        Assert.AreEqual(Step.Wait, BaseballTutorial.NextStep(true, true, false, false, false), "heels down, waiting");
        Assert.AreEqual(Step.RiseNow, BaseballTutorial.NextStep(true, true, true, false, false), "ball coming, still low");
        Assert.AreEqual(Step.Catch, BaseballTutorial.NextStep(true, false, true, true, false), "ball coming, on tiptoe");
    }

    [Test]
    public void MuyFacilAsksToRiseBeforeThePitch()
    {
        Assert.AreEqual(Step.Wait, BaseballTutorial.NextStep(true, true, false, false, true));
        var t = new GameObject("tutorial").AddComponent<BaseballTutorial>();
        Assert.AreEqual("Ponte de puntillas para que lance", t.TextFor(Step.Wait, true));
        Assert.AreEqual("Espera la pelota", t.TextFor(Step.Wait, false));
        Object.DestroyImmediate(t.gameObject);
    }
}
