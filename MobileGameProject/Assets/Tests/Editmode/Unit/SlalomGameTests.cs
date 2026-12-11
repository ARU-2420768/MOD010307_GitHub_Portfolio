using NUnit.Framework;
using UnityEngine;
using MicrogameCourse.ProgressionFramework;

public class SlalomGameTests
{
    [Test]
    public void GateConnection_BitwiseMask_Matches_Valid_Position()
    {
        int currentLocation = 7; // Position7 = 64 (1 << 6)
        GateConnection currentMask = (GateConnection)(1 << (currentLocation - 1));
        GateConnection allowedEntryMask = GateConnection.Position6 | GateConnection.Position7 | GateConnection.Position8;

        Assert.AreEqual(GateConnection.Position7, currentMask);
        Assert.AreNotEqual(GateConnection.None, allowedEntryMask & currentMask);
    }

    [Test]
    public void GateConnection_BitwiseMask_Rejects_Incompatible_Position()
    {
        int currentLocation = 2; // Position2 = 2 (1 << 1)
        GateConnection currentMask = (GateConnection)(1 << (currentLocation - 1));
        GateConnection allowedEntryMask = GateConnection.Position7 | GateConnection.Position8;

        Assert.AreEqual(GateConnection.Position2, currentMask);
        Assert.AreEqual(GateConnection.None, allowedEntryMask & currentMask);
    }

    [Test]
    public void GateConnection_None_Does_Not_Match_Active_Position()
    {
        GateConnection currentMask = GateConnection.Position1;

        Assert.AreEqual(GateConnection.None, GateConnection.None & currentMask);
    }

    [Test]
    public void GateLocation_Clamps_Within_Valid_PlayArea_Columns()
    {
        int minColumn = 1;
        int maxColumn = 13;

        Assert.AreEqual(1, Mathf.Clamp(-1, minColumn, maxColumn));
        Assert.AreEqual(13, Mathf.Clamp(15, minColumn, maxColumn));
        Assert.AreEqual(7, Mathf.Clamp(7, minColumn, maxColumn));
    }

    [Test]
    public void MedalThresholds_Evaluate_Score_Tiers_Correctly()
    {
        MedalThresholdsData thresholds = ScriptableObject.CreateInstance<MedalThresholdsData>();
        thresholds.bronze = 5;
        thresholds.silver = 10;
        thresholds.gold = 15;

        Assert.AreEqual(MedalType.Unranked, EvaluateScore(3, thresholds));
        Assert.AreEqual(MedalType.Bronze, EvaluateScore(5, thresholds));
        Assert.AreEqual(MedalType.Silver, EvaluateScore(10, thresholds));
        Assert.AreEqual(MedalType.Gold, EvaluateScore(15, thresholds));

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