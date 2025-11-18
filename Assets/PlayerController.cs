using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float speed = 5f; 
    private float limit = 100f; 

    void Update()
    {
        // Pobieranie z klawiatury (WASD / strzalki)
        float moveX = Input.GetAxis("Horizontal");
        float moveZ = Input.GetAxis("Vertical");

        // Wektor ruchu
        Vector3 movement = new Vector3(moveX, 0f, moveZ);

        // Przemieszczanie obiektu
        transform.Translate(movement * speed * Time.deltaTime, Space.World);

        // Ograniczenie
        float clampedX = Mathf.Clamp(transform.position.x, -limit, limit);
        float clampedZ = Mathf.Clamp(transform.position.z, -limit, limit);

        transform.position = new Vector3(clampedX, transform.position.y, clampedZ);
    }
}
