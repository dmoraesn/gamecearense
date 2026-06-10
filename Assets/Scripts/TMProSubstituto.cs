using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Text))]
public class TMProSubstituto : MonoBehaviour
{
    Text textoUI;

    public string text
    {
        get
        {
            GarantirTexto();
            return textoUI != null ? textoUI.text : string.Empty;
        }
        set
        {
            GarantirTexto();
            if (textoUI != null)
                textoUI.text = value;
        }
    }

    void Awake()
    {
        GarantirTexto();
    }

    void GarantirTexto()
    {
        if (textoUI == null)
            textoUI = GetComponent<Text>();
    }
}
