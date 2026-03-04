using System;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

namespace Game.Interactables.Button
{
    public interface IInteractiveButton
    {
        public event Action<IXRSelectInteractor> OnPressEnter;
        public event Action OnPressExit;
    }
}
