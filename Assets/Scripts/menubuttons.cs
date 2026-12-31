using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    // Метод для кнопки "Уровень 1"
    public void LoadLevel1()
    {
        // Попробуйте разные варианты названий:
        TryLoadScene("MainScene");
        // TryLoadScene("GameScene");
        // TryLoadScene("Level1");
    }

    // Метод для кнопки "Уровень 2"
    public void LoadLevel2()
    {
        TryLoadScene("SecondScene");
        // TryLoadScene("Level2");
        // TryLoadScene("Puzzle17");
    }

    private void TryLoadScene(string sceneName)
    {
        Debug.Log($"Пытаюсь загрузить сцену: {sceneName}");

        // Вариант 1: Прямая загрузка
        try
        {
            SceneManager.LoadScene(sceneName);
            Debug.Log($"Сцена {sceneName} загружается...");
        }
        catch
        {
            Debug.LogError($"Не могу загрузить сцену {sceneName}");

            // Вариант 2: Поиск по всем сценам
            for (int i = 0; i < SceneManager.sceneCountInBuildSettings; i++)
            {
                string path = SceneUtility.GetScenePathByBuildIndex(i);
                string name = System.IO.Path.GetFileNameWithoutExtension(path);

                Debug.Log($"Доступная сцена #{i}: {name}");

                if (name == sceneName)
                {
                    SceneManager.LoadScene(i);
                    return;
                }
            }

            // Вариант 3: Загружаем первую доступную игровую сцену
            Debug.Log("Загружаю сцену #1 как запасной вариант");
            if (SceneManager.sceneCountInBuildSettings > 1)
            {
                SceneManager.LoadScene(1);
            }
        }
    }

    public void ExitGame()
    {
        Application.Quit();
    }
}