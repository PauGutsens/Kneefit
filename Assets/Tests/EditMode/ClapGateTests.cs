using KneeFit.Core;
using NUnit.Framework;

public class ClapGateTests
{
    [Test]
    public void ClapNeedsHandsApartFirst()
    {
        var clap = new ClapGate(0.08f, 0.15f);

        Assert.IsFalse(clap.Tick(0.05f), "already together from the last step: not a new clap");
        Assert.IsFalse(clap.Tick(0.10f), "half apart");
        Assert.IsFalse(clap.Tick(0.20f), "apart");
        Assert.IsTrue(clap.Tick(0.06f), "together: clap");
        Assert.IsFalse(clap.Tick(0.05f), "still together: only one clap");
        Assert.IsFalse(clap.Tick(0.30f), "apart again");
        Assert.IsTrue(clap.Tick(0.07f), "second clap");
    }
}
