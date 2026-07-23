/////////////////////////////////////////////////////////////////////////////////////////////////////////////
// IPlayerView.cs
// Define o contrato público que o Controller pode utilizar para acionar animações,
// sem conhecer os detalhes de implementação da View.
//
// Métodos:
// - TriggerJumpAnimation: animação de salto.
// - TriggerLandAnimation: animação de aterragem.
/////////////////////////////////////////////////////////////////////////////////////////////////////////////

namespace Sources.Player.Scripts
{
    public interface IPlayerView
    {
        // Método chamado quando o jogador salta — animação associada
        void TriggerJumpAnimation();

        // Método chamado quando o jogador aterra — animação associada
        void TriggerLandAnimation();
    }
}
