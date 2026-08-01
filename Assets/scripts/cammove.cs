using UnityEngine;

public class cammove : MonoBehaviour
{
    public Transform ball;
    private void Update()
    {
        if (ball.position.y >= transform.position.y)
        {
            transform.position = new Vector3(transform.position.x, ball.position.y, transform.position.z);
        }
    }
}
