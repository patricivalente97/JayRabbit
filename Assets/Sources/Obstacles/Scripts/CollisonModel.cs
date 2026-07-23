using UnityEngine;

namespace Sources.Obstacles.Scripts
{
    /// Modelo do coelho: armazena dados de recuo, tempo de piscagem e estado de “perdeu”.
    public class CoelhoModel : MonoBehaviour
    {
        [Tooltip("Força com que o coelho recua ao colidir.")]
        public float recuoForca = 2f;
    
        [Tooltip("Tempo, em segundos, de cada piscada durante o efeito de dano.")]
        public float tempoPiscar = 0.1f;
    
        [Tooltip("Número de vezes que o sprite pisca antes de mostrar Game Over.")]
        public int numPiscadas = 5;

        /// Indica se o coelho já perdeu (colidiu com um obstáculo).
        public bool Perdeu { get; private set; } = false;

        /// Marca o coelho como tendo perdido, bloqueando novas colisões.
        public void MarcarComoPerdido()
        {
            Perdeu = true;
        }

        /// Reinicia o estado de “perdeu” para permitir um novo jogo.
        public void ReiniciarEstado()
        {
            Perdeu = false;
        }
    }
}