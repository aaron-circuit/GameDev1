using System.Collections.Generic;
using UnityEngine;

// Unit 2, Lecture 5. The static class from Lecture 2, now holding two of
// tonight's structures.
//
//   Scan        takes a List instead of an array. The loop inside did not
//               change at all -- that is the point of the slide.
//   RemoveDead  the one thing a list can do that an array cannot.
//   killFeed    a Queue. First in, first out, and the oldest falls off.
public static class GameStats
{
    public static int score;
    public static int enemiesAlive;
    public static int enemiesKilled;

    // SECTION 3. A QUEUE is a line at a door: things join the back and leave
    // from the front. This is the kill feed in the corner of every shooter
    // you have played -- it shows the last three events and forgets the rest.
    private static Queue<string> killFeed = new Queue<string>();

    private const int feedLength = 3;

    public static void AddScore(int amount)
    {
        score = score + amount;
        Debug.Log("Score is now " + score);
    }

    public static void Reset()
    {
        score = 0;
        enemiesAlive = 0;
        enemiesKilled = 0;
        killFeed.Clear();
    }

    public static void Report()
    {
        Debug.Log("Score " + score
            + " | alive " + enemiesAlive
            + " | killed " + enemiesKilled);
    }

    // SECTION 3. Enqueue puts a line at the back. Dequeue takes one off the
    // front, so the thing that falls off is always the oldest. No indexes, no
    // shuffling, no arithmetic.
    public static void LogKill(string line)
    {
        killFeed.Enqueue(line);

        while (killFeed.Count > feedLength)
        {
            killFeed.Dequeue();
        }
    }

    public static void ShowFeed()
    {
        Debug.Log("--- Kill feed, oldest first ---");

        // Reading a queue with foreach does not empty it. Dequeue is the only
        // thing that takes items out.
        foreach (string line in killFeed)
        {
            Debug.Log("  " + line);
        }
    }

    // SECTION 1. The thing an array cannot do.
    //
    // BACKWARDS, and this matters. RemoveAt shifts everything after it down
    // one place, so walking forwards you step straight over the next entry.
    // Walking backwards, the shift only ever happens behind you.
    public static void RemoveDead(List<IDamageable> list)
    {
        for (int i = list.Count - 1; i >= 0; i--)
        {
            if (!list[i].IsAlive())
            {
                Debug.Log("  clearing " + list[i]);
                list.RemoveAt(i);
            }
        }
    }

    // SECTION 1. One word changed in the signature: IDamageable[] became
    // List<IDamageable>. Everything inside is exactly as you wrote it last
    // lecture, because foreach does not care which one it is handed.
    public static void Scan(List<IDamageable> everything)
    {
        int standing = 0;
        int bounty = 0;

        foreach (IDamageable target in everything)
        {
            Debug.Log("  " + target);

            if (target.IsAlive())
            {
                standing++;

                if (target is Enemy enemy)
                {
                    bounty += enemy.GetScoreValue();
                }
            }
        }

        Debug.Log("Scan: " + standing + " standing, " + bounty + " bounty on the field");
    }
}
