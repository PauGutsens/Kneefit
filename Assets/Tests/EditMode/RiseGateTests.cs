using KneeFit.Core;
using NUnit.Framework;

public class RiseGateTests
{
    static RiseGate Basketball()
    {
        var g = new RiseGate(0.5f, 0.15f, 0.1f);
        g.SetRange(1.2f, 1.6f);
        return g;
    }

    [Test]
    public void FullRepetitionCycle()
    {
        var g = Basketball();
        g.Tick(1.2f);
        Assert.IsFalse(g.Ready, "low: not ready yet");
        Assert.IsTrue(g.Low, "low");

        g.Tick(1.45f);
        Assert.IsTrue(g.Ready, "rose past the target");
        Assert.IsFalse(g.Low, "up");

        g.Consume();
        g.Tick(1.45f);
        Assert.IsFalse(g.Ready, "staying up does not allow a second action");

        g.Tick(1.3f);
        Assert.IsFalse(g.Armed, "halfway down is not down");

        g.Tick(1.22f);
        Assert.IsTrue(g.Armed, "back down");

        g.Tick(1.5f);
        Assert.IsTrue(g.Ready, "next repetition");
    }

    [Test]
    public void LowDoesNotFlickerAtTheLimit()
    {
        var g = Basketball();
        g.Tick(1.2f);
        Assert.IsTrue(g.Low);
        g.Tick(1.27f);
        Assert.IsTrue(g.Low, "progress 0.175: just over the threshold, still low");
        g.Tick(1.25f);
        g.Tick(1.28f);
        Assert.IsTrue(g.Low, "jitter around the limit");
        g.Tick(1.31f);
        Assert.IsFalse(g.Low, "progress 0.275: really rising");
        g.Tick(1.27f);
        Assert.IsFalse(g.Low, "back under 0.25 but not low yet");
    }

    [Test]
    public void ReadyEventFiresOncePerRise()
    {
        var g = Basketball();
        int ready = 0;
        g.OnReady += () => ready++;

        g.Tick(1.45f);
        g.Tick(1.5f);
        g.Tick(1.55f);

        Assert.AreEqual(1, ready);
    }

    [Test]
    public void TiptoeRangeDoesNotFlicker()
    {
        var g = new RiseGate(0.6f, 0.3f, 0.2f);
        g.SetRange(1.60f, 1.66f);

        g.Tick(1.60f);
        Assert.IsTrue(g.Low, "heels down");
        g.Tick(1.625f);
        g.Tick(1.615f);
        g.Tick(1.628f);
        Assert.IsTrue(g.Low, "1-3 cm of head jitter is still heels down");

        g.Tick(1.64f);
        Assert.IsFalse(g.Low, "on tiptoe");
        Assert.IsTrue(g.Ready, "on tiptoe past the target");
        g.Tick(1.63f);
        Assert.IsFalse(g.Low, "a small dip is not heels down");
    }
}
