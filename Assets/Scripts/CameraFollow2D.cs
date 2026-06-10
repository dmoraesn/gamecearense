using UnityEngine;

public class CameraFollow2D : MonoBehaviour
{
    public Transform alvo;
    public Vector3 deslocamento = new Vector3(3f, 1.5f, -10f);
    public float suavidade = 8f;
    public float limiteMinX = -3f;
    public float limiteMaxX = 95f;

    void LateUpdate()
    {
        if (alvo == null)
            return;

        Vector3 desejada = alvo.position + deslocamento;
        desejada.x = Mathf.Clamp(desejada.x, limiteMinX, limiteMaxX);
        desejada.y = deslocamento.y;
        desejada.z = deslocamento.z;
        transform.position = Vector3.Lerp(transform.position, desejada, Time.deltaTime * suavidade);
    }
}
