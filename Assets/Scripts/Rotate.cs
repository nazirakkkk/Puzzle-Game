using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement; // Добавляем эту строку!

public class Rotate : MonoBehaviour
{
    [Header("Части пазла")]
    public Transform[] pictures = new Transform[17];

    [Header("Текст победы")]
    public GameObject winText;

    [Header("Настройки")]
    public float returnToMenuDelay = 2f; // Через сколько секунд вернуться в меню

    public static bool youWin;
    private bool alreadyWon = false; // Чтобы не вызывать победу несколько раз

    void Start()
    {
        youWin = false;
        alreadyWon = false;

        if (winText != null)
        {
            winText.SetActive(false);
        }
    }

    void Update()
    {
        if (!youWin && !alreadyWon)
        {
            CheckWin();
        }
    }

    void CheckWin()
    {
        // Проверяем все 17 пазлов
        for (int i = 0; i < 17; i++)
        {
            if (pictures[i] == null)
            {
                Debug.LogError($"Пазл {i} не назначен!");
                return;
            }

            float angle = pictures[i].eulerAngles.z;
            angle = angle % 360;
            if (angle < 0) angle += 360;

            if (angle > 5f && angle < 355f)
            {
                return; // Есть неправильный пазл
            }
        }

        // Все пазлы правильно повернуты!
        WinGame();
    }

    void WinGame()
    {
        youWin = true;
        alreadyWon = true;

        // Показываем текст победы
        if (winText != null)
        {
            winText.SetActive(true);
        }

        Debug.Log("Уровень пройден! Возвращаемся в меню...");

        // Запускаем таймер для возврата в меню
        Invoke("ReturnToMainMenu", returnToMenuDelay);
    }

    void ReturnToMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
}