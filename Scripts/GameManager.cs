using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    public TMP_Text scoreText;
    private int score = 0;
    
    void Start()
    {
        UpdateScoreText();
    }
    
    // УБРАЛ ТЕСТОВЫЙ Update, ЧТОБЫ НЕ МЕШАЛ В ИГРЕ
    // Если нужно тестировать, верни его обратно
    
    public void AddScore(int points)
    {
        score += points;
        UpdateScoreText();
        Debug.Log("Получено очков: " + points + ". Всего: " + score);
    }
    
    public void RemoveScore(int points)
    {
        score -= points;
        if (score < 0) score = 0;
        UpdateScoreText();
        Debug.Log("Потеряно очков: " + points + ". Всего: " + score);
    }
    
    void UpdateScoreText()
    {
        if (scoreText != null)
        {
            scoreText.text = "Очки: " + score;
            Debug.Log("Текст присвоен: " + scoreText.text + ", TMP_Text активен: " + scoreText.gameObject.activeSelf);  // ДОБАВИЛ ОТЛАДКУ
        }
        else
        {
            Debug.LogError("scoreText НЕ НАЗНАЧЕН!");  // ДОБАВИЛ ОТЛАДКУ
        }
    }
}