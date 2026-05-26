using UnityEngine;

public class enemigovida : MonoBehaviour
{
    [SerializeField] float velocidad;
    [SerializeField] Camera camara;
    [SerializeField] Vector2 posicionmininima;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        camara = Camera.main;
        posicionmininima =camara.ViewportToWorldPoint(Vector2.zero);


    }

    // Update is called once per frame
    void Update()
    {
      transform.Translate(Vector2.left *  velocidad * Time.deltaTime);  
if (transform.position . x < posicionmininima.x)
        {
            Destroy(gameObject, 0.5f);



        }

    }
}
