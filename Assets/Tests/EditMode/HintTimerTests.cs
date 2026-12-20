using KneeFit.Core;
using NUnit.Framework;

public class HintTimerTests
{
    [Test]
    public void HintsAlwaysShowTheFirstTimeThenOnlyWhenSlow()
    {
        var hints = new HintTimer();
        const float delay = 6f;

        Assert.IsTrue(hints.ShouldShow(1, 0f, delay), "first step 1");
        Assert.IsTrue(hints.ShouldShow(2, 2f, delay), "first step 2");
        Assert.IsTrue(hints.ShouldShow(3, 4f, delay), "first step 3");
        Assert.IsTrue(hints.ShouldShow(4, 5f, delay), "first step 4");

        Assert.IsFalse(hints.ShouldShow(1, 7f, delay), "step 1 again, on time");
        Assert.IsFalse(hints.ShouldShow(1, 12.9f, delay), "still under the delay");
        Assert.IsTrue(hints.ShouldShow(1, 13f, delay), "too slow: hint back");

        Assert.IsFalse(hints.ShouldShow(2, 14f, delay), "timer restarts per step");
        Assert.IsFalse(hints.ShouldShow(0, 15f, delay), "no step, no hint");
    }
}
