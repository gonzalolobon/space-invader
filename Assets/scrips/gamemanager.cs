using TMPro;
using UnityEngine;

public class gamemanager : MonoBehaviour

{
    [SerializeField] float tiempo;
    [SerializeField] int minutos;
    [SerializeField] int segundos;
    [SerializeField] TMP_Text textotime;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        tiempo = tiempo - Time.deltaTime;
        minutos =  (int) tiempo / 60;
        segundos = (int) tiempo % 60;
        textotime.text = minutos + ":" + segundos. ToString("02");

    }
}
