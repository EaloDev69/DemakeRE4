using System.Collections;
using UnityEngine;
public class SequencerPueblo : MonoBehaviour
{
    
    public TextTyper typer;
    public TextAsset introText;
    private string[] lines;
    public Escenario ec;

    private bool skip = false;

    void Start()
    {
        lines = introText.text.Split('\n');
        StartCoroutine(PlaySequence());
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E) || Input.GetKeyDown(KeyCode.Return))
            skip = true;
    }

    IEnumerator PlaySequence()
    {
        int contadorLineas = 0;

        foreach (string line in lines)
        {
            skip = false;
            contadorLineas++;

            Coroutine typing = StartCoroutine(typer.TypeText(line));

            yield return new WaitUntil(() => typer.isDone || skip);

            if (skip)
            {
                StopCoroutine(typing);
                typer.textUI.text = line;
                typer.isDone = true;
            }

            typer.VerificarCambioFondo(contadorLineas);

            skip = false;
            yield return new WaitUntil(() => skip);

            yield return new WaitForSeconds(0.3f);
        }

        ec.Pueblo();
    }
}
