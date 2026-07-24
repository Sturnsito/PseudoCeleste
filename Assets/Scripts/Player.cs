using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerControlsTrue : MonoBehaviour
{

    [Header("Stats")]
    [SerializeField, Range(1, 24)] float playerSpeed;
    [Header("Input")]
    [SerializeField] InputActionReference movement;
    [SerializeField] InputActionReference jump, grab, dash;



    private void Update()
    {
        transform.position += MovementV * Time.deltaTime;
    }
    Vector3 MovementV
    {
        get
        {
            return movement.action.ReadValue<Vector2>() * playerSpeed;
        }
    }
}
