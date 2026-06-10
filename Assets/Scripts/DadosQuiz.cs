using System;
using UnityEngine;

[CreateAssetMenu(fileName = "DadosQuiz", menuName = "Sertao Adentro/Dados Quiz")]
public class DadosQuiz : ScriptableObject
{
    public CidadeQuiz[] cidades;
}

[Serializable]
public class CidadeQuiz
{
    public string nomeCidade;
    public PerguntaQuiz[] perguntas;
}

[Serializable]
public class PerguntaQuiz
{
    [TextArea] public string enunciado;
    public string[] opcoes;
    public int indiceCorreto;
}
