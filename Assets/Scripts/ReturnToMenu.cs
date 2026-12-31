using UnityEngine;
using UnityEngine.SceneManagement;

public class ReturnToMenu : MonoBehaviour
{
    [Header("Объекты для проверки")]
    public Transform[] animals; // Медведь, коала, заяц
    public Transform[] animalPlaces; // Места для животных

    [Header("Настройки")]
    public float checkInterval = 0.5f; // Как часто проверять победу
    public float returnDelay = 2f; // Задержка перед возвратом

    private bool levelCompleted = false;

    void Start()
    {
        // Начинаем проверять победу каждые checkInterval секунд
        InvokeRepeating("CheckWinCondition", 0f, checkInterval);
    }

    void CheckWinCondition()
    {
        if (levelCompleted) return;

        bool allInPlace = true;

        // Проверяем каждое животное
        for (int i = 0; i < animals.Length; i++)
        {
            if (animals[i] == null || animalPlaces[i] == null)
            {
                Debug.LogError("Не все объекты назначены в ReturnToMenu скрипте!");
                return;
            }

            // Если животное далеко от своего места
            float distance = Vector2.Distance(animals[i].position, animalPlaces[i].position);
            if (distance > 0.1f)
            {
                allInPlace = false;
                break;
            }
        }

        if (allInPlace)
        {
            levelCompleted = true;
            Debug.Log("Уровень пройден! Возвращаемся в меню...");

            // Ждем returnDelay секунд и возвращаемся в меню
            Invoke("GoToMainMenu", returnDelay);
        }
    }

    void GoToMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
}