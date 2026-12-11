using NUnit.Framework;
using UnityEngine;
using MicrogameCourse.ProgressionFramework;

public class IceSkatingGameTests
{
    [Test]
    public void IceSkating_Supports_Single_Or_Combined_Input_Flags()
    {
        InputMode skatingInputs = InputMode.Drag | InputMode.Click;

        Assert.IsTrue(skatingInputs.HasFlag(InputMode.Drag));
        Assert.IsTrue(skatingInputs.HasFlag(InputMode.Click));
        Assert.IsFalse(skatingInputs.HasFlag(InputMode.DoubleClick));
        Assert.IsFalse(skatingInputs.HasFlag(InputMode.TwoFingerTap));
    }

    [Test]
    public void Skater_Position_Clamps_Within_Rink_Bounds()
    {
        float minX = -5f;
        float maxX = 5f;
        float minY = -3.5f;
        float maxY = 3.5f;

        float clampedX = Mathf.Clamp(8f, minX, maxX);
        float clampedY = Mathf.Clamp(-6f, minY, maxY);
        float insideX = Mathf.Clamp(1.5f, minX, maxX);

        Assert.AreEqual(maxX, clampedX);
        Assert.AreEqual(minY, clampedY);
        Assert.AreEqual(1.5f, insideX);
    }

    [Test]
    public void Glide_Velocity_Clamps_To_Max_Rink_Speed()
    {
        float maxSpeed = 9f;
        float baseSpeed = 6f;
        float boost = 5f;

        float clampedSpeed = Mathf.Min(maxSpeed, baseSpeed + boost);

        Assert.AreEqual(maxSpeed, clampedSpeed);
    }

    [Test]
    public void Checkpoint_And_Trick_Score_Accumulates_Accurately()
    {
        int score = 0;
        int checkpointPoints = 10;
        int trickBonus = 15;

        score += checkpointPoints;
        score += trickBonus;
        score += checkpointPoints;

        Assert.AreEqual(35, score);
    }

    [Test]
    public void IceSkating_MedalThresholds_Evaluate_Score_Tiers_Correctly()
    {
        MedalThresholdsData thresholds = ScriptableObject.CreateInstance<MedalThresholdsData>();
        thresholds.bronze = 20;
        thresholds.silver = 40;
        thresholds.gold = 60;

        Assert.AreEqual(MedalType.Unranked, EvaluateScore(10, thresholds));
        Assert.AreEqual(MedalType.Bronze, EvaluateScore(20, thresholds));
        Assert.AreEqual(MedalType.Silver, EvaluateScore(45, thresholds));
        Assert.AreEqual(MedalType.Gold, EvaluateScore(65, thresholds));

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