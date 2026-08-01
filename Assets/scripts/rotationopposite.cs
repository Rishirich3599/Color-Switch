using UnityEngine;

public class rotationopposite : MonoBehaviour
{
    public float speed = 100f;

    private void FixedUpdate()
    {
        transform.Rotate(0f, 0f, -speed * Time.deltaTime);
    }
}
