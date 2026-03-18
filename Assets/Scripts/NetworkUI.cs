using TMPro;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.UI;

public class NetworkUI : MonoBehaviour
{
    public Transform placar;    

    public Button host;
    public Button server;
    public Button client;
    private void Start()
    {
        host.onClick.AddListener( () => { NetworkManager.Singleton.StartHost(); });
        server.onClick.AddListener( () => { NetworkManager.Singleton.StartServer(); });
        client.onClick.AddListener( () => { NetworkManager.Singleton.StartClient(); });
    }

    public void AtualizarPontos()
    {
        var jogadores = NetworkManager.Singleton.ConnectedClients;

        foreach (var jogador in jogadores)
        {
            int pontos = jogador.Value.PlayerObject.transform.GetComponent<PlayerPontos>().pontos;

            GameObject texto = new GameObject("Pontuação");
            texto.AddComponent<TextMeshProUGUI>();
            texto.GetComponent<TextMeshProUGUI>().text = pontos.ToString();

            Instantiate(texto, placar);
        }
    }

}
