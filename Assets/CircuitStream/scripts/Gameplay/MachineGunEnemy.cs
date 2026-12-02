using UnityEngine;

// Unit 2, Lecture 4, Section 2. Worth the most, because it is the hardest to
// kill -- and now the clearest example of tonight's two words in one file.
//
//   OVERRIDE  Shoot()         replaces the version PlayableObject wrote.
//   OVERLOAD  Shoot(burst)    picks a different Shoot on Weapon.
//
// One line, both ideas. The burst loop moved into Weapon, where a shotgun or
// a flak cannon can use it too.
public class MachineGunEnemy : Enemy
{
    public int burst = 3;

    public override int GetScoreValue()
    {
        return 20;
    }

    public MachineGunEnemy() : base("Machine Gun", 1.5f, 80, EnemyType.MachineGun)
    {
        //weapon = new Weapon("Machine Gun", 5, 30f);
    }

    public override void Shoot()
    {
        weapon.Shoot(burst);
    }
}
