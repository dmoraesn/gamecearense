using System.IO;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class FerramentasDemoSertao
{
    const string CenaPath = "Assets/Scenes/SertaoAdentroDemo.unity";

    [MenuItem("Sertao Adentro/Criar demo graybox")]
    public static void CriarDemoCompleta()
    {
        Directory.CreateDirectory("Assets/Scenes");
        Directory.CreateDirectory("Assets/Art/Placeholders");
        Directory.CreateDirectory("Assets/Data");
        PrepararCenarioImportado();

        PlayerSettings.productName = "Sertao Adentro";
        PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
        PlayerSettings.defaultScreenWidth = 1280;
        PlayerSettings.defaultScreenHeight = 720;
        PlayerSettings.resizableWindow = true;
        PlayerSettings.runInBackground = true;

        Sprite branco = CriarSprite("branco", Color.white);
        Sprite nuvemFallback = CriarSprite("nuvem", new Color(0.95f, 0.96f, 0.92f));
        Sprite[] nuvens = CarregarSpritesNuvens("nuvens.png", nuvemFallback);
        Sprite serra = CarregarSpriteCenario("serras.png", true, CriarSprite("serra", new Color(0.26f, 0.43f, 0.38f)));
        Sprite barro = CarregarSpriteCenario("estrada.png", true, CriarSprite("estrada_barro", new Color(0.48f, 0.27f, 0.13f)));
        Sprite jogadorSprite = CriarSprite("jogador", new Color(0.9f, 0.42f, 0.18f));
        Sprite jumentoSprite = CriarSprite("jumento", new Color(0.46f, 0.46f, 0.5f));
        Sprite montadoSprite = CriarSprite("jogador_montado", new Color(0.96f, 0.68f, 0.28f));
        Sprite monumentoSprite = CriarSprite("monumento", new Color(0.62f, 0.62f, 0.65f));
        Sprite farolMucuripe = CarregarSpriteCenario("farolMucuripe.png", true, monumentoSprite);
        Sprite solSprite = CarregarSpriteCenario("sol.png", true, CriarSprite("sol", new Color(1f, 0.76f, 0.18f)));
        Texture2D vaqueiroIdle = CarregarTexturaAnimacao("Vaqueiro-idle.png");
        Texture2D vaqueiroWalk = CarregarTexturaAnimacao("Vaqueiro-walk.png");
        Texture2D vaqueiroRun = CarregarTexturaAnimacao("vaqueiro-run.png");
        Texture2D jumentinhoIdle = CarregarTexturaAnimacao("jumentinho-walk.png");
        Texture2D jumentinhoWalk = CarregarTexturaAnimacao("jumentinho-walk.png");
        Texture2D jumentinhoRun = CarregarTexturaAnimacao("jumentinho-run.png");
        Texture2D montadoIdle = CarregarTexturaAnimacao("vaqueiro_no_jumento-idle.png");
        Texture2D montadoWalk = CarregarTexturaAnimacao("vaqueiro_no_jumento-walk.png");
        Texture2D montadoRun = CarregarTexturaAnimacao("vaqueiro_no_jumento-run.png");

        InputActionAsset input = CriarInputActions();

        Scene cena = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        Physics2D.gravity = Vector2.zero;

        new GameObject("RuntimeDebugLogger").AddComponent<RuntimeDebugLogger>();

        GameObject cameraGO = new GameObject("Camera Principal");
        Camera camera = cameraGO.AddComponent<Camera>();
        camera.orthographic = true;
        camera.orthographicSize = 5f;
        camera.backgroundColor = new Color(0.43f, 0.76f, 0.94f);
        cameraGO.tag = "MainCamera";
        cameraGO.transform.position = new Vector3(3f, 0.8f, -10f);

        GameObject jogador = CriarJogador(
            input,
            jogadorSprite,
            jumentoSprite,
            montadoSprite,
            vaqueiroIdle,
            vaqueiroWalk,
            vaqueiroRun,
            jumentinhoIdle,
            jumentinhoWalk,
            jumentinhoRun,
            montadoIdle,
            montadoWalk,
            montadoRun);
        CameraFollow2D follow = cameraGO.AddComponent<CameraFollow2D>();
        follow.alvo = jogador.transform;
        follow.deslocamento = new Vector3(3f, 0.8f, -10f);

        CriarCamadasParallax(jogador.transform, branco, nuvens, serra, solSprite);
        CriarEstradaInfinita(jogador.transform, branco, barro);
        CriarFarolMucuripe(farolMucuripe);

        GameObject canvas = CriarCanvas();
        TMProSubstituto hud = CriarTexto(canvas.transform, "HUD Placar", new Vector2(20f, -20f), new Vector2(620f, 42f), 20, TextAnchor.MiddleLeft);
        hud.GetComponent<Text>().color = Color.black;

        GameObject painelFinal;
        TMProSubstituto textoFinal;
        CriarPainelFinal(canvas.transform, out painelFinal, out textoFinal);

        GameObject gerenciadores = new GameObject("Gerenciadores");
        GerenciadorJogo jogo = gerenciadores.AddComponent<GerenciadorJogo>();
        jogo.jogador = jogador.GetComponent<PlayerController>();
        jogo.placarHUD = hud;
        jogo.painelFinal = painelFinal;
        jogo.textoFinal = textoFinal;

        EditorSceneManager.SaveScene(cena, CenaPath);
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(CenaPath, true) };
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
    }

    public static void GerarBuildWindows()
    {
        CriarDemoCompleta();
        Directory.CreateDirectory("Builds/Windows");
        BuildPipeline.BuildPlayer(EditorBuildSettings.scenes, "Builds/Windows/SertaoAdentro.exe", BuildTarget.StandaloneWindows64, BuildOptions.None);
    }

    static Sprite CriarSprite(string nome, Color cor)
    {
        string path = "Assets/Art/Placeholders/" + nome + ".png";
        if (!File.Exists(path))
        {
            Texture2D textura = new Texture2D(16, 16);
            Color[] pixels = new Color[16 * 16];
            for (int i = 0; i < pixels.Length; i++)
                pixels[i] = cor;
            textura.SetPixels(pixels);
            textura.Apply();
            EscreverBytesComRetry(path, textura.EncodeToPNG());
        }

        AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
        TextureImporter importer = (TextureImporter)AssetImporter.GetAtPath(path);
        importer.textureType = TextureImporterType.Sprite;
        importer.spritePixelsPerUnit = 16;
        importer.filterMode = FilterMode.Point;
        importer.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }

    static void PrepararCenarioImportado()
    {
        string origem = "Assets/Art/Cenario";
        if (!Directory.Exists(origem))
            return;

        Directory.CreateDirectory(origem + "/Processed");
        string[] arquivos = Directory.GetFiles(origem, "*.png", SearchOption.TopDirectoryOnly);
        foreach (string arquivo in arquivos)
        {
            if (Path.GetFileName(arquivo).StartsWith("_"))
                continue;

            bool manterOpaco = Path.GetFileName(arquivo) == "ceu.png";
            string destino = origem + "/Processed/" + Path.GetFileName(arquivo);
            if (manterOpaco)
                CopiarArquivoComRetry(arquivo, destino);
            else
                RemoverFundoClaroConectado(arquivo, destino);

            ConfigurarSpriteImportado(destino, !manterOpaco);
        }

        AssetDatabase.Refresh();
    }

    static Sprite CarregarSpriteCenario(string nomeArquivo, bool processado, Sprite fallback)
    {
        string path = "Assets/Art/Cenario/" + (processado ? "Processed/" : "") + nomeArquivo;
        Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
        return sprite != null ? sprite : fallback;
    }

    static Sprite[] CarregarSpritesNuvens(string nomeArquivo, Sprite fallback)
    {
        string origem = "Assets/Art/Cenario/" + nomeArquivo;
        string pasta = "Assets/Art/Cenario/Processed/Nuvens";
        if (File.Exists(origem))
        {
            Directory.CreateDirectory(pasta);
            CriarRecortesNuvens(origem, pasta);
        }

        AssetDatabase.Refresh();
        List<Sprite> sprites = new List<Sprite>();
        string[] arquivos = Directory.Exists(pasta) ? Directory.GetFiles(pasta, "nuvem_*.png", SearchOption.TopDirectoryOnly) : new string[0];
        System.Array.Sort(arquivos);
        foreach (string arquivo in arquivos)
        {
            string path = arquivo.Replace("\\", "/");
            ConfigurarSpriteImportado(path, true);
            Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
            if (sprite != null)
                sprites.Add(sprite);
        }

        if (sprites.Count == 0 && fallback != null)
            sprites.Add(fallback);
        return sprites.ToArray();
    }

    static void CriarRecortesNuvens(string origem, string pastaDestino)
    {
        ConfigurarTexturaLegivel(origem);
        Texture2D textura = AssetDatabase.LoadAssetAtPath<Texture2D>(origem);
        if (textura == null)
            return;

        int largura = textura.width;
        int altura = textura.height;
        Color32[] pixels = textura.GetPixels32();
        foreach (string antigo in Directory.GetFiles(pastaDestino, "nuvem_*.png", SearchOption.TopDirectoryOnly))
            File.Delete(antigo);
        foreach (string antigoMeta in Directory.GetFiles(pastaDestino, "nuvem_*.png.meta", SearchOption.TopDirectoryOnly))
            File.Delete(antigoMeta);

        bool[] solido = new bool[pixels.Length];
        bool[] visitado = new bool[pixels.Length];
        for (int i = 0; i < pixels.Length; i++)
            solido[i] = EhPixelNuvem(pixels[i]);

        List<RectInt> caixas = DetectarCaixasConectadas(solido, visitado, largura, altura, 1600);
        caixas.Sort((a, b) =>
        {
            int ay = a.y + a.height / 2;
            int by = b.y + b.height / 2;
            if (Mathf.Abs(ay - by) > 36)
                return by.CompareTo(ay);
            return a.x.CompareTo(b.x);
        });

        int indice = 0;
        foreach (RectInt caixaOriginal in caixas)
        {
            RectInt caixa = AplicarPadding(caixaOriginal, largura, altura, 8);
            Texture2D recorte = new Texture2D(caixa.width, caixa.height, TextureFormat.RGBA32, false);
            Color32[] recortados = new Color32[caixa.width * caixa.height];
            for (int y = 0; y < caixa.height; y++)
            {
                for (int x = 0; x < caixa.width; x++)
                {
                    int origemIndice = (caixa.y + y) * largura + caixa.x + x;
                    Color32 cor = pixels[origemIndice];
                    if (!solido[origemIndice])
                        cor.a = 0;
                    recortados[y * caixa.width + x] = cor;
                }
            }

            recorte.SetPixels32(recortados);
            recorte.Apply();
            string destino = pastaDestino + "/nuvem_" + indice.ToString("00") + ".png";
            EscreverBytesComRetry(destino, recorte.EncodeToPNG());
            Object.DestroyImmediate(recorte);
            indice++;
        }
    }

    static List<RectInt> DetectarCaixasConectadas(bool[] solido, bool[] visitado, int largura, int altura, int areaMinima)
    {
        List<RectInt> caixas = new List<RectInt>();
        Queue<int> fila = new Queue<int>();
        int[] dx = { 1, -1, 0, 0 };
        int[] dy = { 0, 0, 1, -1 };

        for (int y = 0; y < altura; y++)
        {
            for (int x = 0; x < largura; x++)
            {
                int inicio = y * largura + x;
                if (visitado[inicio] || !solido[inicio])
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
                        if (visitado[proximo] || !solido[proximo])
                            continue;

                        visitado[proximo] = true;
                        fila.Enqueue(proximo);
                    }
                }

                if (area >= areaMinima)
                    caixas.Add(new RectInt(minX, minY, maxX - minX + 1, maxY - minY + 1));
            }
        }

        return caixas;
    }

    static RectInt AplicarPadding(RectInt caixa, int largura, int altura, int padding)
    {
        int x = Mathf.Max(0, caixa.x - padding);
        int y = Mathf.Max(0, caixa.y - padding);
        int maxX = Mathf.Min(largura - 1, caixa.x + caixa.width - 1 + padding);
        int maxY = Mathf.Min(altura - 1, caixa.y + caixa.height - 1 + padding);
        return new RectInt(x, y, maxX - x + 1, maxY - y + 1);
    }

    static bool EhPixelNuvem(Color32 cor)
    {
        if (cor.a < 24)
            return false;

        int soma = cor.r + cor.g + cor.b;
        if (cor.r > 238 && cor.g > 222 && cor.b > 180)
            return true;

        if (cor.r > 210 && cor.g > 198 && cor.b > 175 && soma > 610)
            return true;

        return cor.r > 228 && cor.g > 205 && cor.b > 150 && soma > 595 && Mathf.Abs(cor.r - cor.g) < 55;
    }

    static Texture2D CarregarTexturaAnimacao(string nomeArquivo)
    {
        string origem = "Assets/Art/Cenario/" + nomeArquivo;
        if (!File.Exists(origem))
            return null;

        Directory.CreateDirectory("Assets/Art/Cenario/Processed/Animacoes");
        string path = "Assets/Art/Cenario/Processed/Animacoes/" + nomeArquivo;
        RemoverFundoVerdeSpritesheet(origem, path);
        AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
        TextureImporter importer = (TextureImporter)AssetImporter.GetAtPath(path);
        if (importer != null)
        {
            importer.textureType = TextureImporterType.Default;
            importer.isReadable = true;
            importer.mipmapEnabled = false;
            importer.alphaIsTransparency = true;
            importer.filterMode = FilterMode.Point;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.SaveAndReimport();
        }

        return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
    }

    static void RemoverFundoVerdeSpritesheet(string origem, string destino)
    {
        ConfigurarTexturaLegivel(origem);
        Texture2D textura = AssetDatabase.LoadAssetAtPath<Texture2D>(origem);
        if (textura == null)
            return;

        Color32[] pixels = textura.GetPixels32();
        Color32 fundo = pixels[0];
        for (int i = 0; i < pixels.Length; i++)
        {
            if (pixels[i].a < 210 || DistanciaCor(pixels[i], fundo) < 38 || EhVerdeFundo(pixels[i]))
                pixels[i].a = 0;
        }

        Texture2D saida = new Texture2D(textura.width, textura.height, TextureFormat.RGBA32, false);
        saida.SetPixels32(pixels);
        saida.Apply();
        EscreverBytesComRetry(destino, saida.EncodeToPNG());
        Object.DestroyImmediate(saida);
    }

    static int DistanciaCor(Color32 a, Color32 b)
    {
        int dr = a.r - b.r;
        int dg = a.g - b.g;
        int db = a.b - b.b;
        return Mathf.Abs(dr) + Mathf.Abs(dg) + Mathf.Abs(db);
    }

    static bool EhVerdeFundo(Color32 cor)
    {
        return cor.g > 70 && cor.g > cor.r + 20 && cor.g > cor.b + 10 && cor.r < 100 && cor.b < 120;
    }

    static void ConfigurarSpriteImportado(string path, bool tight)
    {
        AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
        TextureImporter importer = (TextureImporter)AssetImporter.GetAtPath(path);
        if (importer == null)
            return;

        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single;
        importer.spritePixelsPerUnit = 128;
        importer.alphaIsTransparency = true;
        importer.mipmapEnabled = false;
        importer.filterMode = FilterMode.Point;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        importer.SaveAndReimport();
    }

    static void RemoverFundoClaroConectado(string origem, string destino)
    {
        ConfigurarTexturaLegivel(origem);
        Texture2D textura = AssetDatabase.LoadAssetAtPath<Texture2D>(origem);
        if (textura == null)
            return;

        Texture2D saida = new Texture2D(textura.width, textura.height, TextureFormat.RGBA32, false);
        Color32[] pixels = textura.GetPixels32();
        bool[] visitado = new bool[pixels.Length];
        Queue<int> fila = new Queue<int>();
        int largura = textura.width;
        int altura = textura.height;

        for (int x = 0; x < largura; x++)
        {
            TentarAdicionarFundo(x, 0, largura, pixels, visitado, fila);
            TentarAdicionarFundo(x, altura - 1, largura, pixels, visitado, fila);
        }

        for (int y = 0; y < altura; y++)
        {
            TentarAdicionarFundo(0, y, largura, pixels, visitado, fila);
            TentarAdicionarFundo(largura - 1, y, largura, pixels, visitado, fila);
        }

        int[] dx = { 1, -1, 0, 0 };
        int[] dy = { 0, 0, 1, -1 };
        while (fila.Count > 0)
        {
            int indice = fila.Dequeue();
            int x = indice % largura;
            int y = indice / largura;
            pixels[indice].a = 0;

            for (int i = 0; i < 4; i++)
            {
                int nx = x + dx[i];
                int ny = y + dy[i];
                if (nx < 0 || ny < 0 || nx >= largura || ny >= altura)
                    continue;

                TentarAdicionarFundo(nx, ny, largura, pixels, visitado, fila);
            }
        }

        int minX = largura;
        int minY = altura;
        int maxX = 0;
        int maxY = 0;
        for (int y = 0; y < altura; y++)
        {
            for (int x = 0; x < largura; x++)
            {
                if (pixels[y * largura + x].a == 0)
                    continue;

                minX = Mathf.Min(minX, x);
                minY = Mathf.Min(minY, y);
                maxX = Mathf.Max(maxX, x);
                maxY = Mathf.Max(maxY, y);
            }
        }

        if (minX > maxX || minY > maxY)
        {
            CopiarArquivoComRetry(origem, destino);
            Object.DestroyImmediate(saida);
            return;
        }

        int cropW = maxX - minX + 1;
        int cropH = maxY - minY + 1;
        Texture2D recortada = new Texture2D(cropW, cropH, TextureFormat.RGBA32, false);
        Color32[] pixelsRecortados = new Color32[cropW * cropH];
        for (int y = 0; y < cropH; y++)
        {
            for (int x = 0; x < cropW; x++)
                pixelsRecortados[y * cropW + x] = pixels[(y + minY) * largura + x + minX];
        }

        recortada.SetPixels32(pixelsRecortados);
        recortada.Apply();
        EscreverBytesComRetry(destino, recortada.EncodeToPNG());
        Object.DestroyImmediate(saida);
        Object.DestroyImmediate(recortada);
    }

    static void ConfigurarTexturaLegivel(string path)
    {
        AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
        TextureImporter importer = (TextureImporter)AssetImporter.GetAtPath(path);
        if (importer == null)
            return;

        importer.textureType = TextureImporterType.Default;
        importer.isReadable = true;
        importer.mipmapEnabled = false;
        importer.alphaIsTransparency = true;
        importer.SaveAndReimport();
    }

    static void TentarAdicionarFundo(int x, int y, int largura, Color32[] pixels, bool[] visitado, Queue<int> fila)
    {
        int indice = y * largura + x;
        if (visitado[indice] || !EhFundoClaro(pixels[indice]))
            return;

        visitado[indice] = true;
        fila.Enqueue(indice);
    }

    static bool EhFundoClaro(Color32 cor)
    {
        if (cor.a < 245)
            return true;

        int max = Mathf.Max(cor.r, Mathf.Max(cor.g, cor.b));
        int min = Mathf.Min(cor.r, Mathf.Min(cor.g, cor.b));
        return cor.r > 210 && cor.g > 210 && cor.b > 210 && max - min < 45;
    }

    static void CopiarArquivoComRetry(string origem, string destino)
    {
        EscreverBytesComRetry(destino, File.ReadAllBytes(origem));
    }

    static void EscreverBytesComRetry(string destino, byte[] bytes)
    {
        for (int tentativa = 0; tentativa < 8; tentativa++)
        {
            try
            {
                File.WriteAllBytes(destino, bytes);
                return;
            }
            catch (IOException)
            {
                System.Threading.Thread.Sleep(120);
            }
        }

        File.WriteAllBytes(destino, bytes);
    }

    static InputActionAsset CriarInputActions()
    {
        string path = "Assets/Data/ControlesSertao.asset";
        InputActionAsset asset = ScriptableObject.CreateInstance<InputActionAsset>();

        InputActionMap gameplay = new InputActionMap("Gameplay");
        InputAction mover = gameplay.AddAction("Move", InputActionType.Value);
        mover.AddCompositeBinding("2DVector")
            .With("Left", "<Keyboard>/leftArrow")
            .With("Right", "<Keyboard>/rightArrow")
            .With("Left", "<Keyboard>/a")
            .With("Right", "<Keyboard>/d");
        mover.AddBinding("<Gamepad>/leftStick");
        mover.AddBinding("<Gamepad>/dpad");
        gameplay.AddAction("ToggleMount", InputActionType.Button).AddBinding("<Gamepad>/buttonEast");
        gameplay.FindAction("ToggleMount").AddBinding("<Keyboard>/space");

        InputActionMap quiz = new InputActionMap("Quiz");
        InputAction navegar = quiz.AddAction("Navigate", InputActionType.Value);
        navegar.AddBinding("<Gamepad>/leftStick");
        navegar.AddBinding("<Gamepad>/dpad");
        quiz.AddAction("Submit", InputActionType.Button).AddBinding("<Gamepad>/buttonSouth");
        quiz.FindAction("Submit").AddBinding("<Keyboard>/enter");
        quiz.FindAction("Submit").AddBinding("<Keyboard>/space");
        quiz.AddAction("Option1", InputActionType.Button).AddBinding("<Keyboard>/1");
        quiz.AddAction("Option2", InputActionType.Button).AddBinding("<Keyboard>/2");
        quiz.AddAction("Option3", InputActionType.Button).AddBinding("<Keyboard>/3");
        quiz.AddAction("Option4", InputActionType.Button).AddBinding("<Keyboard>/4");

        asset.AddActionMap(gameplay);
        asset.AddActionMap(quiz);

        AssetDatabase.DeleteAsset(path);
        AssetDatabase.CreateAsset(asset, path);
        return AssetDatabase.LoadAssetAtPath<InputActionAsset>(path);
    }

    static DadosQuiz CriarDadosQuiz()
    {
        string path = "Assets/Data/DadosQuiz.asset";
        DadosQuiz dados = AssetDatabase.LoadAssetAtPath<DadosQuiz>(path);
        if (dados == null)
            dados = ScriptableObject.CreateInstance<DadosQuiz>();

        dados.cidades = new[]
        {
            new CidadeQuiz
            {
                nomeCidade = "Fortaleza",
                perguntas = new[]
                {
                    Pergunta("Qual e a capital do Ceara?", 0, "Fortaleza", "Sobral", "Juazeiro do Norte", "Caninde"),
                    Pergunta("Qual monumento placeholder marca Fortaleza nesta demo?", 1, "Pedra", "Retangulo cinza", "Cacto", "Moeda")
                }
            },
            new CidadeQuiz
            {
                nomeCidade = "Caninde",
                perguntas = new[]
                {
                    Pergunta("Caninde e associado a qual santo em seu principal santuario?", 2, "Sao Jose", "Santo Antonio", "Sao Francisco", "Sao Pedro"),
                    Pergunta("Nesta demo, o jumentinho muda a velocidade?", 1, "Sim", "Nao, e apenas visual", "Somente no asfalto", "Somente no barro")
                }
            },
            new CidadeQuiz
            {
                nomeCidade = "Quixada",
                perguntas = new[]
                {
                    Pergunta("Qual formacao famosa representa Quixada no roteiro?", 0, "Pedra da Galinha Choca", "Ponte dos Ingleses", "Farol", "Basilica"),
                    Pergunta("O objetivo ao acertar o quiz e...", 2, "Ganhar vida", "Ativar combate", "Liberar a estrada", "Pular mais alto")
                }
            }
        };

        if (AssetDatabase.GetAssetPath(dados) == string.Empty)
            AssetDatabase.CreateAsset(dados, path);
        EditorUtility.SetDirty(dados);
        return dados;
    }

    static PerguntaQuiz Pergunta(string enunciado, int correta, params string[] opcoes)
    {
        return new PerguntaQuiz { enunciado = enunciado, indiceCorreto = correta, opcoes = opcoes };
    }

    static GameObject CriarJogador(
        InputActionAsset input,
        Sprite spritePe,
        Sprite spriteJumento,
        Sprite spriteMontado,
        Texture2D vaqueiroIdle,
        Texture2D vaqueiroWalk,
        Texture2D vaqueiroRun,
        Texture2D jumentinhoIdle,
        Texture2D jumentinhoWalk,
        Texture2D jumentinhoRun,
        Texture2D montadoIdle,
        Texture2D montadoWalk,
        Texture2D montadoRun)
    {
        GameObject jogador = new GameObject("Sertanejo_Player");
        jogador.tag = "Player";
        jogador.transform.position = new Vector3(0f, -4.55f, 0f);
        Rigidbody2D rb = jogador.AddComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.gravityScale = 0f;
        rb.freezeRotation = true;
        BoxCollider2D col = jogador.AddComponent<BoxCollider2D>();
        col.size = new Vector2(0.9f, 1.2f);

        GameObject pe = CriarSpriteGO("Visual_A_Pe", spritePe, jogador.transform, new Vector3(0f, -1.62f, 0f), new Vector2(0.9f, 1.2f), 10);
        GameObject jumento = CriarSpriteGO("Visual_Jumentinho", spriteJumento, jogador.transform, new Vector3(-0.82f, -1.72f, 0f), new Vector2(0.9f, 0.75f), 9);
        GameObject montado = CriarSpriteGO("Visual_Montado", spriteMontado, jogador.transform, new Vector3(0f, -1.6f, 0f), new Vector2(1.25f, 1.35f), 10);

        PlayerController controller = jogador.AddComponent<PlayerController>();
        controller.controles = input;
        controller.visualAPe = pe.GetComponent<SpriteRenderer>();
        controller.visualJumento = jumento.GetComponent<SpriteRenderer>();
        controller.visualMontado = montado.GetComponent<SpriteRenderer>();
        AdicionarAnimadorSpritesheet(pe, controller, vaqueiroIdle, vaqueiroWalk, vaqueiroRun, 320f, true);
        AdicionarAnimadorSpritesheet(jumento, controller, jumentinhoIdle, jumentinhoWalk, jumentinhoRun, 320f, true);
        AdicionarAnimadorSpritesheet(montado, controller, montadoIdle, montadoWalk, montadoRun, 320f, true);
        return jogador;
    }

    static void AdicionarAnimadorSpritesheet(GameObject alvo, PlayerController jogador, Texture2D idle, Texture2D walk, Texture2D run, float pixelsPorUnidade, bool usarRun)
    {
        if (alvo == null || (idle == null && walk == null && run == null))
            return;

        SpriteSheetAnimator animador = alvo.AddComponent<SpriteSheetAnimator>();
        animador.jogador = jogador;
        animador.idleSheet = idle;
        animador.walkSheet = walk;
        animador.runSheet = run;
        animador.colunas = 5;
        animador.linhas = 5;
        animador.framesIdle = 25;
        animador.framesWalk = 25;
        animador.framesRun = 25;
        animador.pixelsPorUnidade = 128f;
        animador.usarRunQuandoRapido = usarRun;
    }

    static void CriarCamadasParallax(Transform alvo, Sprite branco, Sprite[] nuvens, Sprite serra, Sprite sol)
    {
        CriarCeuUniforme(alvo, branco);
        CriarSpriteGO("Sol", sol, null, new Vector3(6.5f, 3.65f, 3f), new Vector2(1.5f, 1.5f), 1);
        CriarNuvem(nuvens, 0, new Vector3(-8f, 3.35f, 6f), new Vector2(2.4f, 0.78f), 0.08f, 42f);
        CriarNuvem(nuvens, 1, new Vector3(1f, 2.95f, 6f), new Vector2(2.1f, 0.68f), 0.11f, 42f);
        CriarNuvem(nuvens, 2, new Vector3(12f, 3.55f, 6f), new Vector2(2.7f, 0.82f), 0.07f, 42f);
        CriarNuvem(nuvens, 0, new Vector3(24f, 3.1f, 6f), new Vector2(2.2f, 0.7f), 0.1f, 42f);
        CriarNuvem(nuvens, 1, new Vector3(34f, 3.42f, 6f), new Vector2(1.8f, 0.58f), 0.06f, 42f);
        CriarCamada("Montanhas_Distantes", serra, alvo, 0.12f, 2.65f, -0.85f, 3, new Color(0.34f, 0.49f, 0.5f));
    }

    static void CriarCeuUniforme(Transform alvo, Sprite branco)
    {
        CriarFaixaCeu("Ceu_Uniforme", branco, alvo, 0.95f, 8.4f, new Color(0.43f, 0.76f, 0.94f));
    }

    static void CriarFaixaCeu(string nome, Sprite sprite, Transform alvo, float y, float altura, Color cor)
    {
        GameObject go = new GameObject(nome);
        go.transform.position = new Vector3(0f, y, 8f);
        ParallaxLayer layer = go.AddComponent<ParallaxLayer>();
        layer.spriteDaCamada = sprite;
        layer.alvo = alvo;
        layer.velocidadeParallax = 0f;
        layer.altura = altura;
        layer.larguraTile = 24f;
        layer.quantidadeTiles = 5;
        layer.preservarProporcao = false;
        layer.corPlaceholder = cor;
        layer.sortingOrder = 0;
    }

    static void CriarNuvem(Sprite[] nuvens, int indice, Vector3 posicao, Vector2 tamanho, float velocidade, float larguraLoop)
    {
        if (nuvens == null || nuvens.Length == 0)
            return;

        Sprite nuvem = nuvens[Mathf.Abs(indice) % nuvens.Length];
        GameObject go = CriarSpriteGO("Nuvem_Solta", nuvem, null, posicao, tamanho, 2);
        MovimentoNuvens movimento = go.AddComponent<MovimentoNuvens>();
        movimento.velocidade = velocidade;
        movimento.larguraLoop = larguraLoop;
    }

    static GameObject CriarCamada(string nome, Sprite sprite, Transform alvo, float velocidade, float altura, float y, int ordem, Color cor)
    {
        GameObject go = new GameObject(nome);
        go.transform.position = new Vector3(0f, y, 8f - ordem);
        go.AddComponent<SpriteRenderer>();
        ParallaxLayer layer = go.AddComponent<ParallaxLayer>();
        layer.spriteDaCamada = sprite;
        layer.alvo = alvo;
        layer.velocidadeParallax = velocidade;
        layer.altura = altura;
        layer.larguraTile = 24f;
        layer.corPlaceholder = cor;
        layer.sortingOrder = ordem;
        return go;
    }

    static void CriarEstradaInfinita(Transform alvo, Sprite branco, Sprite barro)
    {
        CriarFaixaCeu("Subsolo_Barro", branco, alvo, -4.15f, 2.4f, new Color(0.28f, 0.19f, 0.1f));
        CriarCamada("Estrada_Infinita", barro, alvo, 0f, 1.75f, -2.6f, 5, Color.white);
    }

    static void CriarFarolMucuripe(Sprite farol)
    {
        CriarSpriteGO("Farol_Mucuripe", farol, null, new Vector3(32f, -0.7f, 0f), new Vector2(4.2f, 4.6f), 4);
    }

    static void CriarMoedas(Sprite moeda)
    {
        float[] xs = { 5f, 9f, 14f, 31f, 36f, 43f, 62f, 69f, 74f };
        foreach (float x in xs)
        {
            GameObject go = CriarSpriteGO("Moeda", moeda, null, new Vector3(x, -1f, 0f), new Vector2(0.45f, 0.45f), 11);
            CircleCollider2D col = go.AddComponent<CircleCollider2D>();
            col.isTrigger = true;
            go.AddComponent<Moeda>();
        }
    }

    static void CriarCidade(string nome, int indice, float x, bool ultima, Sprite monumento, Vector2 tamanhoMonumento, GerenciadorQuiz quiz)
    {
        CriarSpriteGO("Monumento_" + nome, monumento, null, new Vector3(x + 1.75f, -1.12f, 0f), tamanhoMonumento, 3);
        GameObject trigger = new GameObject("GatilhoCidade_" + nome);
        trigger.transform.position = new Vector3(x, -3.25f, 0f);
        BoxCollider2D col = trigger.AddComponent<BoxCollider2D>();
        col.isTrigger = true;
        col.size = new Vector2(1f, 5f);
        GatilhoCidade gatilho = trigger.AddComponent<GatilhoCidade>();
        gatilho.nomeCidade = nome;
        gatilho.indiceCidade = indice;
        gatilho.ultimaCidade = ultima;
        gatilho.gerenciadorQuiz = quiz;
    }

    static GameObject CriarCanvas()
    {
        GameObject canvasGO = new GameObject("Canvas_UI");
        Canvas canvas = canvasGO.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = canvasGO.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1280, 720);
        canvasGO.AddComponent<GraphicRaycaster>();
        return canvasGO;
    }

    static void CriarPainelQuiz(Transform canvas, GerenciadorQuiz quiz)
    {
        GameObject painel = CriarPainel(canvas, "Painel_Quiz", new Color(0.06f, 0.07f, 0.08f, 0.92f), new Vector2(0f, 0f), new Vector2(760f, 420f));
        TMProSubstituto titulo = CriarTexto(painel.transform, "Titulo_Cidade", new Vector2(0f, 160f), new Vector2(700f, 45f), 28, TextAnchor.MiddleCenter);
        TMProSubstituto pergunta = CriarTexto(painel.transform, "Pergunta", new Vector2(0f, 100f), new Vector2(700f, 70f), 22, TextAnchor.MiddleCenter);
        TMProSubstituto feedback = CriarTexto(painel.transform, "Feedback", new Vector2(0f, -165f), new Vector2(700f, 35f), 18, TextAnchor.MiddleCenter);
        TMProSubstituto[] opcoes = new TMProSubstituto[4];
        for (int i = 0; i < 4; i++)
            opcoes[i] = CriarTexto(painel.transform, "Opcao_" + (i + 1), new Vector2(0f, 35f - i * 45f), new Vector2(620f, 38f), 20, TextAnchor.MiddleLeft);

        quiz.painelQuiz = painel;
        quiz.tituloCidade = titulo;
        quiz.textoPergunta = pergunta;
        quiz.textoFeedback = feedback;
        quiz.textosOpcoes = opcoes;
        painel.SetActive(false);
    }

    static void CriarPainelFinal(Transform canvas, out GameObject painel, out TMProSubstituto textoFinal)
    {
        painel = CriarPainel(canvas, "Painel_Final", new Color(0.05f, 0.1f, 0.08f, 0.95f), new Vector2(0f, 0f), new Vector2(620f, 320f));
        textoFinal = CriarTexto(painel.transform, "Texto_Final", new Vector2(0f, 0f), new Vector2(560f, 250f), 28, TextAnchor.MiddleCenter);
        painel.SetActive(false);
    }

    static GameObject CriarPainel(Transform pai, string nome, Color cor, Vector2 posicao, Vector2 tamanho)
    {
        GameObject go = new GameObject(nome);
        go.transform.SetParent(pai, false);
        RectTransform rect = go.AddComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = posicao;
        rect.sizeDelta = tamanho;
        Image imagem = go.AddComponent<Image>();
        imagem.color = cor;
        return go;
    }

    static TMProSubstituto CriarTexto(Transform pai, string nome, Vector2 posicao, Vector2 tamanho, int fonte, TextAnchor alinhamento)
    {
        GameObject go = new GameObject(nome);
        go.transform.SetParent(pai, false);
        RectTransform rect = go.AddComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = new Vector2(nome.Contains("HUD") ? 0f : 0.5f, nome.Contains("HUD") ? 1f : 0.5f);
        rect.pivot = new Vector2(nome.Contains("HUD") ? 0f : 0.5f, nome.Contains("HUD") ? 1f : 0.5f);
        rect.anchoredPosition = posicao;
        rect.sizeDelta = tamanho;
        Text texto = go.AddComponent<Text>();
        texto.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (texto.font == null)
            texto.font = Font.CreateDynamicFontFromOSFont("Arial", fonte);
        texto.fontSize = fonte;
        texto.alignment = alinhamento;
        texto.color = Color.white;
        texto.horizontalOverflow = HorizontalWrapMode.Wrap;
        texto.verticalOverflow = VerticalWrapMode.Truncate;
        return go.AddComponent<TMProSubstituto>();
    }

    static GameObject CriarSpriteGO(string nome, Sprite sprite, Transform pai, Vector3 posicao, Vector2 tamanho, int ordem, bool esticarSprite = false)
    {
        GameObject go = new GameObject(nome);
        if (pai != null)
            go.transform.SetParent(pai, false);
        go.transform.position = posicao;
        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        if (esticarSprite)
        {
            sr.drawMode = SpriteDrawMode.Sliced;
            sr.size = tamanho;
        }
        else if (sprite != null)
        {
            Vector2 bounds = sprite.bounds.size;
            float escala = Mathf.Min(tamanho.x / bounds.x, tamanho.y / bounds.y);
            go.transform.localScale = new Vector3(escala, escala, 1f);
        }
        sr.sortingOrder = ordem;
        return go;
    }
}


