using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class rotation : MonoBehaviour
{
    public float speed = 100f;
   
    private void FixedUpdate()
    {
       transform.Rotate(0f, 0f, speed * Time.deltaTime);
    }

}
