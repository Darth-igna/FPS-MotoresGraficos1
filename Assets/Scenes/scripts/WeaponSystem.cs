using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class Weapon
{
    public string name;
    public int damage = 10;
    public float fireRate = 3f;
    public int pellets = 1;
    public float spread = 0f;
    public float range = 100f;
    public bool automatic = false;
    public bool useProjectile = false;
    public int maxAmmo = 30;
    public int ammo = 0;
    public bool owned = false;
    public float nextFireTime = 0f;
}


public class WeaponSystem : MonoBehaviour
{
    [SerializeField] private Rigidbody projectilePrefab;
    [SerializeField] private Transform[] muzzles;
    [SerializeField] private TMP_Text ammoText;
    [SerializeField] private float projectileForce = 20f;
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip[] shotSounds;

    private Weapon[] weapons;
    private int current = 0;
    private Transform cam;

    void Awake()
    {
        weapons = new Weapon[]
        {
            new Weapon { name = "Pistola", damage = 12, fireRate = 3f, useProjectile = true,
                         maxAmmo = 60, ammo = 60, owned = true },

            new Weapon { name = "Escopeta", damage = 6, fireRate = 1.2f, pellets = 8,
                         spread = 0.08f, range = 25f, maxAmmo = 20 },

            new Weapon { name = "Rifle", damage = 8, fireRate = 10f, automatic = true,
                         spread = 0.01f, maxAmmo = 120 }
        };
    }

    void Start()
    {
        cam = Camera.main.transform;
        UpdateText();
    }

    void Update()
    {
        if (!GameController.Instance.IsPlaying())
            return;

        ChangeWeapon();
        Shoot();
    }

    //Cambio de arma (Input System)
    void ChangeWeapon()
    {
        Keyboard keyboard = Keyboard.current;

        if (keyboard.digit1Key.wasPressedThisFrame) Equip(0);
        if (keyboard.digit2Key.wasPressedThisFrame) Equip(1);
        if (keyboard.digit3Key.wasPressedThisFrame) Equip(2);

        float scroll = Mouse.current.scroll.ReadValue().y;
        if (scroll > 0f) NextWeapon(1);
        if (scroll < 0f) NextWeapon(-1);
    }

    void Equip(int index)
    {
        if (!weapons[index].owned)
            return;

        current = index;
        UpdateText();
    }

    void NextWeapon(int direction)
    {
        int i = current;

        for (int n = 0; n < weapons.Length; n++)
        {
            i = (i + direction + weapons.Length) % weapons.Length;

            if (weapons[i].owned)
            {
                Equip(i);
                return;
            }
        }
    }

    //Disparo
    void Shoot()
    {
        Weapon w = weapons[current];
        Mouse mouse = Mouse.current;

        bool pressed = w.automatic ? mouse.leftButton.isPressed
                                   : mouse.leftButton.wasPressedThisFrame;

        if (!pressed || Time.time < w.nextFireTime || w.ammo <= 0)
            return;

        w.ammo--;
        w.nextFireTime = Time.time + 1f / w.fireRate;
        if (audioSource != null && current < shotSounds.Length && shotSounds[current] != null)
            audioSource.PlayOneShot(shotSounds[current]);
        else
            Debug.Log("Falta el sonido del arma " + current);

        if (w.useProjectile)
            ShootProjectile(w);
        else
            ShootRaycast(w);

        UpdateText();
    }

    void ShootProjectile(Weapon w)
    {
        foreach (Transform muzzle in muzzles)
        {
            Rigidbody bullet = Instantiate(projectilePrefab, muzzle.position, muzzle.rotation);
            bullet.GetComponent<Projectile>().damage = w.damage;
            bullet.AddForce(muzzle.forward * projectileForce, ForceMode.Impulse);
        }
    }

    void ShootRaycast(Weapon w)
    {
        for (int i = 0; i < w.pellets; i++)
        {
            Vector3 direction = cam.forward
                              + cam.right * Random.Range(-w.spread, w.spread)
                              + cam.up * Random.Range(-w.spread, w.spread);

            RaycastHit hit;
            if (Physics.Raycast(cam.position, direction, out hit, w.range,
                                ~0, QueryTriggerInteraction.Ignore))
            {
                Enemy enemy = hit.collider.GetComponentInParent<Enemy>();

                if (enemy != null)
                    enemy.TakeDamage(w.damage);
            }
        }
    }

    //Lo llaman los Pickups
    public void GiveWeapon(int index, int amount)
    {
        Weapon w = weapons[index];
        w.owned = true;
        w.ammo = Mathf.Min(w.ammo + amount, w.maxAmmo);
        Equip(index);
    }

    public bool AddAmmo(int index, int amount)
    {
        if (index < 0)
            index = RandomOwnedWeapon();

        Weapon w = weapons[index];

        if (w.ammo >= w.maxAmmo)
            return false;

        w.ammo = Mathf.Min(w.ammo + amount, w.maxAmmo);
        UpdateText();
        return true;
    }

    int RandomOwnedWeapon()
    {
        int i = Random.Range(0, weapons.Length);

        while (!weapons[i].owned)
            i = Random.Range(0, weapons.Length);

        return i;
    }

    void UpdateText()
    {
        Weapon w = weapons[current];
        ammoText.text = w.name + ": " + w.ammo + " / " + w.maxAmmo;

        if (w.ammo <= 0)
            ammoText.text += "  (SIN MUNICIÓN)";
    }
}