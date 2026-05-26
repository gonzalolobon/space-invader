using System.Collections;
using UnityEngine;

public class crearenemigos : MonoBehaviour
{
    [SerializeField] GameObject enemigo1;
    [SerializeField] GameObject enemigo2;
    [SerializeField] Camera camara;
    [SerializeField] Vector2 posicionMinima;
    [SerializeField] Vector2 posicionMaxima;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        camara = Camera.main;
        posicionMaxima = camara.ViewportToWorldPoint(Vector2.zero);
        posicionMaxima = camara.ViewportToWorldPoint(Vector2.one);
        StartCoroutine(crearenemigo1());

        StartCoroutine(crearenemigo2());
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    IEnumerator crearenemigo1()
    {
        while (true)

        {
            yield return new WaitForSeconds(3);
            GameObject enemigonuevo = Instantiate(enemigo1);
            enemigonuevo.transform.position = calcularposicionAleatoria();
            
        }
    }

    IEnumerator crearenemigo2()
    {
        while (true)

        {
            yield return new WaitForSeconds(3);
            GameObject enemigonuevo = Instantiate(enemigo2);
            enemigonuevo.transform.position = calcularposicionAleatoria();

        }
    }
    Vector2 calcularposicionAleatoria()
    {
        Vector2 posicion = new Vector2();
        posicion.y = posicionMaxima.y;
        float ancho = posicionMaxima.x - posicionMinima.x;
       
        posicion.x = posicionMinima.x + ancho *Random.Range(0f, 1f);
        return posicion;
    }
}
