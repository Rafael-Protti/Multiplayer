using UnityEngine;

public class PlayerPontos : MonoBehaviour
{
    public int pontos = 0;

    public void AddPontos(int valor = 1)
    {
        pontos += valor;
    }
}