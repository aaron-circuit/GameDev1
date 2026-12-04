using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

// Unit 2, Lecture 6. The class tonight is about. Most of it is yours to write.
//
// You already have one global thing: GameStats, a static class holding the
// score. It is still here and it is still right for a tally.
//
// A GameManager needs to do things a static class cannot: run coroutines, sit
// in the scene, and have an Awake(). So it is a MonoBehaviour -- and there
// must only ever be one of it. That is the SINGLETON pattern.
public class GameManager : MonoBehaviour
{
    // TODO 1. The singleton itself. One line:
    //
    public static GameManager Instance { get; private set; }
    //
    // `static` so there is one, shared by everything. `private set` so this
    // file is the only thing that can decide what it points at.

    // TODO 10. Two announcements, once Section 3 arrives:
        //
    public static event Action<int> OnRoundChanged;
    public static event Action<Player> OnPlayerChanged;

    [SerializeField] private Pickups[] pickups;
    [SerializeField] private GameObject pickupPrefab;


    public UnityEvent onRoundOver = new UnityEvent();

    public int round;

    // TODO 3 adds `private Player player;` here, beside these two.
    private Player player;
    private List<Enemy> enemies = null;
    private List<IDamageable> everything = null;

    // TODO 2. Awake runs before any Start, which is what makes the Instance
    // ready before anything goes looking for it.
    //
    void Awake()
    {
        if (Instance != null)
        {
            Debug.Log("A second GameManager woke up. It is removing itself.");
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        Debug.Log("GameManager is awake and ready");
    }
    //
    // The guard is the part people leave out, and it is the part that saves
    // you. Without it, a duplicate silently takes over and the first one's
    // state disappears.

    // TODO 3. The hand-off. LevelLoader builds the level and then gives it
    // to you:
    //
        public void Begin(Player p, List<Enemy> e, List<IDamageable> all)
        {
            player = p;      // add the field for this one
            enemies = e;
            everything = all;
    
            if (OnPlayerChanged != null)
            {
                OnPlayerChanged(player);
            }

            Enemy.OnAnyEnemyDied += SpawnPickupOnEnemy;

            StartCoroutine(RunRound());
        }
    //
    // Then go to LevelLoader and call it. Notice what you do NOT have to do:
    // pass a reference, drag anything, or find anything.

    // TODO 4. The round, start to finish, as if time were free:
    //
        private IEnumerator RunRound()
        {
            round++;
    
            yield return StartCoroutine(Countdown(3));
            yield return StartCoroutine(SpawnWave(2));

            StartCoroutine(SpawnPickups());
    
            Debug.Log("--- Fight ---");
            yield return StartCoroutine(Fight());
    
            Debug.Log("--- Round over ---");

            if (OnRoundChanged != null)
            {
                OnRoundChanged(round);
            }

            onRoundOver.Invoke();

        }

    public List<Pickups> GetPickups()
    {
        List<Pickups> list = new List<Pickups>();

        for (int i = 0; i < pickups.Length; i++)
        {
            for (int j = 0; j < pickups[i].pickupWeight - 1; j++)
            {
                list.Add(pickups[i]);
            }
        }
        return list;

    }


    private IEnumerator SpawnPickups()
    {
        Debug.Log("Spawning pickups...");

        List<Pickups> weightedPickups = GetPickups();


        for (int i = 0; i < 5; i++)
        {
            Pickups pickup = weightedPickups[UnityEngine.Random.Range(0, weightedPickups.Count)];
            Debug.Log("Spawned pickup: " + pickup.pickupName);
            GameObject newPickup = Instantiate(pickupPrefab, new Vector3(UnityEngine.Random.Range(-5f, 5f), 1f, UnityEngine.Random.Range(-5f, 5f)), Quaternion.identity);

            if (newPickup.TryGetComponent<PickupDisplay>(out PickupDisplay display))
            {
                display.SetSprite(pickup.pickupIcon);
            }

            yield return new WaitForSeconds(3f);
        }


    }


    private void SpawnPickupOnEnemy(Enemy e)
    {
        List<Pickups> weightedPickups = GetPickups();

        Pickups pickup = weightedPickups[UnityEngine.Random.Range(0, weightedPickups.Count)];
        Debug.Log("Spawned pickup: " + pickup.pickupName);

        // TODO: NEED THE ENEMY'S POSITION HERE
        GameObject newPickup = Instantiate(
            pickupPrefab, new Vector3(UnityEngine.Random.Range(-5f, 5f), 1f, UnityEngine.Random.Range(-5f, 5f)),
            Quaternion.identity);

        if (newPickup.TryGetComponent<PickupDisplay>(out PickupDisplay display))
        {
            display.SetSprite(pickup.pickupIcon);
        }
    }

    //
    // `yield return StartCoroutine(x)` means: run x, and do not come back to
    // this line until it has finished.

    // TODO 5. Three, two, one:
    //
    private IEnumerator Countdown(int from)
        {
            for (int i = from; i > 0; i--)
            {
                Debug.Log(i + "...");
                yield return new WaitForSeconds(1f);
            }
    
            Debug.Log("GO");
        }

    // TODO 6. Reinforcements, one at a time rather than all at once. Add a
    // ShooterEnemy to both lists, log the new count, then
    // `yield return new WaitForSeconds(0.5f);` before the next one.
    //
    //     private IEnumerator SpawnWave(int count)

    private IEnumerator SpawnWave(int count)
    {

        for (int i = 0; i < count; i++)
        {
            ShooterEnemy enemy = new ShooterEnemy();
            enemies.Add(enemy);
            everything.Add(enemy);
            Debug.Log("Spawned enemy. Total: " + enemies.Count);
            yield return new WaitForSeconds(0.5f);
        }
    }

    // GIVEN. Read it, do not change it.
    private IEnumerator Fight()
    {
        Bullet bullet = new Bullet(20f, 12);
        bullet.OccurDamage(everything);

        yield return new WaitForSeconds(0.5f);

        for (int i = 0; i < enemies.Count; i++)
        {
            enemies[i].TakeDamage(100);
            yield return new WaitForSeconds(0.2f);
        }

        GameStats.RemoveDead(everything);
        Debug.Log("Still on the field: " + everything.Count);
    }

    // GIVEN, both of them. Tonight you read these and run them rather than
    // typing them. Call them from the end of RunRound once TODO 4 is done:
    //
    //     Debug.Log("--- What an exception does to a coroutine ---");
    //     yield return StartCoroutine(Fragile());
    //     yield return StartCoroutine(Careful());
    //     Debug.Log("Still here. The game never stopped.");

    // An exception inside a coroutine stops THAT coroutine, logs once, and
    // leaves everything else running. Step 2 never prints.
    private IEnumerator Fragile()
    {
        Debug.Log("fragile: step 1");
        yield return new WaitForSeconds(0.3f);

        PlayableObject nobody = null;
        nobody.Shoot();

        Debug.Log("fragile: step 2");
    }

    // The same walk, handled. The try/catch is NOT in this method: C# will not
    // let you `yield return` inside a try that has a catch. So the risky line
    // moves into a plain method, and that is where it is caught.
    private IEnumerator Careful()
    {
        Debug.Log("careful: step 1");
        yield return new WaitForSeconds(0.3f);

        TryToShoot();

        Debug.Log("careful: step 2");
    }

    private void TryToShoot()
    {
        // try
        // {
        //     PlayableObject nobody = null;
        //     nobody.Shoot();
        // }
        // catch (NullReferenceException e)
        // {
        //     Debug.LogWarning("careful: handled -- " + e.Message);
        // }
        try
        {
            // Log the output
            Debug.Log("careful: attempting to shoot");


            PlayableObject nobody = null;
            nobody.Shoot();
        }
        catch (NullReferenceException e)
        {
            Debug.LogWarning("careful: handled -- " + e.Message);
        }
    }
}
