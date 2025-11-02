using UnityEngine;

public class Health : MonoBehaviour {
    [SerializeField] private HealthUI _ui;
    private int _maxHealth;
    private int _currentHealth;

    public void SetMax(int max) {
        _maxHealth = max;
        UpdateHealthUI();
    }

    public void SetCurrent(int current) {
        _currentHealth = current;
        UpdateHealthUI();
    }

    public void ApplyDamage(int damage) { 
        _currentHealth -= damage;
        UpdateHealthUI();
    }

    public void UpdateHealthUI() {
        _ui.UpdateHealthUI(_maxHealth, _currentHealth);
    }
}
