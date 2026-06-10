using UnityEngine;

public class Moeda : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D outro)
    {
        if (!outro.CompareTag("Player"))
            return;

        GerenciadorJogo.Instancia?.SomarMoeda();
        Destroy(gameObject);
    }
}
