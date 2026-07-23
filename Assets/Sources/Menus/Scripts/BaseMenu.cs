// BaseMenu.cs

using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace Sources.Menus.Scripts
{
    public abstract class BaseMenu : MonoBehaviour, IMenu
    {
        [SerializeField] protected GameObject menuPanel;
        [SerializeField] protected RawImage bwOverlay;
        private RectTransform _overlayRT;
        private RectTransform _panelRT;
        protected bool IsActive;

        // Implementando métodos das interface IMenu explicitamente
        void IMenu.Show() => Show();
        void IMenu.Hide() => Hide();

        private void Awake()
        {
            _overlayRT = bwOverlay.GetComponent<RectTransform>();
            _panelRT = menuPanel.GetComponent<RectTransform>();
        }

        protected virtual void Show()
        {
            CentralizarPanel(_panelRT);
            ConfigurarPretoBrancoOverlay(_overlayRT);

            MenuState.IsAnyMenuOpen = true;
            
            IsActive = true;
            Time.timeScale = 0f;
            menuPanel.SetActive(true);
            StartCoroutine(CaptureBackground(bwOverlay));
        }

        protected virtual void Hide()
        {
            IsActive = false;
            Time.timeScale = 1f;
            menuPanel.SetActive(false);

            if (bwOverlay.texture != null)
            {
                Destroy(bwOverlay.texture); // clear old screenshot
                bwOverlay.texture = null;
            }

            bwOverlay.gameObject.SetActive(false);
        }

        private void ConfigurarPretoBrancoOverlay(RectTransform rt)
        {
            if (rt)
            {
                // 2) Force overlay to full screen and reset UVs
                rt.anchorMin = Vector2.zero;
                rt.anchorMax = Vector2.one;
                rt.anchoredPosition = Vector2.zero;
                rt.sizeDelta = Vector2.zero;
            }

            bwOverlay.uvRect = new Rect(0, 0, 1, 1);
        }

        private static void CentralizarPanel(RectTransform rt)
        {
            if(!rt)
                return;
            
            // 1) Reset panel position to center
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = Vector2.zero;
        }

        private static IEnumerator CaptureBackground(RawImage bwOverlay)
        {
            yield return new WaitForEndOfFrame();

            // take full‐res screenshot
            var tex = ScreenCapture.CaptureScreenshotAsTexture();
            bwOverlay.texture = tex;
            bwOverlay.gameObject.SetActive(true);
        }
    }
}