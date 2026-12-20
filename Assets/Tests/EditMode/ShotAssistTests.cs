using KneeFit.Basketball;
using NUnit.Framework;
using UnityEngine;

public class ShotAssistTests
{
    const float G = 9.81f;
    static readonly Vector3 From = new Vector3(0f, 1.1f, 0f);

    static ShotProfile Profile(float aim, float arc, float power, float angle = 60f, float maxPowerError = 100f)
    {
        var p = ScriptableObject.CreateInstance<ShotProfile>();
        p.aimAssist = aim; p.arcAssist = arc; p.powerAssist = power; p.idealAngle = angle; p.handSpeedMultiplier = 1f;
        p.maxPowerError = maxPowerError;
        return p;
    }

    [Test]
    public void MisreadWeakThrowIsCappedNotFloppy()
    {
        Vector3 to = new Vector3(0f, 3.05f, 4f);
        Vector3 perfect = ShotAssist.Assisted(Vector3.forward, From, to, G, Profile(1f, 1f, 1f));
        Vector3 weak = perfect.normalized * perfect.magnitude * 0.3f;

        Vector3 v = ShotAssist.Assisted(weak, From, to, G, Profile(1f, 1f, 0f, maxPowerError: 0.2f));
        Assert.AreEqual(0.8f * perfect.magnitude, v.magnitude, 1e-3f);

        Vector3 halfAssist = ShotAssist.Assisted(weak, From, to, G, Profile(1f, 1f, 0.5f, maxPowerError: 1f));
        Assert.AreEqual(0.65f * perfect.magnitude, halfAssist.magnitude, 1e-3f, "half of the -70% hand difference");
    }

    static Vector3 PositionAtTargetDistance(Vector3 v, Vector3 to, out float vyAtArrival)
    {
        float t = new Vector3(to.x - From.x, 0f, to.z - From.z).magnitude / new Vector3(v.x, 0f, v.z).magnitude;
        vyAtArrival = v.y - G * t;
        return From + v * t + 0.5f * G * t * t * Vector3.down;
    }

    [TestCase(4.2f, 55f)]
    [TestCase(2.5f, 60f)]
    [TestCase(6.0f, 45f)]
    public void FullAssistAlwaysScoresFalling(float distance, float angle)
    {
        Vector3 to = new Vector3(distance * 0.6f, 3.05f, distance * 0.8f);
        Vector3 sloppyThrow = new Vector3(-1f, 0.2f, 0.5f);

        Vector3 v = ShotAssist.Assisted(sloppyThrow, From, to, G, Profile(1f, 1f, 1f, angle));

        Assert.Less(Vector3.Distance(PositionAtTargetDistance(v, to, out float vy), to), 0.01f);
        Assert.Less(vy, 0f, "ball should be falling at the rim");
    }

    [Test]
    public void ZeroAssistIsThePureHand()
    {
        Vector3 hand = new Vector3(1f, 2f, 3f);
        Vector3 v = ShotAssist.Assisted(hand, From, new Vector3(0f, 3f, 4f), G, Profile(0f, 0f, 0f));
        Assert.Less(Vector3.Distance(v, hand), 1e-3f);
    }

    [Test]
    public void AimAssistOnlyHalvesTheSideError()
    {
        Vector3 to = new Vector3(0f, 3.05f, 4f);
        Vector3 throw20Left = Quaternion.AngleAxis(-20f, Vector3.up) * new Vector3(0f, 3f, 3f);

        Vector3 v = ShotAssist.Assisted(throw20Left, From, to, G, Profile(0.5f, 1f, 1f));

        Assert.AreEqual(-10f, Mathf.Atan2(v.x, v.z) * Mathf.Rad2Deg, 0.01f);
    }

    [Test]
    public void ForwardSpeedTellsThrowFromDrop()
    {
        Vector3 from = Vector3.zero, hoop = new Vector3(0f, 3f, 4f);
        Assert.Greater(ShotAssist.ForwardSpeed(new Vector3(0f, 2f, 2f), from, hoop), 1.9f);
        Assert.AreEqual(0f, ShotAssist.ForwardSpeed(Vector3.down * 3f, from, hoop), 1e-4f);
    }
}
