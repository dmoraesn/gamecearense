using System;
using System.IO;
using UnityEngine;
using UnityEngine.InputSystem;

public class RuntimeDebugLogger : MonoBehaviour
{
    static RuntimeDebugLogger instancia;
    static string caminhoLog;
    float proximoSnapshot;

    public static string CaminhoLog
    {
        get
        {
            GarantirCaminho();
            return caminhoLog;
        }
    }

    void Awake()
    {
        if (instancia != null && instancia != this)
        {
            Destroy(gameObject);
            return;
        }

        instancia = this;
        DontDestroyOnLoad(gameObject);
        IniciarLog();
    }

    void Update()
    {
        if (Time.unscaledTime < proximoSnapshot)
            return;

        proximoSnapshot = Time.unscaledTime + 1f;
        Log("SNAPSHOT foco=" + Application.isFocused + " tempo=" + Time.realtimeSinceStartup.ToString("0.00") + " devices=" + DescreverDispositivos());
    }

    public static void Log(string mensagem)
    {
        GarantirCaminho();
        string linha = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") + " | " + mensagem + Environment.NewLine;

        try
        {
            File.AppendAllText(caminhoLog, linha);
        }
        catch (Exception erro)
        {
            Debug.LogWarning("Falha ao escrever log runtime: " + erro.Message);
        }
    }

    public static void IniciarLog()
    {
        GarantirCaminho();
        try
        {
            File.WriteAllText(caminhoLog, "Sertao Adentro runtime log" + Environment.NewLine);
        }
        catch (Exception erro)
        {
            Debug.LogWarning("Falha ao iniciar log runtime: " + erro.Message);
        }

        Log("INICIO versaoUnity=" + Application.unityVersion + " plataforma=" + Application.platform + " dataPath=" + Application.dataPath);
        Log("INPUT foco=" + Application.isFocused + " keyboard=" + (Keyboard.current != null) + " gamepad=" + (Gamepad.current != null));
        Log("INPUT devices=" + DescreverDispositivos());
    }

    static string DescreverDispositivos()
    {
        try
        {
            string texto = "";
            foreach (InputDevice device in InputSystem.devices)
            {
                if (texto.Length > 0)
                    texto += "; ";

                texto += device.displayName + " [" + device.layout + "]";
            }

            return texto.Length > 0 ? texto : "nenhum";
        }
        catch (Exception erro)
        {
            return "erro ao listar dispositivos: " + erro.Message;
        }
    }

    static void GarantirCaminho()
    {
        if (!string.IsNullOrEmpty(caminhoLog))
            return;

        string pastaBuild = Path.GetFullPath(Path.Combine(Application.dataPath, ".."));
        caminhoLog = Path.Combine(pastaBuild, "SertaoAdentro_debug.log");
    }
}
