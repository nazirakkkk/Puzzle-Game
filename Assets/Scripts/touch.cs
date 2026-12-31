using UnityEngine;

public class touch : MonoBehaviour
{
    void Start()
    {
        // Пустой Start для инициализации
    }

    void Update()
    {
        // Обычно Update не нужен для такого простого скрипта
        // Но оставим для демонстрации
    }

    void OnMouseDown()
    {
        Debug.Log("Объект нажат!");
        transform.Rotate(0f, 0f, 90f);
    }
}
