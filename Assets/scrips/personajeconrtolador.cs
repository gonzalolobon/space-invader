using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class personajeconrtolador : MonoBehaviour
{
    [SerializeField] public int vida = 20; 
    [SerializeField] float velocidad;
    [SerializeField] Vector2 direccion;
    [SerializeField] Image barravida;
    [SerializeField] AudioSource AudioSource;
    [SerializeField] AudioClip[] sonidos;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

        //si el personaje tiene vida nos movemos 
        if (vida > 0)
        {
        }
        transform.Translate(direccion * velocidad * Time.deltaTime);
    }
    public void Movimiento(InputAction.CallbackContext value)
    {
        direccion = value.ReadValue<Vector2>();
    }
    // gestionamos la colision  en en el frame en el que empiezan a chocar los dos objetos 
    // colision  objeto con el que he chocado 
    private void OnCollisionEnter2D(Collision2D collision)
    {
        // si el objeto con el que he chocado tiene el tag enemigo

        if (collision.transform.tag == "enemigo")

        {
            AudioSource.clip = sonidos[0];
            AudioSource.Play();

            //restamos 5 puntos de vida 
            vida = vida - 5;
            //si el jugador se queda sin vida 
            if (vida <= 0)
            {
                //destruimos el personaje 
                Destroy(gameObject);
            }
            //destruimos el objeto con el que se achocado
            Destroy(collision.gameObject);
        }
        else if (collision.transform.tag == "corazon")
        {
            AudioSource.clip = sonidos[1];
            AudioSource.Play();
            vida = vida + 3;
            Destroy(collision.gameObject);
            //limite al valor de la vida  a 20
            if (vida >= 20)

            {
                vida = 20;
            }
        }
        else
        {
            AudioSource.clip = sonidos[2];
            AudioSource.Play();
        }
            barravida.rectTransform.sizeDelta = new Vector2(vida * 5, 100);
    }
}
