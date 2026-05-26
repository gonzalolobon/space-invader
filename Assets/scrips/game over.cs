using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class gameover : MonoBehaviour
{
    [SerializeField] personajecontrol personajeconrtolador;
    [SerializeField] GameObject imagenperder;
    [SerializeField] gamemanager gamemanager;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(personajeconrtolador.vida <=0)
        {
            imagenperder.SetActive(true);
            StartCoroutine(CargarCreditos());
        }
    }
    IEnumerator CargarCreditos()
    {
        yield return new WaitForSeconds(2);
        SceneManager.LoadScene("creditos");

    }
}
