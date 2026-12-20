using KneeFit.Baseball;
using NUnit.Framework;
using UnityEngine;

public class PitchMathTests
{
    [Test]
    public void ArrivesAtTargetInFlightTime()
    {
        Vector3 from = new Vector3(0f, 1f, 6f), to = new Vector3(0.3f, 1.9f, 0.35f);
        const float t = 1.4f, g = 9.81f;

        Vector3 v = PitchMath.LaunchVelocity(from, to, t, g);
        Vector3 arrival = from + v * t - 0.5f * g * t * t * Vector3.up;

        Assert.Less(Vector3.Distance(arrival, to), 1e-3f);
    }

    [Test]
    public void TargetIsAboveTiptoeAndBeside()
    {
        Vector3 p = PitchMath.Target(Vector3.zero, Vector3.forward, 1.66f, 0.25f, 0.3f);

        Assert.AreEqual(0.3f, p.x, 1e-4f, "lateral offset to the right");
        Assert.AreEqual(1.91f, p.y, 1e-4f, "tiptoe height + height above");
        Assert.AreEqual(0.35f, p.z, 1e-4f, "in front of the patient");
    }

    [Test]
    public void ArcRisesOnlyTheChosenHeight()
    {
        Vector3 from = new Vector3(0f, 1f, 6f), to = new Vector3(0f, 1.9f, 0.35f);
        const float t = 1.8f, arc = 0.6f;
        float g = PitchMath.ArcGravity(arc, t);

        Vector3 v = PitchMath.LaunchVelocity(from, to, t, g);
        float half = t / 2f;
        float yMid = from.y + v.y * half - 0.5f * g * half * half;
        float lineMid = (from.y + to.y) / 2f;

        Assert.AreEqual(arc, yMid - lineMid, 1e-3f, "midpoint is arc metres above the straight line");
        Assert.Less(g, 9.81f, "a slow ball floats instead of lobbing metres up");
    }
}
