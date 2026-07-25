using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerControlsTrue : MonoBehaviour
{

    [Header("Stats")]
    [SerializeField, Range(1, 24)] float playerSpeed;
    [SerializeField, Range(1, 24)] float jumpForce;
    [Header("Input")]
    [SerializeField] InputActionReference movement;
    [SerializeField] InputActionReference jump, grab, dash;


    Rigidbody2D rb;

    #region getters + movement
    //el movimiento en si
    private void Update()
    {
        transform.position += Input_AD * Time.deltaTime;
        Debug.DrawRay(transform.position, Vector2.down * 1.2f, Color.white);
    }
    /* Movimiento */
    Vector3 MovementVelocity
    {
        get
        {
            return movement.action.ReadValue<Vector2>() * playerSpeed;
        }
    }
    // que solo se mueva en el eje X, no en el Y
    Vector3 Input_AD
    {
        get
        {
            return new(MovementVelocity.x, 0f, 0f);
        }
    }
    #endregion

    #region Listeners
    // saltar

    void addJumpListener() { jump.action.started += OnJumpInput; }
    void removeJumpListener() { jump.action.started -= OnJumpInput; } //importante quitar el listener

    void OnJumpInput(InputAction.CallbackContext obj) //lo que se ejecuta gracias al addJumpListener
    {
        if (Physics2D.Raycast(transform.position,Vector2.down,1.2f))
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode2D.Impulse);
        }
        
    }

    #endregion

    private void OnEnable()
    {
        rb = GetComponent<Rigidbody2D>();
        addJumpListener();
    }
    private void OnDisable()
    {
        removeJumpListener();
    }
}
