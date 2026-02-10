using System;
using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;


[TestFixture]
public class StatsTest
{
    [Test]
    [TestCase(3, 3)]
    [TestCase(2, 3)]
    [TestCase(0, 3)]
    [TestCase(3, 1)]
    [TestCase(-3, 1)]
    [TestCase(3, -1)]
    [TestCase(3, 0)]
    [TestCase(-1, -1)]
    public void Health_SetStartingValue(int current, int max)
    {
        var health = new Health(max, current);
        var correctedMax = Mathf.Max(1, max);
        Assert.IsTrue(health.Max.Value == correctedMax);
        Assert.IsTrue(health.Current.Value == Mathf.Clamp(current, 0, correctedMax));
        Assert.IsTrue(health.Current.Value >= 0);
        Assert.IsTrue(health.Current.Value <= health.Max.Value);
        Assert.IsTrue(health.Max.Value >= 1);
    }

    [Test]
    [TestCase(3, 1)]
    [TestCase(3, 3)]
    [TestCase(3, 4)]
    public void Health_ReturnDecrementedHealth(int health_val, int damage)
    {
        var health = new Health(health_val, health_val);
        health.ChangeCurrent(-damage);
        Assert.IsTrue(health.Current.Value == Math.Clamp(health_val - damage, 0, health_val));
        Assert.IsTrue(health.Current.Value >= 0);
        Assert.IsTrue(health.Current.Value <= health_val);
    }

    [Test]
    [TestCase(2, 3, 1)]
    [TestCase(2, 3, 2)]
    [TestCase(3, 3, 1)]
    public void Health_ReturnIncrementedHealth(int current, int max, int heal)
    {
        var health = new Health(max, current);
        health.ChangeCurrent(heal);
        Debug.Log(health.Current.Value);
        Assert.IsTrue(health.Current.Value == Math.Clamp(current + heal, 0, max));
        Assert.IsTrue(health.Current.Value >= 0);
        Assert.IsTrue(health.Current.Value <= max);
    }

    [Test]
    [TestCase(10)]
    [TestCase(0)]
    [TestCase(-5)]
    public void AttackDamage_SetStartingValue(int value)
    {
        var stat = new AttackDamage(value);

        Assert.IsTrue(stat.Value == Math.Max(0, value));
        Assert.IsTrue(stat.Value >= 0);
    }

    [Test]
    [TestCase(2f)]
    [TestCase(1f)]
    [TestCase(0f)]
    [TestCase(-3f)]
    public void Speed_SetStartingValue(float value)
    {
        var stat = new Speed(value);

        Assert.IsTrue(stat.Value == Math.Max(0, value));
        Assert.IsTrue(stat.Value >= 0);
    }

    [Test]
    [TestCase(2f)]
    [TestCase(1f)]
    [TestCase(0.5f)]
    public void AttackSpeed_SetStartingValue(float value)
    {
        var stat = new AttackSpeed(value);

        Assert.IsTrue(stat.Value == Math.Max(0, value));
        Assert.IsTrue(stat.Value >= 0);
        Assert.IsTrue(stat.Duration.Value == 1f / stat.Value);
    }

    [Test]
    public void AttackSpeed_Duration_Updates_On_Value_Change()
    {
        var stat = new AttackSpeed(2f);

        stat.Value = 4f;

        Assert.AreEqual(0.25f, stat.Duration.Value);
    }

}