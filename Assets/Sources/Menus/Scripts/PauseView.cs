using UnityEngine;

namespace Sources.Menus.Scripts
{
    public class PauseView
    {
        private GameObject pauseMenuImg;
        private GameObject imagemAviso;

        public PauseView(GameObject pauseMenuImg, GameObject imagemAviso)
        {
            this.pauseMenuImg = pauseMenuImg;
            this.imagemAviso = imagemAviso;
        }

        public void MostrarPausa()
        {
            if (pauseMenuImg != null)
                pauseMenuImg.SetActive(true);
        }

        public void EsconderPausa()
        {
            if (pauseMenuImg != null)
                pauseMenuImg.SetActive(false);
            if (imagemAviso != null)
                imagemAviso.SetActive(false);
        }

        public void MostrarErro()
        {
            if (imagemAviso != null)
                imagemAviso.SetActive(true);
        }
    }
}
