using System.Collections;
using Unity.Netcode;
using UnityEngine;

public class Spawner : NetworkBehaviour
{
    public Transform prefabMoeda;

    public override void OnNetworkSpawn()
    {
        if (!IsServer) return;
        StartCoroutine(SpawnarPonto());
    }

    public IEnumerator SpawnarPonto()
    {
        if (!IsServer) yield break;

        while (true)
        {
            yield return new WaitForSeconds(1);

            Transform ponto = Instantiate(prefabMoeda);
            ponto.transform.position = new Vector3(Random.Range(-5f, 5f), 0.5f, Random.Range(-5f, 5f));
            ponto.transform.GetComponent<NetworkObject>().Spawn();
        }
    }
}
