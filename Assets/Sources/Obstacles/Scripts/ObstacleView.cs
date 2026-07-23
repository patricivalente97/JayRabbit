using UnityEngine;

namespace Sources.Obstacles.Scripts
{
    [RequireComponent(typeof(Transform))]
    public class ObstacleView : MonoBehaviour
    {
        // Chamado pelo controller sempre que a posição do modelo muda.
        public void UpdatePosition(Vector3 newPosition)
        {
            transform.position = newPosition;
        }
    
        // Mostrar aviso/erro na consola 
        public void MostrarErro(string mensagem)
        {
            Debug.LogWarning($"[ObstacleView] Aviso: {mensagem}");
        }
    }
}