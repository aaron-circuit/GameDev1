using UnityEngine;

// Unit 2, Lecture 4, Section 1. The pod from last lecture, plus ToString().
//
// Still inherits from nothing. It does not need to: ToString() comes from
// `object`, and every class in C# has one whether it asked or not.
//
// So the pod prints itself in the same loop as the Player, with no base class
// in common and no if-statement anywhere.
public class CargoPod : IDamageable
{
    public string podName;

    private Health health;

    public CargoPod(string name, int maxHealth)
    {
        podName = name;
        health = new Health(maxHealth);
    }

    public void TakeDamage(int amount)
    {
        health.DeductHealth(amount);
        Debug.Log(podName + " buckles, " + health.CurrentHealth + " left");

        if (health.IsDead())
        {
            Debug.Log(podName + " breaks open");
        }
    }

    public bool IsAlive()
    {
        return !health.IsDead();
    }

    public override string ToString()
    {
        return podName + " " + health.CurrentHealth + "/" + health.MaxHealth;
    }
}
