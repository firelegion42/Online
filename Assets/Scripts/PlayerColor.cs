using Fusion;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerColor : NetworkBehaviour
{
   [SerializeField] private MeshRenderer _meshRenderer;

    [SerializeField] private Material[] materials;

    
    public Color NetworkedColor { get; set; }




    private void Update()
    {
        if (HasStateAuthority == false)
            return;

        if (Keyboard.current.eKey.wasPressedThisFrame)
        {
            Debug.Log("E pressed, StateAuthority: " + HasStateAuthority);
            int random = Random.Range(0, materials.Length);
            NetworkedColor = materials[random].color;
        }



    }


    private void ColorChanged()
    {
        _meshRenderer.material.color = NetworkedColor;
    }


}
