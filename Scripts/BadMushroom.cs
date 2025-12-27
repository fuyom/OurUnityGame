using UnityEngine;

public class BadMushroom : MonoBehaviour
{
    public int damage = 1; // Минус 1 очко
    public GameManager gameManager;
    
    void Start()
    {
        if (gameManager == null)
        {
            gameManager = FindFirstObjectByType<GameManager>();  // ИЗМЕНИЛ ЗДЕСЬ
        }
    }
    
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Собран плохой гриб! -" + damage);
            
            // ДОБАВИЛ ПОИСК НА ВСЯКИЙ СЛУЧАЙ (ЕСЛИ START НЕ СРАБОТАЛ)
            if (gameManager == null)
            {
                gameManager = FindFirstObjectByType<GameManager>();  // ИЗМЕНИЛ ЗДЕСЬ
                Debug.Log("Ищу GameManager для плохого гриба: найден - " + (gameManager != null));  // ДОБАВИЛ ОТЛАДКУ
            }
            
            if (gameManager != null)
            {
                gameManager.RemoveScore(damage);
                Debug.Log("RemoveScore вызван для плохого гриба");  // ДОБАВИЛ ОТЛАДКУ
            }
            else
            {
                Debug.LogWarning("GameManager не найден! Плохой гриб не отнял очки.");
            }
            
            Destroy(gameObject);
        }
    }
}