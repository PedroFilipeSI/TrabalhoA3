using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class BallThrow : MonoBehaviour
{
    [Header("Forca do Arremesso")]
    public float forcaFrente = 8f;
    public float forcaMinimaCima = 3f;
    public float forcaMaximaCima = 10f;
    public float velocidadeOscilacao = 2f;

    [Header("Alvo do Arremesso")]
    public Transform alvoCesta;

    [Header("Trajetoria Pontilhada")]
    public int quantidadePontos = 35;
    public float intervaloPontos = 0.08f;
    public float tamanhoPonto = 0.06f;

    [Header("Reset Automatico")]
    public float tempoParaVoltar = 2.5f;

    private Rigidbody rb;
    private bool arremessada = false;
    private float tempoLiberarClique = 0f;

    private Vector3 posicaoInicial;
    private Quaternion rotacaoInicial;
    private float forcaCimaAtual;

    private Transform[] pontos;
    private Material materialPontos;
    private GameObject grupoPontos;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        posicaoInicial = transform.position;
        rotacaoInicial = transform.rotation;

        PrepararBola();
        CriarPontos();
    }

    void Update()
    {
        if (GameManager.instance == null || !GameManager.instance.jogoAtivo)
        {
            MostrarPontos(false);
            return;
        }

        if (!arremessada)
        {
            MostrarPontos(true);

            float oscilacao = (Mathf.Sin(Time.time * velocidadeOscilacao) + 1f) / 2f;
            forcaCimaAtual = Mathf.Lerp(forcaMinimaCima, forcaMaximaCima, oscilacao);

            AtualizarTrajetoria();

            if (Time.time >= tempoLiberarClique && Input.GetMouseButtonDown(0))
            {
                Arremessar();
            }
        }

        if (Input.GetKeyDown(KeyCode.R))
        {
            CancelInvoke(nameof(ReiniciarBola));
            ReiniciarBola();
        }
    }

    void PrepararBola()
    {
        rb.isKinematic = true;
        rb.useGravity = false;
    }

    void CriarPontos()
    {
        quantidadePontos = Mathf.Max(2, quantidadePontos);
        pontos = new Transform[quantidadePontos];

        Shader shaderPontos = Shader.Find("Universal Render Pipeline/Unlit");
        if (shaderPontos == null)
        {
            Debug.LogError("Shader URP/Unlit nao encontrado!");
            return;
        }

        materialPontos = new Material(shaderPontos);
        materialPontos.color = Color.white;

        grupoPontos = new GameObject("PontosTrajetoria");

        for (int i = 0; i < quantidadePontos; i++)
        {
            GameObject ponto = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            ponto.name = "Ponto_" + i;
            ponto.transform.SetParent(grupoPontos.transform);
            ponto.transform.localScale = Vector3.one * tamanhoPonto;

            Collider colisor = ponto.GetComponent<Collider>();
            if (colisor != null) Destroy(colisor);

            Renderer renderizador = ponto.GetComponent<Renderer>();
            renderizador.sharedMaterial = materialPontos;

            pontos[i] = ponto.transform;
        }
    }

    Vector3 CalcularImpulso()
    {
        Vector3 direcaoHorizontal = Vector3.forward;

        if (alvoCesta != null)
        {
            direcaoHorizontal = alvoCesta.position - posicaoInicial;
            direcaoHorizontal.y = 0f;

            if (direcaoHorizontal.sqrMagnitude > 0.0001f)
                direcaoHorizontal.Normalize();
            else
                direcaoHorizontal = Vector3.forward;
        }

        return direcaoHorizontal * forcaFrente + Vector3.up * forcaCimaAtual;
    }

    void AtualizarTrajetoria()
    {
        if (pontos == null || rb == null) return;

        Vector3 impulso = CalcularImpulso();
        Vector3 velocidadeInicial = impulso / rb.mass;

        for (int i = 0; i < pontos.Length; i++)
        {
            if (pontos[i] == null) continue;

            float tempo = i * intervaloPontos;
            Vector3 posicao = posicaoInicial + velocidadeInicial * tempo + 0.5f * Physics.gravity * tempo * tempo;
            pontos[i].position = posicao;
        }
    }

    void Arremessar()
    {
        if (alvoCesta == null)
        {
            Debug.LogWarning("Configure o Alvo Cesta no Inspector!");
            return;
        }

        arremessada = true;
        Vector3 impulso = CalcularImpulso();

        rb.isKinematic = false;
        rb.useGravity = true;
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        rb.AddForce(impulso, ForceMode.Impulse);

        MostrarPontos(false);
        Invoke(nameof(ReiniciarBola), tempoParaVoltar);
    }

    void MostrarPontos(bool mostrar)
    {
        if (pontos == null) return;

        foreach (Transform ponto in pontos)
        {
            if (ponto != null) ponto.gameObject.SetActive(mostrar);
        }
    }

    public void ReiniciarBola()
    {
        CancelInvoke(nameof(ReiniciarBola));

        if (!rb.isKinematic)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }

        rb.isKinematic = true;
        rb.useGravity = false;

        transform.position = posicaoInicial;
        transform.rotation = rotacaoInicial;

        arremessada = false;
        tempoLiberarClique = Time.time + 0.2f;
        MostrarPontos(true);
    }

    void OnDestroy()
    {
        if (grupoPontos != null) Destroy(grupoPontos);
        if (materialPontos != null) Destroy(materialPontos);
    }
}