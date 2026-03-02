using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class EnemyManager : MonoBehaviour
{
    public static EnemyManager Instance;
    public int enemiesDestroyed = 0;
    public TextMeshProUGUI counterText;

    private void Awake() 
    {
        Instance = this;
    }

    public void EnemyDestroyed()
    {
        enemiesDestroyed++;
        UpdateUI(); 
    }
    private void UpdateUI() 
    {
        if (counterText != null) counterText.text = "Eliminados: " + enemiesDestroyed;
    }
}
