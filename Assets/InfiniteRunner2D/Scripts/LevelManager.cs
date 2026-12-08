using UnityEngine;
using TMPro;

public class LevelManager: MonoBehaviour
{
    [Header("UI Level Text")]
    [SerializeField] private TextMeshProUGUI levelText;  // UI’daki "Level X" yazýsý
    [Header("Level Settings")]
    [SerializeField] private int startLevel = 1;
    [SerializeField] private int maxLevel = 20;
    [SerializeField] private float interval = 30f;        // Kaç saniyede bir artsýn

    private int currentLevel;
    private float timer;

    void Start()
    {
        currentLevel = startLevel;
        UpdateUI();
    }

    void Update()
    {
        if (currentLevel >= maxLevel) return;

        timer += Time.deltaTime;

        if (timer >= interval)
        {
            timer = 0f;
            currentLevel++;
            UpdateUI();
        }
    }

    private void UpdateUI()
    {
        if (levelText != null)
            levelText.text = $"Level {currentLevel}";
    }
}
