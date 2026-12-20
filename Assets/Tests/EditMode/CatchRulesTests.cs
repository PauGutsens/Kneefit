using KneeFit.Baseball;
using NUnit.Framework;

public class CatchRulesTests
{
    [Test]
    public void TouchWithoutTiptoeNeverCounts()
    {
        Assert.IsFalse(CatchRules.CanCatch(true, false, false), "not on tiptoe");
        Assert.IsFalse(CatchRules.CanCatch(true, true, true), "already bounced off: rising later doesn't count");
    }

    [Test]
    public void CatchOnTiptoe() => Assert.IsTrue(CatchRules.CanCatch(true, false, true));

    [Test]
    public void NotInFlight() => Assert.IsFalse(CatchRules.CanCatch(false, false, true));
}
