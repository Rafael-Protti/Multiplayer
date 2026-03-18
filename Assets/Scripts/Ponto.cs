using Unity.Netcode;
using UnityEngine;

public class Ponto : NetworkBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        if (!IsServer) return;

        if (other.CompareTag("Player"))
        {
            other.transform.GetComponent<PlayerPontos>().AddPontos();
            transform.GetComponent<NetworkObject>().Despawn();

            GameObject.Find("NetworkinManager").transform.GetComponent<NetworkUI>().AtualizarPontos();
        }
    }
}
