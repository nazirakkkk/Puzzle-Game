using UnityEngine;
using UnityEngine.UI;

public class rotategame : MonoBehaviour
{
    [Header("Части пазла")]
    public Transform[] pictures = new Transform[17];

    [Header("Текст победы")]
    public GameObject winText;

    public static bool youWin;

    void Start()
    {
        youWin = false;

        // Скрываем текст при старте
        if (winText != null)
        {
            winText.SetActive(false);
        }
    }

    void Update()
    {
        // Если игра не выиграна, проверяем
        if (!youWin)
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

            // Получаем угол Z
            float angle = pictures[i].eulerAngles.z;

            // Нормализуем угол от 0 до 360
            angle = angle % 360;
            if (angle < 0) angle += 360;

            // Если угол не 0 и не 360 (с небольшой погрешностью)
            if (angle > 5f && angle < 355f)
            {
                return; // Есть неправильный пазл - выходим
            }
        }

        // Все пазлы правильно повернуты - победа!
        youWin = true;

        // Показываем текст победы
        if (winText != null)
        {
            winText.SetActive(true);
        }

        Debug.Log("Пазл собран!");
    }
}