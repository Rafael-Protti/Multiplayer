using Unity.Netcode.Components;
using UnityEngine;

public class ClientNetworkTransformP : NetworkTransform
{
    protected override bool OnIsServerAuthoritative()
    {
        return false;
    }
}
