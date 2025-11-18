using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class LerpFollow : MonoBehaviour
{
    public Transform target;       // obiekt sledzony
    public float speed = 5f;       

    void Update()
    {
        if (target == null) return;

        // Lerp interpolacja liniowa miedzy pozycjami
        transform.position = Vector3.Lerp(
            transform.position,
            target.position,
            speed * Time.deltaTime
        );
    }
}
