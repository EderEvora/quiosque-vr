using UnityEngine;

// Animação simples: rodar e/ou flutuar (ventoinha, letreiro, etc.)
public class Animar : MonoBehaviour
{
    public Vector3 rotacaoPorSegundo = new Vector3(0, 45, 0);
    public float altura = 0f;       // metros
    public float frequencia = 1f;

    Vector3 inicio;

    void Start() { inicio = transform.localPosition; }

    void Update()
    {
        transform.Rotate(rotacaoPorSegundo * Time.deltaTime);
        transform.localPosition = inicio + Vector3.up * Mathf.Sin(Time.time * frequencia) * altura;
    }
}
