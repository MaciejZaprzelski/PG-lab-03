using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CubeSquareMover : MonoBehaviour
{
    public float speed = 2f;          
    private Vector3 startPos;         
    private int currentEdge = 0;      
    private Vector3 targetPos;        

    void Start()
    {
        startPos = transform.position;
        // Pierwszy cel: 10 jednostek w prawo od pozycji startowej
        targetPos = startPos + Vector3.right * 10f;
    }

    void Update()
    {
        // Ruch do targetPos
        transform.position = Vector3.MoveTowards(transform.position, targetPos, speed * Time.deltaTime);

        // Cel
        if (Vector3.Distance(transform.position, targetPos) < 0.01f)
        {
            // Obrot o 90 stopni na osi Y
            transform.Rotate(0f, 90f, 0f);

            
            currentEdge = (currentEdge + 1) % 4;

            // Wyznaczenie nowego celu
            switch (currentEdge)
            {
                case 0: 
                    targetPos = startPos + Vector3.right * 10f;
                    break;
                case 1: 
                    targetPos = startPos + Vector3.right * 10f + Vector3.forward * 10f;
                    break;
                case 2: 
                    targetPos = startPos + Vector3.forward * 10f;
                    break;
                case 3: 
                    targetPos = startPos;
                    break;
            }
        }
    }
}
