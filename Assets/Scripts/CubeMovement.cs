using UnityEngine;

public class CubeMovement : MonoBehaviour
{
    float t;

    private void Update()
    {
        Vector3 vector3 = Vector3.Lerp(transform.position.y + 1f,transform.position.y - 1f, t);
    }
}
