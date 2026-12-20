using KneeFit.Core;
using NUnit.Framework;
using UnityEngine;

public class PlayerHeightsTests
{
    [Test]
    public void StandingIsTakenWhenTheHeadStaysStill()
    {
        float anchor = 0f, since = -1f;
        const float min = 1.2f, tol = 0.02f, still = 1f;

        Assert.IsFalse(PlayerHeights.StoodStill(1.10f, 0.0f, min, tol, still, ref anchor, ref since), "still seated");
        Assert.IsFalse(PlayerHeights.StoodStill(1.30f, 0.2f, min, tol, still, ref anchor, ref since), "rising");
        Assert.IsFalse(PlayerHeights.StoodStill(1.40f, 0.4f, min, tol, still, ref anchor, ref since), "still rising: restarts the timer");
        Assert.IsFalse(PlayerHeights.StoodStill(1.41f, 1.0f, min, tol, still, ref anchor, ref since), "steady, not long enough");
        Assert.IsTrue(PlayerHeights.StoodStill(1.39f, 1.45f, min, tol, still, ref anchor, ref since), "steady for 1 s");
        Assert.AreEqual(1.40f, anchor, 1e-4f);
    }

    [Test]
    public void TinyTiptoeFallsBackToDefault()
    {
        Assert.AreEqual(1.65f, PlayerHeights.ResolveTiptoe(1.60f, 1.62f, true, 0.03f, 0.05f), 1e-4f, "2 cm is not tiptoe");
        Assert.AreEqual(1.66f, PlayerHeights.ResolveTiptoe(1.60f, 1.66f, true, 0.03f, 0.05f), 1e-4f, "measured");
        Assert.AreEqual(1.65f, PlayerHeights.ResolveTiptoe(1.60f, 0f, false, 0.03f, 0.05f), 1e-4f, "not detected");
    }

    [Test]
    public void SetAndHas()
    {
        var h = new GameObject("heights").AddComponent<PlayerHeights>();
        Assert.IsFalse(h.Has(PlayerHeights.Level.Tiptoe));
        h.Set(PlayerHeights.Level.Tiptoe, 1.7f);
        Assert.IsTrue(h.Has(PlayerHeights.Level.Tiptoe));
        Assert.AreEqual(1.7f, h.Get(PlayerHeights.Level.Tiptoe));
        Object.DestroyImmediate(h.gameObject);
    }
}
