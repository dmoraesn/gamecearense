using UnityEngine;

public class GerenciadorJogo : MonoBehaviour
{
    public static GerenciadorJogo Instancia { get; private set; }

    public PlayerController jogador;
    public TMProSubstituto placarHUD;
    public TMProSubstituto textoFinal;
    public GameObject painelFinal;

    public int moedas;
    public int acertosQuiz;

    void Awake()
    {
        if (Instancia != null && Instancia != this)
        {
            Destroy(gameObject);
            return;
        }

        Instancia = this;
    }

    void Start()
    {
        AtualizarHUD();
        if (painelFinal != null)
            painelFinal.SetActive(false);
    }

    void Update()
    {
        AtualizarHUD();
    }

    public void SomarMoeda()
    {
        moedas++;
        AtualizarHUD();
    }

    public void SomarAcertoQuiz()
    {
        acertosQuiz++;
        AtualizarHUD();
    }

    public void PausarViagem(bool pausar)
    {
        if (jogador != null)
            jogador.DefinirBloqueio(pausar);
    }

    public int PontuacaoTotal()
    {
        return moedas;
    }

    public void MostrarFinal()
    {
        PausarViagem(true);
        if (painelFinal != null)
            painelFinal.SetActive(true);
        if (textoFinal != null)
            textoFinal.text = "Fim da viagem!\nMoedas: " + moedas;
    }

    void AtualizarHUD()
    {
        if (placarHUD != null)
        {
            float inputX = jogador != null ? jogador.DirecaoHorizontal : 0f;
            string correndo = jogador != null && jogador.EstaCorrendo ? "1" : "0";
            string montado = jogador != null && jogador.EstaMontado ? "1" : "0";
            placarHUD.text = "Input X: " + inputX.ToString("0.00") + "  Run: " + correndo + "  Montado: " + montado + "\nLog: SertaoAdentro_debug.log";
        }
    }
}
