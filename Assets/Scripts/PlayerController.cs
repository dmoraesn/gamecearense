using UnityEngine;
using UnityEngine.InputSystem;
#if UNITY_STANDALONE_WIN || UNITY_EDITOR_WIN
using System.Runtime.InteropServices;
#endif

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    [Header("Entrada")]
    public InputActionAsset controles;
    public string mapaGameplay = "Gameplay";
    public string acaoMover = "Move";
    public string acaoMontaria = "ToggleMount";

    [Header("Movimento")]
    public float velocidade = 5f;
    public float velocidadeCorrida = 8f;
    public bool movimentoBloqueado;
    public float ajusteYVisualDebug;

    [Header("Visual")]
    public SpriteRenderer visualAPe;
    public SpriteRenderer visualMontado;
    public SpriteRenderer visualJumento;

    Rigidbody2D corpo;
    InputAction mover;
    InputAction montaria;
    float direcaoHorizontal;
    float ultimoInputLog;
    float ultimoMovimentoLog;
    Vector3 ultimaPosicaoLog;
    bool corridaAtiva;
    bool montado;
    bool espacoWin32Anterior;

    public float DirecaoHorizontal => direcaoHorizontal;
    public bool EstaMovendo => Mathf.Abs(direcaoHorizontal) > 0.05f && !movimentoBloqueado;
    public bool EstaCorrendo => corridaAtiva;
    public bool EstaMontado => montado;

#if UNITY_STANDALONE_WIN || UNITY_EDITOR_WIN
    const int VK_A = 0x41;
    const int VK_D = 0x44;
    const int VK_LEFT = 0x25;
    const int VK_RIGHT = 0x27;
    const int VK_SPACE = 0x20;
    const int VK_SHIFT = 0x10;

    [DllImport("user32.dll")]
    static extern short GetAsyncKeyState(int vKey);
#endif

    void Awake()
    {
        corpo = GetComponent<Rigidbody2D>();
        corpo.gravityScale = 0f;
        corpo.freezeRotation = true;
        corpo.bodyType = RigidbodyType2D.Kinematic;
        ConfigurarAcoes();
        AtualizarVisualMontaria();
        ultimaPosicaoLog = transform.position;
        RuntimeDebugLogger.Log("PLAYER Awake pos=" + transform.position + " moverAction=" + (mover != null) + " montariaAction=" + (montaria != null));
    }

    void OnEnable()
    {
        mover?.Enable();
        montaria?.Enable();
    }

    void OnDisable()
    {
        mover?.Disable();
        montaria?.Disable();
    }

    void Update()
    {
        direcaoHorizontal = movimentoBloqueado ? 0f : LerDirecaoHorizontal();
        corridaAtiva = !movimentoBloqueado && Mathf.Abs(direcaoHorizontal) > 0.05f && BotaoCorridaSegurado();
        RegistrarInputPeriodico();
        if (Mathf.Abs(direcaoHorizontal) > 0.01f)
            VirarVisual(direcaoHorizontal);

        if (!movimentoBloqueado && BotaoMontariaPressionado())
            AlternarMontaria();
    }

    void FixedUpdate()
    {
        float velocidadeAtual = corridaAtiva ? velocidadeCorrida : velocidade;
        Vector3 deslocamento = Vector3.right * (direcaoHorizontal * velocidadeAtual * Time.fixedDeltaTime);
        transform.position += deslocamento;
        corpo.position = transform.position;
        RegistrarMovimentoPeriodico(deslocamento);
    }

    public void DefinirBloqueio(bool bloqueado)
    {
        movimentoBloqueado = bloqueado;
        direcaoHorizontal = 0f;
        corridaAtiva = false;
        corpo.linearVelocity = Vector2.zero;
    }

    void ConfigurarAcoes()
    {
        if (controles == null)
            return;

        InputActionMap mapa = controles.FindActionMap(mapaGameplay, false);
        if (mapa == null)
        {
            RuntimeDebugLogger.Log("INPUT action map nao encontrado: " + mapaGameplay);
            return;
        }

        mover = mapa.FindAction(acaoMover, false);
        montaria = mapa.FindAction(acaoMontaria, false);
        RuntimeDebugLogger.Log("INPUT actions configuradas mover=" + (mover != null) + " montaria=" + (montaria != null));
    }

    void AlternarMontaria()
    {
        if (movimentoBloqueado)
            return;

        montado = !montado;
        AtualizarVisualMontaria();
        RuntimeDebugLogger.Log("PLAYER montaria=" + montado);
    }

    float LerDirecaoHorizontal()
    {
        float direcao = mover != null ? mover.ReadValue<Vector2>().x : 0f;

        if (Mathf.Abs(direcao) < 0.05f && Keyboard.current != null)
        {
            if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed)
            {
                direcao -= 1f;
                RuntimeDebugLogger.Log("INPUT teclado novo esquerda A/Left");
            }
            if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed)
            {
                direcao += 1f;
                RuntimeDebugLogger.Log("INPUT teclado novo direita D/Right");
            }
        }

        if (Mathf.Abs(direcao) < 0.05f && Gamepad.current != null)
        {
            direcao = Gamepad.current.leftStick.x.ReadValue();
            if (Mathf.Abs(direcao) < 0.05f)
                direcao = Gamepad.current.dpad.x.ReadValue();

            if (Mathf.Abs(direcao) >= 0.05f)
                RuntimeDebugLogger.Log("INPUT gamepad novo eixo=" + direcao.ToString("0.00") + " nome=" + Gamepad.current.displayName);
        }

        if (Mathf.Abs(direcao) < 0.05f)
        {
            if (UnityEngine.Input.GetKey(KeyCode.A) || UnityEngine.Input.GetKey(KeyCode.LeftArrow))
            {
                direcao -= 1f;
                RuntimeDebugLogger.Log("INPUT teclado legado esquerda A/Left");
            }
            if (UnityEngine.Input.GetKey(KeyCode.D) || UnityEngine.Input.GetKey(KeyCode.RightArrow))
            {
                direcao += 1f;
                RuntimeDebugLogger.Log("INPUT teclado legado direita D/Right");
            }

            try
            {
                float eixo = UnityEngine.Input.GetAxisRaw("Horizontal");
                if (Mathf.Abs(eixo) > Mathf.Abs(direcao))
                {
                    direcao = eixo;
                    RuntimeDebugLogger.Log("INPUT eixo legado Horizontal=" + eixo.ToString("0.00"));
                }
            }
            catch (System.InvalidOperationException)
            {
                // O projeto pode estar rodando apenas com o novo Input System.
            }
        }

