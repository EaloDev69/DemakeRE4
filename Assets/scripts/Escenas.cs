using UnityEngine;
using UnityEngine.SceneManagement;
public class Escenas : MonoBehaviour
{
   public void Menu()
   {
      SceneManager.LoadScene("Menu", LoadSceneMode.Single);
   }
   
   public void Juego()
   {
      SceneManager.LoadScene("Texto1", LoadSceneMode.Single);
   }
}
