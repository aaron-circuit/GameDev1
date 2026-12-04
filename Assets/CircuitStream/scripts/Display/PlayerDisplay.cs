using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerDisplay : MonoBehaviour
{

    [SerializeField] private Transform weaponHolder;
    [SerializeField] private float playerSpeed = 2f;
    [SerializeField] private float accel = 0.0025f;

    [SerializeField] private float turnSpeed = 2f;
    [SerializeField] private float stopDampening = 0.99f;

    [SerializeField] private ParticleSystem thrustParticles;

    [Header("Player Input")]
    [SerializeField] private InputActionReference forwardAction, turnAction;

    private Player player;
    private Rigidbody2D rb2D;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void OnEnable()
    {
        GameManager.OnPlayerChanged += OnPlayerChanged;

        player = new Player("Me");
        player.speed = 0;
    }

    private void OnDisable()
    {
        GameManager.OnPlayerChanged -= OnPlayerChanged;
    }

    void Start()
    {
        rb2D = GetComponent<Rigidbody2D>();
        SetThrustParticlesActive(false);
    }



    void Update()
    {
        // if(Keyboard.current.wKey.isPressed)
        // {
        //     player.speed = Mathf.Clamp(player.speed + accel, 0, playerSpeed);
        // }
        // else
        // {
        //     player.speed *= stopDampening;
        // }

        // transform.position += transform.up * player.speed * Time.deltaTime;

    }



    
    void FixedUpdate()
    {
        
        if(Keyboard.current.wKey.isPressed && rb2D != null && player != null)
        {
            rb2D.AddForce(transform.up * playerSpeed, ForceMode2D.Force);
            SetThrustParticlesActive(true);
        }
        else
        {
            SetThrustParticlesActive(false);
        }


        if(turnAction != null && rb2D != null && player != null)
        {
            rb2D.AddTorque(turnAction.action.ReadValue<float>());
        }



        //if(Keyboard.current.dKey.isPressed && rb2D != null && player != null)
        //{
        //    rb2D.AddTorque(-turnSpeed);
        //}

        //if(Keyboard.current.aKey.isPressed && rb2D != null && player != null)
        //{
        //    rb2D.AddTorque(turnSpeed);
        //}


    }

    private void OnPlayerChanged(Player newPlayer)
    {
        player = newPlayer;
    }

    public void EquipWeapon(string weaponName, WeaponDamage damage)
    {
        // Logic to equip the weapon to the player
        Debug.Log("Equipped weapon: " + weaponName + " with damage: " + damage);
        Weapon newWeapon = new Weapon(weaponName, damage);
        player.SetWeapon(newWeapon);

        if (newWeapon.damage.weaponEquippedPrefab != null)
        {
            GameObject newWeaponObject = GameObject.Instantiate(newWeapon.damage.weaponEquippedPrefab);
            newWeaponObject.transform.SetParent(weaponHolder);
            newWeaponObject.transform.localPosition = Vector3.zero;
            newWeaponObject.transform.localRotation = Quaternion.identity;
        }
    }

    public void SetThrustParticlesActive(bool active)
    {
        if (thrustParticles != null)
        {
            if (active)
            {
                thrustParticles.Play();
            }
            else
            {
                thrustParticles.Stop();
            }
        }
    }
    


}
