using UnityEngine;

public class MovimentoNuvens : MonoBehaviour
{
    public float velocidade = 0.7f;
    public float larguraLoop = 24f;

    Vector3 inicio;

    void Start()
    {
        inicio = transform.position;
    }

    void Update()
    {
        transform.Translate(Vector3.right * (velocidade * Time.deltaTime));
        if (transform.position.x - inicio.x >= larguraLoop)
            transform.position -= Vector3.right * larguraLoop;
    }
}
