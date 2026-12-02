using System.Collections.Generic;

// Unit 2, Lecture 5, Section 2. The Player gains a backpack.
//
// A LIST would answer "what have I picked up", in order, with duplicates.
// A DICTIONARY answers "how many Medkits am I carrying" in one step, because
// the name IS the way in. That is the question an inventory actually gets
// asked, so that is the structure it wants.
//
// The dictionary is private. Nothing outside this file can put a key in it
// that did not come through Pickup -- same reason CurrentHealth has a private
// setter.
[System.Serializable]
public class Player : PlayableObject
{
    public Dictionary<string, int> backpack;

    public Player(string name) : base(name, 5f, 100)
    {
        
        backpack = new Dictionary<string, int>();
    }

    public void SetWeapon(Weapon newWeapon)
    {
        weapon = newWeapon;
    }


    // PowerUpTable.Get hands back null when the name is not on the shelf, and
    // you cannot pick up something that is not there.
    public void Pickup(PowerUp powerUp)
    {
        if (powerUp == null)
        {
            return;
        }

        // No question about what kind of power-up this is. Last lecture's
        // override does the choosing.
        powerUp.Apply(this);

        // THE COUNTING IDIOM, and it comes up in every game you will write.
        // A key you have never seen starts at one. A key you have goes up by
        // one. ContainsKey asks without throwing.
        if (backpack.ContainsKey(powerUp.powerUpName))
        {
            backpack[powerUp.powerUpName] = backpack[powerUp.powerUpName] + 1;
        }
        else
        {
            backpack[powerUp.powerUpName] = 1;
        }
    }


    public void PopulatePlayerFromJSON(string json)
    {

    }

    // How many of one thing, without a loop and without caring what else is
    // in the bag.
    public int HowMany(string name)
    {
        if (backpack.ContainsKey(name))
        {
            return backpack[name];
        }

        return 0;
    }

    public void ReportBackpack()
    {

    }

    public override void Die()
    {
        base.Die();
        //Debug.Log("GAME OVER. Final score " + GameStats.score);
    }

}
