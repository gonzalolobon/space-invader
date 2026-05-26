using UnityEngine;
using UnityEngine.InputSystem;

public class personajecontrol : MonoBehaviour
{
    [SerializeField] public int vida = 100;
    [SerializeField] float velocidad;
    [SerializeField] Vector2 direccion;
    [SerializeField] GameObject disparo;
    [SerializeField] Transform posicionDisparo;
    [SerializeField] GameObject explosion;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {


        transform.Translate(Vector2.right * direccion.x * velocidad * Time.deltaTime);









    }
    public void movimento(InputAction.CallbackContext value)
    {

        direccion = value.ReadValue<Vector2>();


    }
    public void disparar(InputAction.CallbackContext value)
    {
        if (value.started)
        {
            Instantiate(disparo, posicionDisparo.position, posicionDisparo.rotation);
        }


    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.transform.tag == "enemigo")
        {
            vida = vida - 10;
            if (vida <= 0)
            {
                Destroy(gameObject);
                GameObject explosionnueva = Instantiate(explosion, transform.position, transform.rotation);
                Destroy(explosionnueva, 0.5f);
            }
            Destroy(collision.gameObject);
            GameObject explosionnueva2 = Instantiate(explosion, collision.transform.position,  collision.transform.rotation);
            Destroy(explosionnueva2, 0.5f);
        }

        else if (collision.transform.tag == "enemigo2")
        {
            vida = vida - 10;
            if (vida <= 0)
            {
                Destroy(gameObject);
            }
            Destroy(collision.gameObject);

        }
        else if (collision.transform.tag == "DisparoEnemigo")
        {
            vida = vida - 5;
            if (vida <= 0)
            {
                Destroy(gameObject);
            }
            Destroy(collision.gameObject);
        }
    }
    void CrearExplosion(Vector2 posicion)
    {
        if (explosion != null)
        {
            GameObject nuevaExplosion = Instantiate(explosion, posicion, Quaternion.identity);
            Destroy(nuevaExplosion, 0.5f);
        }
    }
}