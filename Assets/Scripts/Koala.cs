using System.Collections;
using UnityEngine;

public class Koala : MonoBehaviour
{
    [SerializeField] private Transform koalaPlace;

    private Vector2 startPos;
    private float deltaX, deltaY;
    public bool locked;

    void Start()
    {
        startPos = transform.position;
    }

    void Update()
    {
        if (Input.touchCount > 0 && !locked)
        {
            Touch touch = Input.GetTouch(0);
            Vector2 pos = Camera.main.ScreenToWorldPoint(touch.position);

            if (touch.phase == TouchPhase.Began)
            {
                if (GetComponent<Collider2D>() == Physics2D.OverlapPoint(pos))
                {
                    deltaX = pos.x - transform.position.x;
                    deltaY = pos.y - transform.position.y;
                }
            }

            if (touch.phase == TouchPhase.Moved)
            {
                if (GetComponent<Collider2D>() == Physics2D.OverlapPoint(pos))
                    transform.position = new Vector2(pos.x - deltaX, pos.y - deltaY);
            }

            if (touch.phase == TouchPhase.Ended)
            {
                if (Vector2.Distance(transform.position, koalaPlace.position) < 1.2f)
                {
                    locked = true;
                    StartCoroutine(MagnetToPlace(koalaPlace.position));
                }
                else
                {
                    transform.position = startPos;
                }
            }
        }
    }

    IEnumerator MagnetToPlace(Vector2 target)
    {
        while (Vector2.Distance(transform.position, target) > 0.01f)
        {
            transform.position = Vector2.Lerp(transform.position, target, 10f * Time.deltaTime);
            yield return null;
        }
        transform.position = target;
    }
}

