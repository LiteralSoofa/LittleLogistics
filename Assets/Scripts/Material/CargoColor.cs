using UnityEngine;

namespace Material
{
    public class CargoColor : MonoBehaviour
    {
        private static readonly int BaseColor = Shader.PropertyToID("_BaseColor");
    
        private static readonly Color[] CargoColors =
        {
            new Color(1f, 1f, 1f),
            new Color(.9f, 0.9f, 0.9f),
            new Color(0.86f, 0.68f, 0.55f),
            new Color(0.86f, 0.78f, 0.65f),
        
        };
    

        private Renderer rend;
        private MaterialPropertyBlock block;

        private void Awake()
        {
            rend = GetComponent<Renderer>();
            block = new MaterialPropertyBlock();

            ApplyRandomColor();
        }

        private void ApplyRandomColor()
        {
            rend.GetPropertyBlock(block);
            block.SetColor(BaseColor, CargoColors[Random.Range(0, CargoColors.Length)]);
            rend.SetPropertyBlock(block);
        }
    }
}