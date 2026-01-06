using System;
using System.Linq;

using UnityEngine;

using Lucerna.Common.Singletons;
using System.Collections;
using UnityEngine.EventSystems;

namespace Lucerna.Managers
{
    public class MenuManager : Singleton<MenuManager>
    {
        // VARIABLES
        [Header("Menus")]
        [SerializeField] private Animator[] menus;

        [Space(10)]
        public GameObject BattleChoiceMenu;

        [Header("Audio")]
        [SerializeField] private AudioSource changeMenuAudioSource;

        private Animator currentMenu;
        private Animator previousMenu;
        private Animator previousShownMenu;

        public string CurrentMenuName => currentMenu == null ? "" : currentMenu.name;
        public string LastMenuName => previousShownMenu == null ? "" : previousShownMenu.name;

        public event EventHandler<string> OnMenuChanged;

        // EXECUTION FUNCTIONS
        private IEnumerator Start() 
        {
            yield return new WaitUntil(() => EventSystem.current != null && EventSystem.current.didStart);
            FocusMenu(menus[0].name);
        }

        // METHODS
        public void FocusMenu(string menuName)
        {
            Animator foundMenu = GetMenu(menuName);

            if (currentMenu != null)
            {
                previousShownMenu = currentMenu;
            }

            currentMenu = foundMenu;
            OnMenuChanged?.Invoke(this, menuName);
        }

        public void ShowMenu(string menuName, bool instant = false)
        {
            Animator foundMenu = GetMenu(menuName);

            foundMenu.gameObject.SetActive(true);

            if (instant)
            {
                foundMenu.Play("Idle");
            }
            else
            {
                foundMenu.Play("OnEnter");
            }

            if (!changeMenuAudioSource.isPlaying)
            {
                changeMenuAudioSource.Play();
            }
        }

        public void ShowLastMenu()
        {
            ShowMenu(previousShownMenu.name);
        }

        public void HideMenu(string menuName, bool instant = false)
        {
            Animator foundMenu = GetMenu(menuName);

            if (instant)
            {
                foundMenu.gameObject.SetActive(false);
            }
            else
            {
                if (foundMenu.gameObject.activeInHierarchy)
                {
                    foundMenu.Play("OnExit");
                }
            }

            if (!changeMenuAudioSource.isPlaying)
            {
                changeMenuAudioSource.Play();
            }
        }

        public void HideMenu(string menuName)
        {
            HideMenu(menuName, false);
        }

        public void HideAllMenus()
        {
            foreach (var menu in menus)
            {
                HideMenu(menu.name);
            }
        }

        public void ChangeToMenu(Animator menu)
        {
            if (currentMenu != null)
            {
                previousMenu = currentMenu;
                currentMenu.Play("OnExit");
            }

            if (menu == null)
                return;
            
            currentMenu = menu;
            currentMenu.gameObject.SetActive(true);
            currentMenu.Play("OnEnter");

            OnMenuChanged?.Invoke(this, menu.name);
        }

        public void ChangeToMenu(string menuName)
        {
            var targetMenu = GetMenu(menuName);

            if (currentMenu != null)
            {
                if (targetMenu == currentMenu)
                {
                    return;
                }

                previousMenu = currentMenu;
                currentMenu.Play("OnExit");
            }

            if (string.IsNullOrEmpty(menuName))
                return;
            
            currentMenu = targetMenu;
            currentMenu.gameObject.SetActive(true);
            currentMenu.Play("OnEnter");

            OnMenuChanged?.Invoke(this, menuName);
        }

        public void ChangeToPreviousMenu()
        {
            ChangeToMenu(previousMenu);
        }

        private Animator GetMenu(string menuName)
        {
            return menus.Where(menu => menu.gameObject.name == menuName).FirstOrDefault();
        }

        public bool MenuIsBeingShown(string menuName)
        {
            return GetMenu(menuName).gameObject.activeSelf;
        }
    }
}
