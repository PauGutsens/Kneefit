using KneeFit.Basketball;
using NUnit.Framework;
using UnityEngine;

public class StandUpDetectorTests
{
    [Test]
    public void DelegatesTheCycleToTheRiseGate()
    {
        var d = new GameObject("standup").AddComponent<StandUpDetector>();
        d.Calibrate(1.2f, 1.6f);

        d.Tick(1.2f);
        Assert.IsTrue(d.Seated, "seated: can grab from the rack");
        Assert.IsFalse(d.ReadyToThrow);

        d.Tick(1.45f);
        Assert.IsTrue(d.ReadyToThrow, "rose past the target");
        Assert.IsFalse(d.Seated);

        d.ConsumeThrow();
        Assert.IsFalse(d.Armed, "needs sitting down before the next throw");
        Object.DestroyImmediate(d.gameObject);
    }
}
