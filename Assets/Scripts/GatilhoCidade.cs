using UnityEngine;

public class GatilhoCidade : MonoBehaviour
{
    public string nomeCidade;
    public int indiceCidade;
    public bool ultimaCidade;
    public GerenciadorQuiz gerenciadorQuiz;
    public GameObject bloqueioVisual;

    bool usado;

    void OnTriggerEnter2D(Collider2D outro)
    {
        if (usado || !outro.CompareTag("Player"))
            return;

        usado = true;
        GerenciadorJogo.Instancia?.PausarViagem(true);
        if (gerenciadorQuiz != null)
            gerenciadorQuiz.IniciarQuiz(indiceCidade, this);
    }

    public void LiberarEstrada()
    {
        if (bloqueioVisual != null)
            bloqueioVisual.SetActive(false);

        gameObject.SetActive(false);
        if (ultimaCidade)
            GerenciadorJogo.Instancia?.MostrarFinal();
        else
            GerenciadorJogo.Instancia?.PausarViagem(false);
    }
}