#if UNITY_STANDALONE_WIN || UNITY_EDITOR_WIN
        if (Mathf.Abs(direcao) < 0.05f)
        {
            if (TeclaWindowsPressionada(VK_A) || TeclaWindowsPressionada(VK_LEFT))
            {
                direcao -= 1f;
                RuntimeDebugLogger.Log("INPUT Win32 esquerda A/Left");
            }

            if (TeclaWindowsPressionada(VK_D) || TeclaWindowsPressionada(VK_RIGHT))
            {
                direcao += 1f;
                RuntimeDebugLogger.Log("INPUT Win32 direita D/Right");
            }
        }
#endif

        return Mathf.Clamp(direcao, -1f, 1f);
    }

    bool BotaoMontariaPressionado()
    {
        if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
            return true;

        if (Gamepad.current != null && Gamepad.current.buttonEast.wasPressedThisFrame)
            return true;

        try
        {
            if (UnityEngine.Input.GetKeyDown(KeyCode.Space) || UnityEngine.Input.GetKeyDown(KeyCode.JoystickButton1))
                return true;
        }
        catch (System.InvalidOperationException)
        {
            // O projeto pode estar rodando apenas com o novo Input System.
        }

#if UNITY_STANDALONE_WIN || UNITY_EDITOR_WIN
        bool espacoAgora = TeclaWindowsPressionada(VK_SPACE);
        bool espacoPressionadoAgora = espacoAgora && !espacoWin32Anterior;
        espacoWin32Anterior = espacoAgora;
        if (espacoPressionadoAgora)
            return true;
#endif

        return false;
    }

    bool BotaoCorridaSegurado()
    {
        if (Keyboard.current != null && (Keyboard.current.leftShiftKey.isPressed || Keyboard.current.rightShiftKey.isPressed))
            return true;

        if (Gamepad.current != null && Gamepad.current.buttonSouth.isPressed)
            return true;

        try
        {
            if (UnityEngine.Input.GetKey(KeyCode.LeftShift) || UnityEngine.Input.GetKey(KeyCode.RightShift) || UnityEngine.Input.GetKey(KeyCode.JoystickButton0))
                return true;
        }
        catch (System.InvalidOperationException)
        {
            // O projeto pode estar rodando apenas com o novo Input System.
        }

#if UNITY_STANDALONE_WIN || UNITY_EDITOR_WIN
        if (TeclaWindowsPressionada(VK_SHIFT))
            return true;
#endif

        return false;
    }

#if UNITY_STANDALONE_WIN || UNITY_EDITOR_WIN
    bool TeclaWindowsPressionada(int virtualKey)
    {
        return (GetAsyncKeyState(virtualKey) & 0x8000) != 0;
    }
#endif

    void RegistrarInputPeriodico()
    {
        if (Time.unscaledTime < ultimoInputLog + 0.5f)
            return;

        ultimoInputLog = Time.unscaledTime;
        RuntimeDebugLogger.Log("PLAYER inputX=" + direcaoHorizontal.ToString("0.00") + " correndo=" + corridaAtiva + " montado=" + montado + " bloqueado=" + movimentoBloqueado + " pos=" + transform.position);
    }

    void RegistrarMovimentoPeriodico(Vector3 deslocamento)
    {
        if (Time.unscaledTime < ultimoMovimentoLog + 0.5f)
            return;

        ultimoMovimentoLog = Time.unscaledTime;
        Vector3 deltaDesdeUltimo = transform.position - ultimaPosicaoLog;
        ultimaPosicaoLog = transform.position;
        RuntimeDebugLogger.Log("PLAYER movimento frameDelta=" + deslocamento + " deltaMeioSegundo=" + deltaDesdeUltimo + " correndo=" + corridaAtiva + " pos=" + transform.position);
    }

    void AtualizarVisualMontaria()
    {
        if (visualAPe != null)
            visualAPe.enabled = !montado;
        if (visualMontado != null)
            visualMontado.enabled = montado;
        if (visualJumento != null)
            visualJumento.enabled = !montado;
    }

    void VirarVisual(float direcao)
    {
        Vector3 escala = transform.localScale;
        escala.x = Mathf.Abs(escala.x) * Mathf.Sign(direcao);
        transform.localScale = escala;
    }
}
