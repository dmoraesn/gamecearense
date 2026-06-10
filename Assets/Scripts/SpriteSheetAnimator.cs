using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class SpriteSheetAnimator : MonoBehaviour
{
    [Header("Spritesheets")]
    public Texture2D idleSheet;
    public Texture2D walkSheet;
    public Texture2D runSheet;

    [Header("Grade")]
    public int colunas = 4;
    public int linhas = 4;
    public int framesIdle = 16;
    public int framesWalk = 16;
    public int framesRun = 16;
    public float pixelsPorUnidade = 128f;
    public bool detectarFramesPorTransparencia = true;

    [Header("Animacao")]
    public float fpsIdle = 8f;
    public float fpsWalk = 10f;
    public float fpsRun = 12f;
    public PlayerController jogador;
    public bool usarRunQuandoRapido = true;

    SpriteRenderer renderizador;
    Sprite[] idleFrames;
    Sprite[] walkFrames;
    Sprite[] runFrames;
    string estadoAtual;
    int frameAtual;
    float acumulador;

    void Awake()
    {
        renderizador = GetComponent<SpriteRenderer>();
        idleFrames = CriarFrames(idleSheet, framesIdle);
        walkFrames = CriarFrames(walkSheet, framesWalk);
        runFrames = CriarFrames(runSheet, framesRun);
        AplicarPrimeiroFrame();
    }

    void Update()
    {
        Sprite[] frames = EscolherFrames(out float fps, out string estado);
        if (frames == null || frames.Length == 0)
            return;

        if (estadoAtual != estado)
        {
            estadoAtual = estado;
            frameAtual = 0;
            acumulador = 0f;
        }

        acumulador += Time.deltaTime;
        float intervalo = 1f / Mathf.Max(1f, fps);
        while (acumulador >= intervalo)
        {
            acumulador -= intervalo;
            frameAtual = (frameAtual + 1) % frames.Length;
        }

        renderizador.sprite = frames[frameAtual];
    }

    Sprite[] EscolherFrames(out float fps, out string estado)
    {
        fps = fpsIdle;
        estado = "idle";

        if (jogador == null || !jogador.EstaMovendo)
            return idleFrames != null && idleFrames.Length > 0 ? idleFrames : walkFrames;

        if (usarRunQuandoRapido && jogador.EstaCorrendo && runFrames != null && runFrames.Length > 0)
        {
            fps = fpsRun;
            estado = "run";
            return runFrames;
        }

        fps = fpsWalk;
        estado = "walk";
        return walkFrames != null && walkFrames.Length > 0 ? walkFrames : runFrames;
    }

    Sprite[] CriarFrames(Texture2D textura, int quantidade)
    {
        if (detectarFramesPorTransparencia)
        {
            Sprite[] detectados = CriarFramesDetectados(textura);
            if (detectados != null && detectados.Length > 0)
                return detectados;
        }

        if (textura == null || colunas <= 0 || linhas <= 0 || quantidade <= 0)
            return null;

        int largura = textura.width / colunas;
        int altura = textura.height / linhas;
        int total = Mathf.Min(quantidade, colunas * linhas);
        Sprite[] frames = new Sprite[total];

        for (int i = 0; i < total; i++)
        {
            int coluna = i % colunas;
            int linhaDeBaixo = linhas - 1 - (i / colunas);
            Rect rect = new Rect(coluna * largura, linhaDeBaixo * altura, largura, altura);
            frames[i] = Sprite.Create(textura, rect, new Vector2(0.5f, 0.5f), pixelsPorUnidade);
        }

        return frames;
    }

    Sprite[] CriarFramesDetectados(Texture2D textura)
    {
        if (textura == null)
            return null;

        int largura = textura.width;
        int altura = textura.height;
        Color32[] pixels = textura.GetPixels32();
        bool[] visitado = new bool[pixels.Length];
        System.Collections.Generic.List<RectInt> caixas = new System.Collections.Generic.List<RectInt>();
        System.Collections.Generic.Queue<int> fila = new System.Collections.Generic.Queue<int>();
        int[] dx = { 1, -1, 0, 0 };
        int[] dy = { 0, 0, 1, -1 };

        for (int y = 0; y < altura; y++)
        {
            for (int x = 0; x < largura; x++)
            {
                int inicio = y * largura + x;
                if (visitado[inicio] || pixels[inicio].a < 16)
                    continue;

                int minX = x;
                int maxX = x;
                int minY = y;
                int maxY = y;
                int area = 0;
                visitado[inicio] = true;
                fila.Enqueue(inicio);

                while (fila.Count > 0)
                {
                    int indice = fila.Dequeue();
                    int cx = indice % largura;
                    int cy = indice / largura;
                    area++;
                    minX = Mathf.Min(minX, cx);
                    maxX = Mathf.Max(maxX, cx);
                    minY = Mathf.Min(minY, cy);
                    maxY = Mathf.Max(maxY, cy);

                    for (int i = 0; i < 4; i++)
                    {
                        int nx = cx + dx[i];
                        int ny = cy + dy[i];
                        if (nx < 0 || ny < 0 || nx >= largura || ny >= altura)
                            continue;

                        int proximo = ny * largura + nx;
                        if (visitado[proximo] || pixels[proximo].a < 16)
                            continue;

                        visitado[proximo] = true;
                        fila.Enqueue(proximo);
                    }
                }

                if (area < 500)
                    continue;

                int padding = 4;
                minX = Mathf.Max(0, minX - padding);
                minY = Mathf.Max(0, minY - padding);
                maxX = Mathf.Min(largura - 1, maxX + padding);
                maxY = Mathf.Min(altura - 1, maxY + padding);
                caixas.Add(new RectInt(minX, minY, maxX - minX + 1, maxY - minY + 1));
            }
        }

        caixas.Sort((a, b) =>
        {
            int ay = a.y + a.height / 2;
            int by = b.y + b.height / 2;
            if (Mathf.Abs(ay - by) > 24)
                return by.CompareTo(ay);

            return a.x.CompareTo(b.x);
        });

        Sprite[] frames = new Sprite[caixas.Count];
        for (int i = 0; i < caixas.Count; i++)
        {
            RectInt caixa = caixas[i];
            Rect rect = new Rect(caixa.x, caixa.y, caixa.width, caixa.height);
            frames[i] = Sprite.Create(textura, rect, new Vector2(0.5f, 0.5f), pixelsPorUnidade);
        }

        return frames;
    }

    void AplicarPrimeiroFrame()
    {
        if (idleFrames != null && idleFrames.Length > 0)
            renderizador.sprite = idleFrames[0];
        else if (walkFrames != null && walkFrames.Length > 0)
            renderizador.sprite = walkFrames[0];
        else if (runFrames != null && runFrames.Length > 0)
            renderizador.sprite = runFrames[0];
    }
}
