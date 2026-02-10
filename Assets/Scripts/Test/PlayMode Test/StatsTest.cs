using System;
using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;


[TestFixture]
public class StatsTest
{
    [UnityTest]
    public IEnumerator Health_Becomes_Invulnerable_After_Damage()
    {
        var health = new Health(max: 10, current: 10, invulTime: 0.2f);

        health.ChangeCurrent(-1);

        Assert.IsTrue(health.IsInvulnerable.Value);

        yield return null;
    }

    [UnityTest]
    public IEnumerator Health_Invulnerability_Ends_After_Time()
    {
        var health = new Health(max: 10, current: 10, invulTime: 0.1f);

        health.ChangeCurrent(-1);
        Assert.IsTrue(health.IsInvulnerable.Value);

        yield return new WaitForSeconds(0.15f);

        Assert.IsFalse(health.IsInvulnerable.Value);
    }

    [UnityTest]
    public IEnumerator Health_Ignores_Damage_While_Invulnerable()
    {
        var health = new Health(max: 10, current: 10, invulTime: 0.5f);

        health.ChangeCurrent(-1);
        var valueAfterFirstHit = health.Current.Value;

        // второй урон во время неуязвимости
        health.ChangeCurrent(-5);

        Assert.AreEqual(valueAfterFirstHit, health.Current.Value);

        yield return null;
    }

    [UnityTest]
    public IEnumerator Health_Can_Take_Damage_After_Invulnerability_Ends()
    {
        var health = new Health(max: 10, current: 10, invulTime: 0.1f);

        health.ChangeCurrent(-1);
        yield return new WaitForSeconds(0.15f);

        health.ChangeCurrent(-1);

        Assert.AreEqual(8, health.Current.Value);
    }
}