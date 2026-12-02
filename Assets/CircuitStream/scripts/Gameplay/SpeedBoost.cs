using UnityEngine;

// Unit 2, Lecture 5, Section 2.
public class SpeedBoost : PowerUp
{
    public float amount;

    public SpeedBoost(string name, float amount) : base(name)
    {
        this.amount = amount;
    }

    public override void Apply(PlayableObject target)
    {
        Debug.Log(target.objectName + " speed " + target.speed
            + " -> " + (target.speed + amount));

        target.speed = target.speed + amount;
    }

    public override string ToString()
    {
        return "+" + amount + " speed";
    }
}
