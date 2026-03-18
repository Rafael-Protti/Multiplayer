using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMove : NetworkBehaviour
{
    public float velocidade = 5;

    private void Update()
    {
        if(IsOwner == false) return;

        Vector2 direcao = InputSystem.actions.FindAction("Move").ReadValue<Vector2>();

        Vector3 movimento = new Vector3(direcao.x, 0, direcao.y);

        transform.position += movimento * velocidade * Time.deltaTime;
    }
}
