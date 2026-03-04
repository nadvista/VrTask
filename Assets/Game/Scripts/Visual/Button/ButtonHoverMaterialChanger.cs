using System;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

namespace Game.Visual.Button
{
    public class ButtonHoverMaterialChanger : MonoBehaviour
    {
        [SerializeField]
        private XRBaseInteractable interactable;

        [SerializeField]
        private MeshRenderer targetRenderer;

        [SerializeField]
        private Material hoverMaterial;

        private Material _baseMaterial;

        private void Awake()
        {
            _baseMaterial = targetRenderer.material;
        }

        private void OnEnable()
        {
            interactable.hoverEntered.AddListener(OnHoverEnter);
            interactable.hoverExited.AddListener(OnHoverExit);

            Refresh();
        }

        private void OnDisable()
        {
            interactable.hoverEntered.RemoveListener(OnHoverEnter);
            interactable.hoverExited.RemoveListener(OnHoverExit);
        }

        private void OnHoverEnter(HoverEnterEventArgs arg0)
        {
            SetHovered();
        }

        private void OnHoverExit(HoverExitEventArgs arg0)
        {
            UnsetHovered();
        }

        private void Refresh()
        {
            if (interactable.isHovered)
                SetHovered();
            else
                UnsetHovered();

        }

        private void SetHovered()
        {
            targetRenderer.material = hoverMaterial;
        }

        private void UnsetHovered()
        {
            targetRenderer.material = _baseMaterial;
        }
    }
}
