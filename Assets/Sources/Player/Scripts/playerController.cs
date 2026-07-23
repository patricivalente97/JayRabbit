/////////////////////////////////////////////////////////////////////////////////////////////////////////////
///////////////////////////////////////////PlayerController.cs///////////////////////////////////////////////
// Este ficheiro representa o "Controller" no padrão MVC.
// É o único módulo que herda de MonoBehaviour e, por isso, é anexado ao GameObject no Unity.
// A sua função é :
// ----Captar os inputs do jogador (como teclas premidas)
// ----Detetar colisões e delegar para o Modelo (movimento e salto)
/////////////////////////////////////////////////////////////////////////////////////////////////////////////

using UnityEngine;

namespace Sources.Player.Scripts
{
    public class PlayerController : MonoBehaviour
    {
        [SerializeField] private float speed; // Velocidade do salto (ou do movimento, se ativado futuramente)

        private IPlayerModel model; // Usa a interface para reduzir acoplamento
        private IPlayerView view;   // Usa a interface em vez da classe concreta

        private Rigidbody2D body;

        private void Awake()
        {
            // Referência ao Rigidbody2D para passar ao modelo
            body = GetComponent<Rigidbody2D>();

            // Instancia o modelo com a lógica de salto e estado grounded
            model = new PlayerModel(speed, body);

            // Obtém a View que está anexada ao mesmo GameObject (deve implementar IPlayerView)
            view = GetComponent<IPlayerView>();

            // Subscrição da View aos eventos do Modelo (padrão Observer)
            model.OnJump += view.TriggerJumpAnimation;
            model.OnLand += view.TriggerLandAnimation; // Evento adicional: aterragem
        }

        private void Update()
        {
            try
            {
                // Captura o input horizontal do jogador (teclas A/D ou setas) e envia para o Model processar o movimento
                float horizontalInput = Input.GetAxis("Horizontal");
                model.Move(horizontalInput);

                // Se o jogador pressionar a tecla Espaço, o Model executa o salto
                if (Input.GetKeyDown(KeyCode.Space))
                {
                    model.Jump();
                }
            }
            catch (System.Exception ex)
            {
                // Se ocorrer algum erro durante o processamento, regista o erro na consola
                Debug.LogError($"Erro durante a execução do jogador: {ex.Message}");
            }
        }

        private void OnCollisionEnter2D(Collision2D collision)
        {
            // Quando o jogador colide com o chão, o Model atualiza o estado e dispara o evento
            if (collision.gameObject.CompareTag("Ground"))
            {
                model.Land();
            }
        }
    }
}
