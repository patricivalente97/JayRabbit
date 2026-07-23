/////////////////////////////////////////////////////////////////////////////////////////////////////////////
// IPlayerModel.cs
// Define o contrato público que o Controller pode utilizar sem depender da implementação concreta.
//
// Métodos:
// - Move: aplica movimento horizontal.
// - Jump: executa o salto se estiver no chão.
// - Land: atualiza o estado para "em solo".
//
// Eventos:
// - OnJump: para sinalizar que o jogador saltou.
// - OnLand: para sinalizar que o jogador aterrou.
/////////////////////////////////////////////////////////////////////////////////////////////////////////////

namespace Sources.Player.Scripts
{
    public interface IPlayerModel
    {
        bool Grounded { get; } // Apenas leitura externa — útil para debugging ou View.

        void Move(float horizontalInput);
        void Jump();
        void Land();

        event System.Action OnJump;
        event System.Action OnLand;
    }
}
