using TMPro;
using UnityEngine;

public class pelotacontrol : MonoBehaviour
{
    [SerializeField] float impulso;
    [SerializeField] Rigidbody2D rb;
    [SerializeField] int puntosJugador1, puntosJugador2;
    [SerializeField] TMP_Text textoj1, textoj2;
    [SerializeField] AudioSource audiosourse;
    [SerializeField] AudioClip[] sonido;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Lanzar();
        textoj1.text =puntosJugador1.ToString();
        textoj2.text =puntosJugador2.ToString();

    }

    // Update is called once per frame
    void Update()
    {
        
    }


    private void OnCollisionEnter2D(Collision2D collision)
    {
        audiosourse.clip = sonido[0];
        audiosourse.Play ();
        if(collision.transform.tag == "Borde_dercha")
        {
            puntosJugador1++;
            textoj1.text = puntosJugador1.ToString();
            Lanzar();
        }
        else if (collision.transform.tag == "Borde_izqierda")
            {
            puntosJugador2++;
            textoj2.text = puntosJugador2.ToString();
            Lanzar();
        }
    }
    void Lanzar()
    {
        transform.position = Vector2.zero;
        rb.linearVelocity = Vector2.zero;
        Vector2 direccionLanzamiento = new Vector2();
        int x = Random.Range(0, 2);
        if (x == 0)
        {
            direccionLanzamiento.x = 1;

        }
        else
        {
            direccionLanzamiento.x = -1;
        }
        int y = Random.Range(0, 2);
        if (y == 0)
        {
            direccionLanzamiento.y = 1;

        }
        else
        {
            direccionLanzamiento.y = -1;
        }
        rb.AddForce(direccionLanzamiento * impulso);
    }
}