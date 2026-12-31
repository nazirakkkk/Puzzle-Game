using UnityEngine;

public class DragObject : MonoBehaviour
{
    private Vector3 startPosition;
    private Vector3 offset;
    private bool dragging;

    void Start()
    {
        startPosition = transform.position;
    }

    void Update()
    {
        // 🖱 МЫШЬ (для Unity Editor / ПК)
        if (Input.GetMouseButtonDown(0))
        {
            Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            if (GetComponent<Collider2D>() == Physics2D.OverlapPoint(mousePos))
            {
                offset = transform.position - (Vector3)mousePos;
                dragging = true;
            }
        }

        if (Input.GetMouseButton(0) && dragging)
        {
            Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            transform.position = mousePos + (Vector2)offset;
        }

        if (Input.GetMouseButtonUp(0))
        {
            dragging = false;
        }

        // 📱 ТАЧ (для Android)
        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);
            Vector2 touchPos = Camera.main.ScreenToWorldPoint(touch.position);

            switch (touch.phase)
            {
                case TouchPhase.Began:
                    if (GetComponent<Collider2D>() == Physics2D.OverlapPoint(touchPos))
                    {
                        offset = transform.position - (Vector3)touchPos;
                        dragging = true;
                    }
                    break;

                case TouchPhase.Moved:
                    if (dragging)
                        transform.position = touchPos + (Vector2)offset;
                    break;

                case TouchPhase.Ended:
                    dragging = false;
                    break;
            }
        }
    }
}

