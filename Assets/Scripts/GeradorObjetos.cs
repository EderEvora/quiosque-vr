using System.Collections.Generic;
using UnityEngine;

// Colocar num objeto com um Collider marcado "Is Trigger" (ex.: botão da máquina)
public class GeradorObjetos : MonoBehaviour
{
    public GameObject prefab;      // objeto a criar
    public Transform saida;        // onde aparece
    public AudioSource som;        // opcional
    public float espera = 1.5f;    // evita criar vários num só toque
    public int maximo = 10;        // protege o frame rate

    float proximo;
    readonly Queue<GameObject> criados = new Queue<GameObject>();

    void OnTriggerEnter(Collider outro)
    {
        if (Time.time < proximo || !Toque.EMao(outro)) return;
        proximo = Time.time + espera;

        criados.Enqueue(Instantiate(prefab, saida.position, saida.rotation));
        if (criados.Count > maximo) Destroy(criados.Dequeue());
        if (som) som.Play();
    }
}
