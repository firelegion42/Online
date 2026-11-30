using UnityEngine;
using Fusion;

public class InitializeColor : NetworkBehaviour
{
    [SerializeField] private MeshRenderer _meshRenderer;

    [SerializeField] private Material[] materials;


    public override void Spawned()
    {
        _meshRenderer.material = materials[Object.StateAuthority.PlayerId - 1];
    }


}
