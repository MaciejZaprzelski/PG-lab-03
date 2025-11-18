using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CubeMover : MonoBehaviour
{
    public float speed = 2f;
    private Vector3 startPos;
    private int direction = 1;

    void Start()
    {
        startPos = transform.position;
    }

    void Update()
    {
        // Przesuwamy Cube na osi X
        transform.Translate(Vector3.right * speed * direction * Time.deltaTime);

        // Sprawdzamy ruch od pozycji startowej
        float distance = transform.position.x - startPos.x;

        // zmiana kierunku
        if (Mathf.Abs(distance) >= 10f)
        {
            direction *= -1; // odwrocenie kierunku
        }
    }
}
