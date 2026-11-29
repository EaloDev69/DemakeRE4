using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public int cantMonedas = 0;
    
    public Text coinTxt;
    public int vidas = 3;
    public GameObject[] corazones;
    private void Awake()
    {
        if (Instance !=null&& Instance != this)
        {
            Destroy(this);
        }
        else
        {
            Instance = this;
        }
    }
    
    public void SetMonedas()
    {
        cantMonedas++;
        Debug.Log("has recogido: "+cantMonedas+" monedas");

        coinTxt.text = cantMonedas.ToString();
    }  
    
    public void SetVidas()
    {
        vidas --;
        switch (vidas)
        {
            case 3:
                corazones[0].SetActive(true);
                corazones[1].SetActive(true);
                corazones[2].SetActive(true);
                break;
            case 2: 
                corazones[0].SetActive(true);
                corazones[1].SetActive(true);
                corazones[2].SetActive(false);
                break;
            case 1:
                corazones[0].SetActive(true);
                corazones[1].SetActive(false);
                corazones[2].SetActive(false);
                break;
            
            case 0: 
                corazones[0].SetActive(false);
                corazones[1].SetActive(false);
                corazones[2].SetActive(false);
                break;
        }

        if (vidas < 0)
        {
            //Escena Game Over
        }
    }
   

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }


}
