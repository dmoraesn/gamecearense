using UnityEngine;
using UnityEngine.InputSystem;

public class GerenciadorQuiz : MonoBehaviour
{
    [Header("Dados")]
    public DadosQuiz dadosQuiz;

    [Header("Entrada")]
    public InputActionAsset controles;
    public string mapaQuiz = "Quiz";

    [Header("UI")]
    public GameObject painelQuiz;
    public TMProSubstituto tituloCidade;
    public TMProSubstituto textoPergunta;
    public TMProSubstituto[] textosOpcoes;
    public TMProSubstituto textoFeedback;

    InputAction navegar;
    InputAction confirmar;
    InputAction[] escolherDireto;

    GatilhoCidade gatilhoAtual;
    CidadeQuiz cidadeAtual;
    int perguntaAtual;
    int opcaoSelecionada;
    bool quizAberto;

    void Awake()
    {
        ConfigurarEntrada();
        if (painelQuiz != null)
            painelQuiz.SetActive(false);
    }

    void OnEnable()
    {
        navegar?.Enable();
        confirmar?.Enable();
        if (confirmar != null)
            confirmar.performed += ConfirmarOpcao;

        if (escolherDireto == null)
            return;

        for (int i = 0; i < escolherDireto.Length; i++)
        {
            if (escolherDireto[i] != null)
            {
                escolherDireto[i].Enable();
                int indice = i;
                escolherDireto[i].performed += _ => EscolherDireto(indice);
            }
        }
    }

    void OnDisable()
    {
        if (confirmar != null)
            confirmar.performed -= ConfirmarOpcao;
        navegar?.Disable();
        confirmar?.Disable();
        if (escolherDireto == null)
            return;

        foreach (InputAction acao in escolherDireto)
            acao?.Disable();
    }

    void Update()
    {
        if (!quizAberto || navegar == null)
            return;

        float eixo = navegar.ReadValue<Vector2>().y;
        if (Keyboard.current != null)
        {
            if (Keyboard.current.downArrowKey.wasPressedThisFrame || Keyboard.current.sKey.wasPressedThisFrame)
                MudarOpcao(1);
            if (Keyboard.current.upArrowKey.wasPressedThisFrame || Keyboard.current.wKey.wasPressedThisFrame)
                MudarOpcao(-1);
        }

        if (eixo > 0.6f && Time.frameCount % 12 == 0)
            MudarOpcao(-1);
        if (eixo < -0.6f && Time.frameCount % 12 == 0)
            MudarOpcao(1);
    }

    public void IniciarQuiz(int indiceCidade, GatilhoCidade gatilho)
    {
        if (dadosQuiz == null || dadosQuiz.cidades == null || indiceCidade < 0 || indiceCidade >= dadosQuiz.cidades.Length)
        {
            gatilho.LiberarEstrada();
            return;
        }

        gatilhoAtual = gatilho;
        cidadeAtual = dadosQuiz.cidades[indiceCidade];
        perguntaAtual = 0;
        opcaoSelecionada = 0;
        quizAberto = true;
        if (painelQuiz != null)
            painelQuiz.SetActive(true);
        MostrarPergunta();
    }

    void MostrarPergunta()
    {
        PerguntaQuiz pergunta = cidadeAtual.perguntas[perguntaAtual];
        tituloCidade.text = cidadeAtual.nomeCidade;
        textoPergunta.text = pergunta.enunciado;
        textoFeedback.text = "";

        for (int i = 0; i < textosOpcoes.Length; i++)
        {
            bool existeOpcao = pergunta.opcoes != null && i < pergunta.opcoes.Length;
            textosOpcoes[i].gameObject.SetActive(existeOpcao);
            if (existeOpcao)
                textosOpcoes[i].text = PrefixoSelecao(i) + (i + 1) + ". " + pergunta.opcoes[i];
        }
    }

    string PrefixoSelecao(int indice)
    {
        return indice == opcaoSelecionada ? "> " : "  ";
    }

    void MudarOpcao(int delta)
    {
        PerguntaQuiz pergunta = cidadeAtual.perguntas[perguntaAtual];
        int total = pergunta.opcoes.Length;
        opcaoSelecionada = (opcaoSelecionada + delta + total) % total;
        MostrarPergunta();
    }

    void EscolherDireto(int indice)
    {
        if (!quizAberto)
            return;

        opcaoSelecionada = indice;
        ValidarResposta();
    }

    void ConfirmarOpcao(InputAction.CallbackContext contexto)
    {
        if (quizAberto)
            ValidarResposta();
    }

    void ValidarResposta()
    {
        PerguntaQuiz pergunta = cidadeAtual.perguntas[perguntaAtual];
        if (opcaoSelecionada != pergunta.indiceCorreto)
        {
            textoFeedback.text = "Resposta incorreta. Tente de novo.";
            return;
        }

        GerenciadorJogo.Instancia?.SomarAcertoQuiz();
        perguntaAtual++;
        if (perguntaAtual >= cidadeAtual.perguntas.Length)
            EncerrarQuiz();
        else
        {
            opcaoSelecionada = 0;
            MostrarPergunta();
        }
    }

    void EncerrarQuiz()
    {
        quizAberto = false;
        if (painelQuiz != null)
            painelQuiz.SetActive(false);
        gatilhoAtual?.LiberarEstrada();
    }

    void ConfigurarEntrada()
    {
        if (controles == null)
            return;

        InputActionMap mapa = controles.FindActionMap(mapaQuiz, false);
        if (mapa == null)
            return;

        navegar = mapa.FindAction("Navigate", false);
        confirmar = mapa.FindAction("Submit", false);
        escolherDireto = new InputAction[4]
        {
            mapa.FindAction("Option1", false),
            mapa.FindAction("Option2", false),
            mapa.FindAction("Option3", false),
            mapa.FindAction("Option4", false)
        };
    }
}
