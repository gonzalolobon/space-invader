using UnityEngine;

public class bordes : MonoBehaviour
{
    [SerializeField] Vector2 posicionBorde;
    [SerializeField] GameObject bordearriba, bordeabajo, bordederecha, bordeizquierda;
    [SerializeField] Vector2 posicionMaxima, posicionMinima;
    [SerializeField] Camera camara;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        camara = Camera.main;
        posicionMaxima = camara.ViewportToWorldPoint(Vector2.zero);
        posicionMaxima = camara.ViewportToWorldPoint(Vector2.one);
        posicionBorde = new Vector2();
        posicionBorde.x = 0;
        posicionBorde.y = posicionMaxima.y;
        bordearriba .transform.position = posicionBorde;

        posicionBorde.x = 0;
        posicionBorde.y = posicionMinima.y;
        bordeabajo.transform.position = posicionBorde;

        posicionBorde.x = posicionMinima.x;
        posicionBorde.y = 0;
        bordeizquierda.transform.position = posicionBorde;



        posicionBorde.x = posicionMaxima.x;
        posicionBorde.x = 0;
        bordederecha.transform.position = posicionBorde;


    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
