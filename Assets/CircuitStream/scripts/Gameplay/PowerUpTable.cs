using System.Collections.Generic;
using UnityEngine;

// Unit 2, Lecture 5, Section 2. The shelf every pickup is taken from.
//
// A DICTIONARY is a lookup table. You hand it a KEY and it hands back a
// VALUE. Here the key is what the pickup is called and the value is the
// power-up itself.
//
// The other way to do this is a List<PowerUp> and a loop that compares names
// until it finds a match. That works too, and it does more work every time
// you add a pickup. A dictionary goes straight to the shelf instead of
// walking down it.
//
// Static, because there is exactly one catalogue in the game. Same test as
// GameStats in Lecture 2.
public static class PowerUpTable
{
    // A dictionary can be filled in as you declare it. Each line is one
    // key-value pair: { key, value }.
    private static Dictionary<string, PowerUp> table = new Dictionary<string, PowerUp>()
    {
        { "Medkit",      new HealthPack("Medkit", 25) },
        { "Damage Chip", new DamageBoost("Damage Chip", 5) },
        { "Jet Boots",   new SpeedBoost("Jet Boots", 2f) },
        { "Overdrive",   new TimedDamageBoost("Overdrive", 20, 2f) }
    };

    // TryGetValue is the safe way in, and it answers two questions at once:
    // is the key there, and if so what is under it.
    //
    // The unsafe way is table["Mystery Box"], which throws
    // KeyNotFoundException and takes the game down with it.
    public static PowerUp Get(string name)
    {
        PowerUp found;

        if (table.TryGetValue(name, out found))
        {
            return found;
        }

        Debug.Log("There is no pickup called " + name);
        return null;
    }

    // foreach over a dictionary hands you a KeyValuePair, not a value. Both
    // halves are right there: entry.Key and entry.Value.
    public static void ListAll()
    {
        Debug.Log("On the shelf: " + table.Count + " kinds of pickup");

        foreach (KeyValuePair<string, PowerUp> entry in table)
        {
            Debug.Log("  " + entry.Key + ": " + entry.Value);
        }
    }
}
