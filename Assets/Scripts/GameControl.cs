using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameControl : MonoBehaviour
{
    [Header("Объекты животных")]
    public Transform bear;
    public Transform bearPlace;

    public Transform koala;
    public Transform koalaPlace;

    public Transform hare;
    public Transform harePlace;

    [Header("UI элементы")]
    public GameObject winText;
    public GameObject restartButton;
    public GameObject confettiEffect; // Эффект конфетти/праздника
    public Image winBackground; // Фон победы (опционально)

    [Header("Настройки магнита")]
    public float magnetStrength = 5f;
    public float snapDistance = 0.5f;
    public float snapSpeed = 10f;

    [Header("Настройки анимации")]
    public float winAnimationDuration = 2f;
    public float winTextScaleAmount = 1.2f;
    public Color winBackgroundColor = new Color(0, 1, 0, 0.3f);

    private bool gameWon = false;
    private float winTimer = 0f;
    private Vector3 winTextOriginalScale;

    void Start()
    {
        // Инициализация UI
        winText.SetActive(false);

        if (restartButton != null)
        {
            restartButton.SetActive(false);
            restartButton.GetComponent<Button>().onClick.AddListener(RestartGame);
        }

        if (confettiEffect != null)
            confettiEffect.SetActive(false);

        if (winBackground != null)
        {
            winBackground.gameObject.SetActive(false);
            winBackground.color = Color.clear;
        }

        // Сохраняем оригинальный размер текста для анимации
        if (winText != null)
            winTextOriginalScale = winText.transform.localScale;
    }

    void Update()
    {
        if (!gameWon)
        {
            // Проверяем и притягиваем каждое животное
            bool bearSnapped = CheckAndSnap(bear, bearPlace);
            bool koalaSnapped = CheckAndSnap(koala, koalaPlace);
            bool hareSnapped = CheckAndSnap(hare, harePlace);

            // Проверяем условие победы
            if (bearSnapped && koalaSnapped && hareSnapped)
            {
                StartWinAnimation();
            }
        }
        else
        {
            // Анимация победы
            UpdateWinAnimation();
        }
    }

    bool CheckAndSnap(Transform obj, Transform targetPlace)
    {
        if (obj == null || targetPlace == null) return false;

        float distance = Vector2.Distance(obj.position, targetPlace.position);

        if (distance < snapDistance)
        {
            obj.position = Vector2.Lerp(obj.position, targetPlace.position, snapSpeed * Time.deltaTime);

            if (distance < 0.05f)
            {
                obj.position = targetPlace.position;
                return true;
            }
        }

        return distance < 0.05f;
    }

    void StartWinAnimation()
    {
        gameWon = true;
        winTimer = 0f;

        // Фиксируем животных на местах
        LockAnimalsInPlace();

        // Включаем UI элементы
        winText.SetActive(true);

        if (restartButton != null)
            restartButton.SetActive(true);

        // Включаем эффекты
        if (confettiEffect != null)
            confettiEffect.SetActive(true);

        if (winBackground != null)
        {
            winBackground.gameObject.SetActive(true);
        }

        // Звук победы (если есть)
        AudioSource audio = GetComponent<AudioSource>();
        if (audio != null)
            audio.Play();

        Debug.Log("Ура! Все пазлы собраны!");
    }

    void UpdateWinAnimation()
    {
        winTimer += Time.deltaTime;

        if (winTimer <= winAnimationDuration)
        {
            float progress = winTimer / winAnimationDuration;

            // Анимация текста - пульсация
            if (winText != null)
            {
                float scale = 1f + Mathf.Sin(progress * Mathf.PI * 4) * 0.1f * winTextScaleAmount;
                winText.transform.localScale = winTextOriginalScale * scale;
            }

            // Анимация фона
            if (winBackground != null)
            {
                float alpha = Mathf.Lerp(0f, winBackgroundColor.a, progress);
                Color color = winBackgroundColor;
                color.a = alpha;
                winBackground.color = color;
            }
        }
        else
        {
            // Завершаем анимацию
            if (winText != null)
                winText.transform.localScale = winTextOriginalScale;
        }
    }

    void LockAnimalsInPlace()
    {
        DisableDragging(bear);
        DisableDragging(koala);
        DisableDragging(hare);
    }

    void DisableDragging(Transform obj)
    {
        if (obj != null)
        {
            Collider2D col = obj.GetComponent<Collider2D>();
            if (col != null) col.enabled = false;

            MonoBehaviour dragScript = obj.GetComponent<MonoBehaviour>();
            if (dragScript != null && dragScript.GetType().Name.Contains("Drag"))
                dragScript.enabled = false;
        }
    }

    public void RestartGame()
    {
        // Перезагружаем текущую сцену
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    // Кнопка меню (если нужно)
    public void GoToMenu()
    {
        SceneManager.LoadScene("MainMenu"); // Укажи название сцены меню
    }
}