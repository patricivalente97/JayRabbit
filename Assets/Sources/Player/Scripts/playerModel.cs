/////////////////////////////////////////////////////////////////////////////////////////////////////////////
///////////////////////////////////////////PlayerModel.cs////////////////////////////////////////////////////
// Este ficheiro representa o "Model" no padrão MVC.
// É responsável por conter a lógica do movimento e do salto,
// ou seja, o comportamento do jogador, independentemente de como é controlado ou apresentado.
// Não herda de MonoBehaviour nem interage diretamente com o Unity.
// É utilizado pelo Controller para aplicar a lógica de jogo.
/////////////////////////////////////////////////////////////////////////////////////////////////////////////

using UnityEngine;

// Implementa a interface IPlayerModel para promover o baixo acoplamento com o Controller
namespace Sources.Player.Scripts
{
    public class PlayerModel : IPlayerModel
    {
        private float speed;       // Velocidade do salto (ou do movimento horizontal no futuro)
        private Rigidbody2D body;  // Referência ao Rigidbody do jogador

        private bool grounded;     // Estado que indica se o jogador está em contacto com o solo
        public bool Grounded => grounded; // Propriedade apenas de leitura, útil para consulta pela View se necessário

        // Eventos para a View subscrever e reagir às animações.
        public event System.Action OnJump;
        public event System.Action OnLand;

        // Construtor recebe a velocidade de salto e o corpo físico do jogador
        public PlayerModel(float speed, Rigidbody2D body)
        {
            this.speed = speed;
            this.body = body;
            grounded = false; 

        }

        // Aplica o movimento horizontal — atualmente desativado
        public void Move(float horizontalInput)
        {
            // Mantém o valor horizontal a 0 para que o jogador não se mova lateralmente
            body.linearVelocity = new Vector2(0, body.linearVelocity.y);
        }

        // Aplica a força de salto se o jogador estiver no chão
        public void Jump()
        {
            if (grounded)
            {
                body.linearVelocity = new Vector2(body.linearVelocity.x, speed);
                grounded = false;

                // Disparar evento para a View — animação de salto
                OnJump?.Invoke();
            }
        }

        // Atualiza o estado para "em chão" e dispara evento para animação de aterragem
        public void Land()
        {
            if (!grounded)
            {
                grounded = true;

                // Disparar evento para a View — animação de aterragem
                OnLand?.Invoke();
            }
        }
    }
}
