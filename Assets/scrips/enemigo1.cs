using System.Collections;
using UnityEngine;

public class enemigo1 : MonoBehaviour
{
    [SerializeField] float velocidad;
    [SerializeField] Camera camara;
    [SerializeField] Vector2 posiciionMinima;
    [SerializeField] int vida;
    [SerializeField] GameObject disparo;
    [SerializeField] Transform posicionDisparoEnemigo;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
     camara = Camera.main;
        posiciionMinima = camara.ViewportToWorldPoint(Vector2.zero);

        StartCoroutine(Disparar());

    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(Vector2.down * velocidad * Time.deltaTime);
        if(transform.position.y < posiciionMinima.y)
        {
            Destroy(gameObject, 0.5f);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.transform.tag == "disparopersonaje")
        {
            vida = vida - 20;
            if (vida <= 0)
            {
                Destroy(gameObject);
            }
            Destroy(collision.gameObject);
        }
    }
    IEnumerator Disparar()
    {
        while (true)
        {
            yield return new WaitForSeconds(1);
            Instantiate(disparo, posicionDisparoEnemigo.position, posicionDisparoEnemigo.rotation);
        }
    }
}
