using System;
using UnityEngine;

namespace Sources.Menus.Scripts
{
    public class StartMenu : BaseMenu
    {
        public static event Action OnStartGame;

        void Start()
        {
            // Esta notação é usada pelo C# para explicitamente utilizar o método Show da Interface IMenu.
            // Apesar de feio e verboso, é necessário para evitar confusões com o método Show da classe BaseMenu.
            // Assim a única vez que o método Show do BaseMenu é utilizado é na declaração da implementação
            // da interface IMenu. Veja em: BaseMenu#IMenu.Show()
            ((IMenu)this).Show();
        }

        public void OnStartAction()
        {
            ((IMenu)this).Hide();
            OnStartGame?.Invoke();
        }

        void Update()
        {
            if (IsActive && Input.GetKeyDown(KeyCode.Return))
            {
                OnStartAction();
                MenuState.IsAnyMenuOpen = false;
            }
        }
    }
}