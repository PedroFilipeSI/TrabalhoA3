using UnityEngine;
using UnityEngine.UI;
using TMPro;
using LootLocker.Requests;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    [Header("Configuracao LootLocker")]
    public string apiKey = "dev_190c49ac1ffd4e19b46de61a5f9bba0e";
    public string leaderboardKey = "ranking_basquete";
    public string domainKey = "";

    [Header("Paineis da UI")]
    public GameObject painelInicio;
    public GameObject painelJogo;
    public GameObject painelGameOver;

    [Header("Elementos Tela Inicio")]
    public TMP_Text txtRegras;
    public TMP_InputField inputNome;
    public Button btnJogar;

    [Header("Elementos Tela Jogo")]
    public TMP_Text txtTempo;
    public TMP_Text txtPontos;

    [Header("Elementos Tela Game Over")]
    public TMP_Text txtRanking;
    public Button btnReiniciar;

    [Header("Configuracao da Partida")]
    public float tempoPartida = 60f;
    public int pontosParaVitoria = 21;
    public BallThrow bolaScript;

    [HideInInspector]
    public bool jogoAtivo = false;

    private float tempoRestante;
    private int pontos = 0;
    private string nomeJogador = "Jogador";

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        LootLockerSDKManager.Init(apiKey, "1.0.0", domainKey);

        if (txtRegras != null)
        {
            txtRegras.text =
                "<b>DESAFIO DE BASQUETE</b>\n\n" +
                "Meta: Faça <b>mais de 20 pontos</b> em 60s para vencer!\n" +
                "Cada cesta vale <b>2 pontos</b>.\n" +
                "Clique na tela no ponto certo da mira para arremessar.";
        }

        painelInicio.SetActive(true);
        painelJogo.SetActive(false);
        painelGameOver.SetActive(false);

        btnJogar.onClick.RemoveAllListeners();
        btnJogar.onClick.AddListener(ClicarJogar);

        btnReiniciar.onClick.RemoveAllListeners();
        btnReiniciar.onClick.AddListener(ReiniciarPartida);
    }

    void Update()
    {
        if (!jogoAtivo) return;

        tempoRestante -= Time.deltaTime;
        if (tempoRestante < 0f) tempoRestante = 0f;

        txtTempo.text = "Tempo: " + Mathf.CeilToInt(tempoRestante).ToString() + "s";

        if (tempoRestante <= 0f)
        {
            FinalizarPartida();
        }
    }

    public void ClicarJogar()
    {
        nomeJogador = string.IsNullOrWhiteSpace(inputNome.text)
            ? "Jogador_" + Random.Range(100, 999)
            : inputNome.text.Trim();

        btnJogar.interactable = false;

        LootLockerSDKManager.StartGuestSession((response) =>
        {
            btnJogar.interactable = true;

            if (!response.success)
            {
                Debug.LogWarning("Falha ao conectar LootLocker, iniciando offline: " + response.errorData?.message);
                IniciarPartida();
                return;
            }

            LootLockerSDKManager.SetPlayerName(nomeJogador, (nameResponse) =>
            {
                IniciarPartida();
            });
        });
    }

    void IniciarPartida()
    {
        pontos = 0;
        tempoRestante = tempoPartida;
        jogoAtivo = true;

        txtPontos.text = "Pontos: 0 / Meta: >20";
        txtTempo.text = "Tempo: " + Mathf.CeilToInt(tempoRestante) + "s";

        painelInicio.SetActive(false);
        painelJogo.SetActive(true);
        painelGameOver.SetActive(false);

        if (bolaScript != null)
        {
            bolaScript.ReiniciarBola();
        }
    }

    public void AdicionarPontos(int valor)
    {
        if (!jogoAtivo) return;

        pontos += valor;
        txtPontos.text = "Pontos: " + pontos + " / Meta: >20";
    }

    string ObterCabecalhoResultado()
    {
        bool venceu = pontos >= pontosParaVitoria; // > 20 pontos (22, 24, etc.)

        if (venceu)
        {
            return "<color=#4ADE80><b>VITORIA!</b></color>\n" +
                   "Voce superou a meta de 20 pontos!\n" +
                   "Pontuacao final: <b>" + pontos + " pts</b>\n\n";
        }
        else
        {
            return "<color=#F87171><b>DERROTA!</b></color>\n" +
                   "Voce precisava de mais de 20 pontos para vencer.\n" +
                   "Pontuacao final: <b>" + pontos + " pts</b>\n\n";
        }
    }

    void FinalizarPartida()
    {
        jogoAtivo = false;

        painelInicio.SetActive(false);
        painelJogo.SetActive(false);
        painelGameOver.SetActive(true);

        string cabecalho = ObterCabecalhoResultado();
        txtRanking.text = cabecalho + "Enviando placar para o ranking global...";

        LootLockerSDKManager.SubmitScore("", pontos, leaderboardKey, (response) =>
        {
            if (!response.success)
            {
                txtRanking.text = cabecalho + "Erro ao enviar placar:\n" + response.errorData?.message;
                return;
            }

            CarregarRanking(cabecalho);
        });
    }

    void CarregarRanking(string cabecalho)
    {
        LootLockerSDKManager.GetScoreList(leaderboardKey, 10, 0, (response) =>
        {
            if (!response.success)
            {
                txtRanking.text = cabecalho + "Nao foi possivel carregar o ranking.";
                return;
            }

            string texto = cabecalho + "<b>--- TOP 10 GLOBAL ---</b>\n";
            LootLockerLeaderboardMember[] membros = response.items;

            if (membros != null && membros.Length > 0)
            {
                for (int i = 0; i < membros.Length; i++)
                {
                    string nome = string.IsNullOrEmpty(membros[i].player.name)
                        ? "Jogador #" + membros[i].player.id
                        : membros[i].player.name;

                    texto += (i + 1) + ". " + nome + " - " + membros[i].score + " pts\n";
                }
            }
            else
            {
                texto += "Nenhum recorde registrado ainda.";
            }

            txtRanking.text = texto;
        });
    }

    public void ReiniciarPartida()
    {
        IniciarPartida();
    }
}