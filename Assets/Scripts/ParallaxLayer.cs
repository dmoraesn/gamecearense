using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class ParallaxLayer : MonoBehaviour
{
    [Header("Sprite trocavel pelo Inspector")]
    public Sprite spriteDaCamada;
    public Color corPlaceholder = Color.white;

    [Header("Parallax")]
    [Range(0f, 1f)] public float velocidadeParallax = 0.3f;
    public Transform alvo;
    public float larguraTile = 24f;
    public float altura = 6f;
    public int quantidadeTiles = 5;
    public bool preservarProporcao = true;
    public int sortingOrder;

    SpriteRenderer[] renderizadores;
    float origemX;

    void Awake()
    {
        origemX = transform.position.x;
        PrepararTiles();
    }

    void LateUpdate()
    {
        if (alvo == null)
            return;

        float xBase = origemX + alvo.position.x * velocidadeParallax;
        float centro = Mathf.Floor((alvo.position.x - xBase) / larguraTile) * larguraTile;
        transform.position = new Vector3(xBase + centro, transform.position.y, transform.position.z);
    }

    public void AplicarSprite(Sprite novoSprite)
    {
        spriteDaCamada = novoSprite;
        PrepararTiles();
    }

    void PrepararTiles()
    {
        AtualizarLarguraTile();

        if (renderizadores == null || renderizadores.Length != quantidadeTiles)
        {
            foreach (Transform filho in transform)
                DestroyImmediate(filho.gameObject);

            renderizadores = new SpriteRenderer[quantidadeTiles];
            for (int i = 0; i < quantidadeTiles; i++)
            {
                GameObject tile = new GameObject("Tile " + i);
                tile.transform.SetParent(transform);
                renderizadores[i] = tile.AddComponent<SpriteRenderer>();
            }
        }

        for (int i = 0; i < renderizadores.Length; i++)
        {
            SpriteRenderer renderizador = renderizadores[i];
            renderizador.transform.localPosition = new Vector3((i - quantidadeTiles / 2) * larguraTile, 0f, 0f);
            renderizador.sprite = spriteDaCamada;
            renderizador.color = corPlaceholder;
            renderizador.sortingOrder = sortingOrder;

            if (preservarProporcao && spriteDaCamada != null)
            {
                renderizador.drawMode = SpriteDrawMode.Simple;
                Vector2 tamanhoSprite = spriteDaCamada.bounds.size;
                float escala = altura / Mathf.Max(0.01f, tamanhoSprite.y);
                renderizador.transform.localScale = new Vector3(escala, escala, 1f);
            }
            else
            {
                renderizador.drawMode = SpriteDrawMode.Sliced;
                renderizador.size = new Vector2(larguraTile, altura);
                renderizador.transform.localScale = Vector3.one;
            }
        }
    }

    void AtualizarLarguraTile()
    {
        if (!preservarProporcao || spriteDaCamada == null)
            return;

        Vector2 tamanhoSprite = spriteDaCamada.bounds.size;
        float escala = altura / Mathf.Max(0.01f, tamanhoSprite.y);
        larguraTile = tamanhoSprite.x * escala;
    }
}
