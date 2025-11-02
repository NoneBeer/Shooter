using UnityEngine;
using UnityEngine.UI;

public class HealthUI : MonoBehaviour
{
    [SerializeField] private Image _healthValue;
    public void UpdateHealthUI(float max, int current) {
        float percent = current / max;
        _healthValue.fillAmount = percent;
    }
}
