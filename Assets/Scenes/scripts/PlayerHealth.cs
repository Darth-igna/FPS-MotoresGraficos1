using TMPro;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField] private int maxHealth = 100;
    [SerializeField] private TMP_Text healthText;

    private int health;

    void Start()
    {
        health = maxHealth;
        UpdateText();
    }

    public void TakeDamage(int amount)
    {
        if (!GameController.Instance.IsPlaying())
            return;

        health = Mathf.Clamp(health - amount, 0, maxHealth);
        UpdateText();

        if (health == 0)
            GameController.Instance.Defeat();
    }

    public bool Heal(int amount)
    {
        if (health >= maxHealth)
            return false;

        health = Mathf.Clamp(health + amount, 0, maxHealth);
        UpdateText();
        return true;
    }

    void UpdateText()
    {
        healthText.text = "Vida: " + health + " / " + maxHealth;
    }
}