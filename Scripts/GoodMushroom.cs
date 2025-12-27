using UnityEngine;

public class GoodMushroom : MonoBehaviour
{
    public int points = 10; // Сколько очков даёт этот гриб
    public GameManager gameManager; // Ссылка на GameManager
    
    void Start()
    {
        // Автоматически находим GameManager на сцене
        if (gameManager == null)
        {
            gameManager = FindFirstObjectByType<GameManager>();  // ИЗМЕНИЛ ЗДЕСЬ
        }
    }
    
    // Срабатывает, когда что-то входит в триггер гриба
    void OnTriggerEnter(Collider other)
    {
        // Проверяем, что это игрок (по тегу)
        if (other.CompareTag("Player"))
        {
            Debug.Log("Собран хороший гриб! +" + points);
            
            // ДОБАВИЛ ПОИСК НА ВСЯКИЙ СЛУЧАЙ (ЕСЛИ START НЕ СРАБОТАЛ)
            if (gameManager == null)
            {
                gameManager = FindFirstObjectByType<GameManager>();  // ИЗМЕНИЛ ЗДЕСЬ
                Debug.Log("Ищу GameManager для хорошего гриба: найден - " + (gameManager != null));  // ДОБАВИЛ ОТЛАДКУ
            }
            
            // Даём очки через GameManager
            if (gameManager != null)
            {
                gameManager.AddScore(points);
                Debug.Log("AddScore вызван для хорошего гриба");  // ДОБАВИЛ ОТЛАДКУ
            }
            else
            {
                Debug.LogWarning("GameManager не найден!");
            }
            
            // Уничтожаем гриб
            Destroy(gameObject);
        }
    }
}