using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
public class Escenario : MonoBehaviour
{
    public void Intro()
    {
        SceneManager.LoadScene("Bosque" , LoadSceneMode.Single);
    }
    public void Pueblo()
    {
        SceneManager.LoadScene("Pueblo" , LoadSceneMode.Single);
    }
    
}

