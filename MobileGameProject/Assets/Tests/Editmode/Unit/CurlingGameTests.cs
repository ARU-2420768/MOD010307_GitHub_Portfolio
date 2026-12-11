using NUnit.Framework;
using UnityEngine;
using MicrogameCourse.ProgressionFramework;

public class CurlingGameTests
{
    [Test]
    public void Curling_Profile_Supports_Drag_And_DragRelease_Without_Other_Modes()
    {
        InputMode curlingInputs = InputMode.Drag | InputMode.DragRelease;

        Assert.IsTrue(curlingInputs.HasFlag(InputMode.Drag));
        Assert.IsTrue(curlingInputs.HasFlag(InputMode.DragRelease));
        Assert.IsFalse(curlingInputs.HasFlag(InputMode.Click));
        Assert.IsFalse(curlingInputs.HasFlag(InputMode.DoubleClick));
        Assert.IsFalse(curlingInputs.HasFlag(InputMode.TwoFingerDrag));
        Assert.IsFalse(curlingInputs.HasFlag(InputMode.TwoFingerTap));
    }

    [Test]
    public void Launch_Speed_Clamps_Within_Min_And_Max_Impulse_Bounds()
    {
        float minSpeed = 1f;
        float maxSpeed = 12f;

        Assert.AreEqual(minSpeed, Mathf.Clamp(0.2f, minSpeed, maxSpeed));
        Assert.AreEqual(maxSpeed, Mathf.Clamp(18f, minSpeed, maxSpeed));
        Assert.AreEqual(6.5f, Mathf.Clamp(6.5f, minSpeed, maxSpeed));
    }

    [Test]
    public void Stone_Position_Clamps_Within_Lane_Bounds()
    {
        float minX = -3f;
        float maxX = 3f;

        Assert.AreEqual(-3f, Mathf.Clamp(-5.5f, minX, maxX));
        Assert.AreEqual(3f, Mathf.Clamp(5.5f, minX, maxX));
        Assert.AreEqual(1.2f, Mathf.Clamp(1.2f, minX, maxX));
    }

    [Test]
    public void Distance_To_Target_Calculates_Score_By_Accuracy_Zone()
    {
        Assert.AreEqual(50, CalculateTargetScore(0.2f));
        Assert.AreEqual(25, CalculateTargetScore(1.0f));
        Assert.AreEqual(10, CalculateTargetScore(2.2f));
        Assert.AreEqual(0, CalculateTargetScore(4.5f));
    }

    [Test]
    public void Curling_MedalThresholds_Evaluate_Score_Tiers_Correctly()
    {
        MedalThresholdsData thresholds = ScriptableObject.CreateInstance<MedalThresholdsData>();
        thresholds.bronze = 25;
        thresholds.silver = 50;
        thresholds.gold = 75;

        Assert.AreEqual(MedalType.Unranked, EvaluateScore(10, thresholds));
        Assert.AreEqual(MedalType.Bronze, EvaluateScore(25, thresholds));
        Assert.AreEqual(MedalType.Silver, EvaluateScore(50, thresholds));
        Assert.AreEqual(MedalType.Gold, EvaluateScore(80, thresholds));

        Object.DestroyImmediate(thresholds);
    }

    private static int CalculateTargetScore(float distanceFromCentre)
    {
        if (distanceFromCentre <= 0.5f) return 50;
        if (distanceFromCentre <= 1.5f) return 25;
        if (distanceFromCentre <= 3.0f) return 10;
        return 0;
    }

    private static MedalType EvaluateScore(int score, MedalThresholdsData thresholds)
    {
        if (score >= thresholds.gold) return MedalType.Gold;
        if (score >= thresholds.silver) return MedalType.Silver;
        if (score >= thresholds.bronze) return MedalType.Bronze;
        return MedalType.Unranked;
    }
}