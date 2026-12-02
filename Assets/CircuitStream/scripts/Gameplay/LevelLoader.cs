using System.Collections.Generic;
using UnityEngine;

// Unit 2, Lecture 5. Still the only MonoBehaviour, and still the file you
// press Play on.
//
// The arrays are gone from this file, and nothing else changed to make that
// happen. Three things to look at, in the order they run:
//
//   1. enemies is a List, so a reinforcement can arrive mid-level and the
//      dead can be cleared off the field.
//   2. PowerUpTable looks a pickup up by name; the Player counts what it is
//      carrying in a dictionary of its own.
//   3. The kill feed is a Queue that only ever holds the last three events.
public class LevelLoader : MonoBehaviour
{
    private Player player;
    private List<Enemy> enemies;
    private List<IDamageable> everything;
    private CargoPod pod;

    void Start()
    {

        Debug.Log("--- Level start ---");

        GameStats.Reset();

        player = new Player("Aaron");
        

        // SECTION 1. A List, not an array. No size is decided up front, and
        // Add is how things get in.
        enemies = new List<Enemy>();
        enemies.Add(new MeleeEnemy());
        enemies.Add(new ShooterEnemy());
        enemies.Add(new ExploderEnemy());
        enemies.Add(new MachineGunEnemy());

        pod = new CargoPod("Cargo pod", 30);

        // Count, not Length. A list knows how many things are in it.
        Debug.Log("--- Level loaded, " + enemies.Count + " enemies ---");

        // An array cannot do this. Reinforcements arrive.
        enemies.Add(new ShooterEnemy());
        Debug.Log("Reinforcement: now " + enemies.Count + " enemies");

        // SECTION 1. The list of everything shootable, BUILT rather than
        // typed out. Last lecture this was six names in a hand-written array;
        // add a sixth enemy now and these four lines still cover it.
        everything = new List<IDamageable>();

        foreach (Enemy e in enemies)
        {
            everything.Add(e);
        }

        everything.Add(player);
        everything.Add(pod);


        GameManager.Instance.Begin(player, enemies, everything);


        // TODO 3. Once GameManager.Begin exists, the round moves there and
        // this one line replaces everything below it:
        //
        //     
        //
        // No reference passed in, nothing dragged into this script. The
        // Instance is simply there, because Awake ran before this Start did.


        player.Shoot();

        // TODO 7. And the power-up from the assignment:
        //
            Debug.Log("--- Picking things up ---");
            player.Pickup(PowerUpTable.Get("Overdrive"));
            player.Shoot();

        Debug.Log("--- Scan ---");
        GameStats.Scan(everything);

        player.Shoot();

        foreach (Enemy e in enemies)
        {
            e.Shoot();
        }

        // SECTION 2. The shelf, printed. Three keys, three power-ups.
        Debug.Log("--- The shelf ---");
        PowerUpTable.ListAll();

        // Take some damage first, so the Medkits have something to do.
        Debug.Log("--- Picking things up ---");
        player.TakeDamage(40);

        // Each of these is a dictionary lookup by name, then whatever that
        // power-up does. Two Medkits, so the backpack counts to two.
        player.Pickup(PowerUpTable.Get("Medkit"));
        player.Pickup(PowerUpTable.Get("Medkit"));
        player.Pickup(PowerUpTable.Get("Damage Chip"));
        player.Pickup(PowerUpTable.Get("Jet Boots"));

        // A key that is not on the shelf. No crash, no pickup, and the
        // backpack never hears about it.
        player.Pickup(PowerUpTable.Get("Mystery Box"));

        player.ReportBackpack();

        // One question, straight to the answer. No loop.
        Debug.Log("Medkits carried: " + player.HowMany("Medkit"));

        // The Damage Chip went in, so the Pistol hits harder than it did in
        // Lecture 1.
        player.Shoot();

        // SECTION 1. One bullet, one List, and Bullet has an overload that
        // takes it.
        Debug.Log("--- One bullet, the whole field ---");
        Bullet bullet = new Bullet(20f, 12);
        bullet.OccurDamage(everything);

        // Clear the four originals off the field. The reinforcement survives.
        Debug.Log("--- Clearing the field ---");
        enemies[0].TakeDamage(100);
        enemies[1].TakeDamage(100);
        enemies[2].TakeDamage(100);
        enemies[3].TakeDamage(100);

        // SECTION 1. The list shrinks. The `enemies` roster keeps its dead on
        // purpose -- it is who turned up. `everything` is who is still
        // standing, and that is the one worth cleaning.
        Debug.Log("--- Who is left ---");
        GameStats.RemoveDead(everything);
        Debug.Log("Still on the field: " + everything.Count);
        GameStats.Scan(everything);

        // SECTION 3. Four enemies died. The queue kept the last three.
        GameStats.ShowFeed();

        GameStats.Report();

        GameSaver.SaveGame("Level1", player);

        Player loadedPlayer = GameSaver.LoadGame("Level1");
        loadedPlayer.ReportBackpack();



    }

    public void SaveData(string saveName)
    {
        
    }



}
