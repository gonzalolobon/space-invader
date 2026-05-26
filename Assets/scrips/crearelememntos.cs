using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;

public class crearelememntos : MonoBehaviour
{
    [SerializeField] GameObject enemigo;
    [SerializeField] GameObject vida;
    [SerializeField] Camera camara;
    [SerializeField] Vector2 posicionMinima;
    [SerializeField] Vector2 posicionMaxima;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // cogemos la camara principal ( la que cogemos el tag main camera)
        camara = Camera.main;
        // calculamos las cordenadas x y de las esquinas de abajo a la izquierda
        // y de arriba  a la derecha 
        posicionMinima = camara.ViewportToWorldPoint(Vector2.zero);
        posicionMaxima = camara.ViewportToWorldPoint(Vector2.one);
        //empezamos corrutinas de crear enemigos  y vida
        StartCoroutine(crearenemigos());
        StartCoroutine(crearvida());
    }
    //definicion  de coruutina 
    IEnumerator crearenemigos()
    {
        //crea  una copia una vida
        //entre los parentesiis decimos que queremos crear
        while (true)
        {
            GameObject enemigonuevo = Instantiate(enemigo);
            //colocamos vida en posicion aleatoria 
            enemigonuevo.transform.position = CalcularPosicionAleatoria();
            // mpezamos  un tieempo aleoria entre 3 y8 
            // yield retur new WaitForSeconds(s) espera un tiempo fijo de 5 segundos
            yield return new WaitForSeconds(Random.Range(3, 8));
        }
    }
    
  IEnumerator crearvida()
    {

        while (true)
        {
            GameObject vidanuevo = Instantiate(vida);
            vidanuevo.transform.position = CalcularPosicionAleatoria();
            yield return new WaitForSeconds(Random.Range(3, 8));
        }
    }





    //definicion la funcion para calcular una posicion aleotoria 
    // vecto2 la funcion esta calculando una posicion (vector2)
    Vector2 CalcularPosicionAleatoria()
    {
        // crear una variable de tipo vector 2
        Vector2 posicion = new Vector2();
        //en el eje x define la posicion en el borde derecho de la pantalla 
        posicion.x = posicionMaxima.x;
        // calculamos la altura de la pantalla restamos al valor de y de 
        //la esquina de arriba menos el valor  de y de la esquina abajo
        float altura = posicionMaxima.y - posicionMinima.y;
        // y luego le sumo un valor aleatorio de la altura (listado para que el sprite que no se corte
        posicion.y = posicionMinima.y + altura * Random.Range(0f, 0.8f);
        //volver la posicion 
        return posicion;


    }
}
