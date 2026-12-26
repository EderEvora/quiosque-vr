using UnityEngine;

// Para o trabalhador (fala ao ser tocado) e outros objetos. Requer Collider "Is Trigger".
[RequireComponent(typeof(AudioSource))]
public class TocarSom : MonoBehaviour
{
    void OnTriggerEnter(Collider outro)
    {
        AudioSource a = GetComponent<AudioSource>();
        if (Toque.EMao(outro) && !a.isPlaying) a.Play();
    }
}
