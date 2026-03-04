using Game.Interactables.Button;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

namespace Game.Visual.Button
{
    [RequireComponent(typeof(TextMeshProUGUI))]
    public class ButtonPressSourceIndicator : MonoBehaviour
    {
        private const string RAY_MESSAGE = "Press with Ray Interactor";
        private const string DIRECT_MESSAGE = "Press with Direct Interactor";
        private const string NEAR_MESSAGE = "Press with Near Interactor";
        private const string FAR_MESSAGE = "Press with Far Interactor";
        private const string UNKNOWN_MESSAGE = "Press with Unknown Near-Far Interactor";
        private const string RELEASED_MESSAGE = "Not pressing";

        // Ideally, this should be connected via dependency injection and an IInteractiveButton interface.
        // However, for a small test project, that would be excessive.
        [SerializeField]
        private InteractableButton _button;

        private TextMeshProUGUI _label;

        private void Awake()
        {
            _label = GetComponent<TextMeshProUGUI>();
        }

        private void Start()
        {
            ShowReleased();
        }

        private void OnEnable()
        {
            _button.OnPressEnter += ShowInteractor;
            _button.OnPressExit += ShowReleased;
        }

        private void OnDisable()
        {
            _button.OnPressEnter -= ShowInteractor;
            _button.OnPressExit -= ShowReleased;
        }

        private void ShowReleased()
        {
            _label.SetText(RELEASED_MESSAGE);
        }

        private void ShowInteractor(IXRSelectInteractor interactor)
        {
            if (interactor is XRRayInteractor)
            {
                _label.SetText(RAY_MESSAGE);
            }
            else if (interactor is XRDirectInteractor)
            {
                _label.SetText(DIRECT_MESSAGE);
            }
            else if (interactor is NearFarInteractor)
            {
                var nearFarInteractor = (NearFarInteractor)interactor;
                switch (nearFarInteractor.selectionRegion.Value)
                {
                    case NearFarInteractor.Region.Near:
                        _label.SetText(NEAR_MESSAGE);
                        break;
                    case NearFarInteractor.Region.Far:
                        _label.SetText(FAR_MESSAGE);
                        break;
                    default:
                        _label.SetText(UNKNOWN_MESSAGE);
                        break;
                }
            }
            else
            {
                _label.SetText($"Press with {interactor.ToString()} Interactor");
            }
        }
    }
}
