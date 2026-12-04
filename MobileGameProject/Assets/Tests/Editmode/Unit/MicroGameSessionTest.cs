using UnityEngine;
using MicrogameCourse.Framework;
using NUnit.Framework;
using System.Reflection;

public class MicroGameSessionTest
{
    
    [Test]
    public void TickDown_TakesTheFrameTimeOff()
    {
        // Arrange 
        float remaining = 10f;
        float deltaTime = 0.5f;
        // Act
        float result = MicrogameSession.TickDown(remaining, deltaTime);

        // Assert
        Assert.AreEqual(remaining - deltaTime, result);
    }


    [TestCase(0.5f, 0.5f)]
    [TestCase(0.25f, 0.5f)]
    [TestCase(-0.5f, 0.5f)]
    public void TickDown_DoesNotReturnNegativeValues(float remaining, float deltaTime)
    {
        float result = MicrogameSession.TickDown(remaining, deltaTime);

        Assert.GreaterOrEqual(0f, result);
    }
}
