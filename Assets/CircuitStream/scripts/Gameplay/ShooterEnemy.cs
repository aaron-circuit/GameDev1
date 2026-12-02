using UnityEngine;

// Unit 2, Lecture 3.
//
// Still happy with the base class's Shoot(), so it still does not override
// it. But GetScoreValue is ABSTRACT, not virtual -- there is no base version to
// fall back on, so this class has no choice but to answer.
//
// That is the difference in one file: virtual is an offer, abstract is a
// demand.
public class ShooterEnemy : Enemy
{
    public override int GetScoreValue()
    {
        return 15;
    }

    public ShooterEnemy() : base("Shooter", 2f, 40, EnemyType.Shooter)
    {
        //weapon = new Weapon("Rifle", 12, 20f);
    }

}
