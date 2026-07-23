// `Assets/Sources/Background/Scripts/ScrollingBackgroundView.cs`
namespace Sources.Background.Scripts
{
    using System.Linq;
    using UnityEngine;

    // Esta classe é a "Vista" do padrão MVC (Model-View-Controller).
    // A sua principal responsabilidade é mostrar visualmente os fundos no ecrã.
    //
    // O que faz:
    // - Guarda referências para os GameObjects dos fundos e os seus Renderers.
    // - Quando recebe novos backgrounds do controlador, atualiza as referências internas.
    // - Quando recebe offsets (posições) do modelo, aplica esses valores às texturas dos fundos para criar o efeito de scroll.
    //
    // Porque existe:
    // - Para separar a apresentação visual da lógica de cálculo dos offsets.
    // - Para que possas mudar a forma como os fundos são apresentados sem mexer na lógica do scroll.
    // - Para tornar o código mais limpo, modular e fácil de manter.
    public class ScrollingBackgroundView : MonoBehaviour
    {
        [SerializeField] private GameObject[] backgrounds;  // now private
        private Renderer[] renderers;

        private void Awake()
        {
            renderers = backgrounds.Select(b => b.GetComponent<Renderer>()).ToArray();
        }

        // Called by the controller to seed your definitions
        public void SetBackgrounds(GameObject[] newBackgrounds)
        {
            backgrounds = newBackgrounds;
            renderers = backgrounds.Select(b => b.GetComponent<Renderer>()).ToArray();
        }

        public void ApplyOffsets(float[] offsets)
        {
            for (int i = 0; i < renderers.Length; i++)
                renderers[i].material.SetTextureOffset("_MainTex", new Vector2(offsets[i], 0));
        }
    }
}