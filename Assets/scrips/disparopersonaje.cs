using UnityEngine;

public class disparopersonaje : MonoBehaviour
{
    [SerializeField] float velocidad;
    [SerializeField] Vector2 posicionmaxima;
    [SerializeField] Camera camara;

    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        Camera camara = Camera.main;
        posicionmaxima = camara.ViewportToScreenPoint(Vector2.one);




    }


    // Update is called once per frame
    void Update()
    {
       
        transform.Translate(Vector2.right * velocidad * Time.deltaTime);

        if (transform.position.y > posicionmaxima.y +1)
        {
            Destroy(gameObject, 0.5f);
        }

    }


   

}
