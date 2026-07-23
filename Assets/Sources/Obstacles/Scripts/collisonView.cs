using System.Collections;
using UnityEngine;

namespace Sources.Obstacles.Scripts
{
    /// View do coelho: trata da renderização, do feedback visual (piscada) e do menu de Game Over.
    [RequireComponent(typeof(SpriteRenderer), typeof(Rigidbody2D), typeof(CoelhoModel))]
    public class CoelhoView : MonoBehaviour
    {
        SpriteRenderer _spriteRenderer;
        Rigidbody2D    _rb;
        CoelhoModel    _model;
    
        void Awake()
        {
            // Obter referências aos componentes necessários
            _spriteRenderer = GetComponent<SpriteRenderer>();
            _rb = GetComponent<Rigidbody2D>();
            _model = GetComponent<CoelhoModel>();
        }

        /// Aplica um empurrão para trás usando o Rigidbody2D.
        public void Recuar()
        {
            _rb.linearVelocity = new Vector2(-_model.recuoForca, _rb.linearVelocity.y);
        }

        /// faz o sprite piscar e, no fim, pausa o jogo e mostra o menu de Game Over.
        public IEnumerator Piscar()
        {
            // Efeito de piscagem
            for (int i = 0; i < _model.numPiscadas; i++)
            {
                _spriteRenderer.enabled = !_spriteRenderer.enabled;
                yield return new WaitForSeconds(_model.tempoPiscar);
            }

            // Assegura que o sprite fica visível após as piscadas
            _spriteRenderer.enabled = true;
        
            // Pequena espera antes de acionar o Game Over
            yield return new WaitForSeconds(0.2f);
        }
    

    }
}