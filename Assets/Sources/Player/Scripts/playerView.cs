/////////////////////////////////////////////////////////////////////////////////////////////////////////////
///////////////////////////////////////////PlayerView.cs////////////////////////////////////////////////////
// Este ficheiro representa a "View" no padrão MVC.
// Trata apenas da apresentação visual do jogador — animações, orientação do sprite, etc.
// Não gere lógica nem interage com os inputs diretamente.
// A View reage a eventos do Model (como saltar ou aterrar) para atualizar a apresentação.
/////////////////////////////////////////////////////////////////////////////////////////////////////////////

using UnityEngine;

// A classe PlayerView agora herda de MonoBehaviour para funcionar como componente Unity.
// Também implementa a interface IPlayerView para que o Controller a use de forma abstrata.
namespace Sources.Player.Scripts
{
    public class PlayerView : MonoBehaviour, IPlayerView
    {
        private Animator animator;

        // Método de inicialização automático do Unity — substitui o uso de construtor.
        // Obtém a referência ao Animator do mesmo GameObject.
        private void Awake()
        {
            animator = GetComponent<Animator>();
        }

        // Evento disparado pelo Model para animar o salto
        public void TriggerJumpAnimation()
        {
            animator.SetTrigger("jump");
        }

        // Evento disparado pelo Model para atualizar o estado de grounded (ao aterrar)
        public void TriggerLandAnimation()
        {
            animator.SetBool("grounded", true);
        }
    }
}
