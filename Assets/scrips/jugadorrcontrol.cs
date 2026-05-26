using UnityEngine;
using UnityEngine.InputSystem;

public class jugadorrcontrol : MonoBehaviour
{
    [SerializeField] float velocidad;
    [SerializeField] Vector2 direccion;
    [SerializeField] Rigidbody2D rb;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        rb.linearVelocity = Vector2.zero;
        transform.Translate(Vector2.up * velocidad * Time.deltaTime * direccion.y);
    }




    public void Movimiento(InputAction.CallbackContext value)

    {
        direccion = value.ReadValue<Vector2>();

    }
}
