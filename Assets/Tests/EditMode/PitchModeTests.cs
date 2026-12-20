using KneeFit.Baseball;
using NUnit.Framework;

public class PitchModeTests
{
    [Test]
    public void NormalModeThrowsWithHeelsDown()
    {
        Assert.IsTrue(BaseballGame.CanPitch(false, true, true, false), "heels down, armed");
        Assert.IsFalse(BaseballGame.CanPitch(false, true, false, false), "already up before the pitch");
        Assert.IsFalse(BaseballGame.CanPitch(false, false, true, false), "not re-armed");
    }

    [Test]
    public void MuyFacilWaitsForTiptoe()
    {
        Assert.IsFalse(BaseballGame.CanPitch(true, true, true, false), "heels down: wait");
        Assert.IsTrue(BaseballGame.CanPitch(true, true, false, true), "on tiptoe: throw");
    }
}
