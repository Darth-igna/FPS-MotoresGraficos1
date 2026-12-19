using UnityEngine;

public enum PickupType { Weapon, Ammo, Health, Coin }

public class Pickup : MonoBehaviour
{
    [SerializeField] private PickupType type;
    [SerializeField] private int weaponIndex = 0;
    [SerializeField] private int amount = 20;
    [SerializeField] private float lifeTime = 0f;

    void Start()
    {
        if (lifeTime > 0f)
            Destroy(gameObject, lifeTime);
    }

    void Update()
    {
        transform.Rotate(0f, 90f * Time.deltaTime, 0f);
    }

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        bool used = false;

        if (type == PickupType.Weapon)
        {
            other.GetComponentInParent<WeaponSystem>().GiveWeapon(weaponIndex, amount);
            used = true;
        }
        else if (type == PickupType.Ammo)
        {
            used = other.GetComponentInParent<WeaponSystem>().AddAmmo(weaponIndex, amount);
        }
        else if (type == PickupType.Health)
        {
            used = other.GetComponentInParent<PlayerHealth>().Heal(amount);
        }
        else if (type == PickupType.Coin)
        {
            GameController.Instance.AddCoin();
            used = true;
        }

        if (used)
            Destroy(gameObject);
    }
}