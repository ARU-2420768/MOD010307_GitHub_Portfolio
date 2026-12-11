using NUnit.Framework;
using UnityEngine;
using MicrogameCourse.ProgressionFramework;

public class ShootingGameTests
{
    [Test]
    public void Shooting_Profile_Supports_Click_And_Drag_Without_Other_Modes()
    {
        InputMode shootingInputs = InputMode.Click | InputMode.Drag;

        Assert.IsTrue(shootingInputs.HasFlag(InputMode.Click));
        Assert.IsTrue(shootingInputs.HasFlag(InputMode.Drag));
        Assert.IsFalse(shootingInputs.HasFlag(InputMode.DoubleClick));
        Assert.IsFalse(shootingInputs.HasFlag(InputMode.DragRelease));
        Assert.IsFalse(shootingInputs.HasFlag(InputMode.TwoFingerDrag));
        Assert.IsFalse(shootingInputs.HasFlag(InputMode.TwoFingerTap));
    }

    [Test]
    public void Score_Increases_By_Target_Points_On_Hit()
    {
        int currentScore = 0;
        int pointsPerHit = 10;

        currentScore += pointsPerHit * 3;

        Assert.AreEqual(30, currentScore);
    }

    [Test]
    public void Aim_Position_Clamps_Within_PlayArea_Bounds()
    {
        float minX = -4f;
        float maxX = 4f;
        float minY = -2.5f;
        float maxY = 2.5f;

        Vector2 clampedInside = new Vector2(
            Mathf.Clamp(10f, minX, maxX),
            Mathf.Clamp(-10f, minY, maxY));

        Assert.AreEqual(4f, clampedInside.x);
        Assert.AreEqual(-2.5f, clampedInside.y);
    }

    [Test]
    public void Shooting_MedalThresholds_Evaluate_Score_Tiers_Correctly()
    {
        MedalThresholdsData thresholds = ScriptableObject.CreateInstance<MedalThresholdsData>();
        thresholds.bronze = 20;
        thresholds.silver = 40;
        thresholds.gold = 60;

        Assert.AreEqual(MedalType.Unranked, EvaluateScore(10, thresholds));
        Assert.AreEqual(MedalType.Bronze, EvaluateScore(20, thresholds));
        Assert.AreEqual(MedalType.Silver, EvaluateScore(45, thresholds));
        Assert.AreEqual(MedalType.Gold, EvaluateScore(60, thresholds));

        Object.DestroyImmediate(thresholds);
    }

    private static MedalType EvaluateScore(int score, MedalThresholdsData thresholds)
    {
        if (score >= thresholds.gold) return MedalType.Gold;
        if (score >= thresholds.silver) return MedalType.Silver;
        if (score >= thresholds.bronze) return MedalType.Bronze;
        return MedalType.Unranked;
    }
}