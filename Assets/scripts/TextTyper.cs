using System.Collections;
using UnityEngine.UI;
using UnityEngine;

public class TextTyper : MonoBehaviour
{
    [Header("Texto")]
    public Text textUI;
    public float typingSpeed = 0.05f;
    public bool isDone = false;

    [Header("Cambio de fondo")]
    public Image fondoUI;
    public Image overlayNegro;
    public Sprite[] fondos;
    public int dialogosPorFondo = 3;
    public float tiempoFade = 0.8f;

    private int indiceFondo = 0;

    void Start()
    {
        if (fondos.Length > 0)
        {
            fondoUI.sprite = fondos[0];
            fondoUI.color = Color.white;
        }

        overlayNegro.color = new Color(0, 0, 0, 0);
    }

    public IEnumerator TypeText(string message)
    {
        isDone = false;
        textUI.text = "";

        foreach (char letter in message)
        {
            textUI.text += letter;
            yield return new WaitForSeconds(typingSpeed);
        }

        isDone = true;
    }

    public void VerificarCambioFondo(int contadorLineas)
    {
        if (contadorLineas % dialogosPorFondo == 0)
        {
            indiceFondo++;
            if (indiceFondo < fondos.Length)
            {
                StartCoroutine(CambiarFondo(fondos[indiceFondo]));
            }
        }
    }

    IEnumerator CambiarFondo(Sprite nuevoFondo)
    {
        yield return StartCoroutine(FadeOverlay(1f));
        fondoUI.sprite = nuevoFondo;
        yield return StartCoroutine(FadeOverlay(0f));
    }

    IEnumerator FadeOverlay(float targetAlpha)
    {
        float startAlpha = overlayNegro.color.a;
        float tiempo = 0f;

        while (tiempo < tiempoFade)
        {
            tiempo += Time.deltaTime;
            float alpha = Mathf.Lerp(startAlpha, targetAlpha, tiempo / tiempoFade);
            overlayNegro.color = new Color(0, 0, 0, alpha);
            yield return null;
        }

        overlayNegro.color = new Color(0, 0, 0, targetAlpha);
    }
}