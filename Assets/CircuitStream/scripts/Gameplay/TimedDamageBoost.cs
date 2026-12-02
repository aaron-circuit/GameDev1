using System.Collections;
using UnityEngine;

// Unit 2, Lecture 6, Section 2. The power-up from the assignment: it makes
// you stronger, and then it stops.
//
// A PowerUp is a plain C# class, not a MonoBehaviour, so it cannot start a
// coroutine itself. It does not need to be one -- it asks the GameManager,
// which is always there and always findable.
public class TimedDamageBoost : PowerUp
{
    public int amount;
    public float seconds;

    public TimedDamageBoost(string name, int amount, float seconds) : base(name)
    {
        this.amount = amount;
        this.seconds = seconds;
    }

    // TODO 7. One line:
    //
    //     GameManager.Instance.StartCoroutine(Run(target));
    public override void Apply(PlayableObject target)
    {
         GameManager.Instance.StartCoroutine(Run(target));

    }

    // TODO 7. Give, wait, take back -- the whole lifetime of the power-up in
    // one method you can read top to bottom:
    //
        private IEnumerator Run(PlayableObject target)
        {
                // target.weapon.damage = target.weapon.damage + amount;
                // Debug.Log(powerUpName + " on: " + target.weapon.weaponName
                //     + " now does " + target.weapon.damage + " for " + seconds + "s");
    
            yield return new WaitForSeconds(seconds);
    
            // target.weapon.damage = target.weapon.damage - amount;
            // Debug.Log(powerUpName + " off: " + target.weapon.weaponName
            //     + " back to " + target.weapon.damage);
        }
    //
    // Then put it on the shelf, in PowerUpTable:
    //
    //     { "Overdrive",   new TimedDamageBoost("Overdrive", 20, 2f) }

    public override string ToString()
    {
        return "+" + amount + " damage for " + seconds + "s";
    }
}
