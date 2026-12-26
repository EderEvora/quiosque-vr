using UnityEngine;

// Colocar no objeto que tem o Rigidbody
[RequireComponent(typeof(AudioSource))]
public class SomColisao : MonoBehaviour
{
    public float velocidadeMinima = 0.5f;

    void OnCollisionEnter(Collision c)
    {
        if (Time.timeSinceLevelLoad < 1f) return; // ignora o "assentar" inicial
        if (c.relativeVelocity.magnitude >= velocidadeMinima)
        {
            AudioSource a = GetComponent<AudioSource>();
            a.PlayOneShot(a.clip);
        }
    }
}
