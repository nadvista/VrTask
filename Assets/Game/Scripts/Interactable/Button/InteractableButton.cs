using DG.Tweening;
using System;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

namespace Game.Interactables.Button
{
    public class InteractableButton : MonoBehaviour, IInteractiveButton
    {
        public event Action<IXRSelectInteractor> OnPressEnter;
        public event Action OnPressExit;

        [SerializeField]
        private XRBaseInteractable interactable;

        [SerializeField]
        private Transform targetPoint;

        [Range(0.1f, 1.0f)]
        [SerializeField]
        private float pressStartThreshold = 0.8f;

        [Range(0.1f, 1.0f)]
        [SerializeField]
        private float pressEndThreshold = 0.7f;

        [Min(0.01f)]
        [SerializeField]
        private float returnSpeedUPS;

        private Vector3 _basePosition;
        private Vector3 _targetPosition => targetPoint.position;

        private bool _isTracking;
        private bool _isPressStarted;

        private Transform _attachTransform;
        private Vector3 _attachOffset;

        private Tween _returnTween;
        private IXRSelectInteractor _pressingInteractor;

        private void Awake()
        {
            ValidateParams();

            _basePosition = interactable.transform.position;
        }

        private void OnEnable()
        {
            interactable.selectEntered.AddListener(OnSelectEnter);
            interactable.selectExited.AddListener(OnSelectExit);

            StopTracking();
        }
        private void OnDisable()
        {
            interactable.selectEntered.RemoveListener(OnSelectEnter);
            interactable.selectExited.RemoveListener(OnSelectExit);
        }

        private void OnValidate()
        {
            ValidateParams();
        }

        private void Update()
        {
            if (_isTracking == false)
                return;

            var grabPosition = EvaluateAndProjectGrabPosition(out var pressPc);

            interactable.transform.position = grabPosition;
            UpdatePressState(pressPc);
        }

        private void OnSelectExit(SelectExitEventArgs arg0)
        {
            StopTracking();
        }
        private void OnSelectEnter(SelectEnterEventArgs arg0)
        {
            StartTracking(arg0.interactorObject);
        }

        private void StartTracking(IXRSelectInteractor interactor)
        {
            StopReturning();

            _attachTransform = interactor.GetAttachTransform(interactable);
            _attachOffset = interactable.transform.position - _attachTransform.position;
            _pressingInteractor = interactor;

            _isTracking = true;
        }
        private void StopTracking()
        {
            StartReturning();

            _isTracking = false;
            _attachTransform = null;
            _pressingInteractor = null;
        }

        private void StartReturning()
        {
            StopReturning();

            var position = interactable.transform.position;
            var distanceToStart = Vector3.Distance(position, _basePosition);

            var moveTime = distanceToStart / returnSpeedUPS;
            _returnTween = interactable.transform.DOMove(_basePosition, moveTime);

            OnPressExit?.Invoke();
        }
        private void StopReturning()
        {
            _returnTween?.Kill();
        }

        private Vector3 EvaluateAndProjectGrabPosition(out float pressPc)
        {
            var attachPosition = _attachTransform.position + _attachOffset;

            var startToAttachOffset = attachPosition - _basePosition;
            var startToTargetOffset = _targetPosition - _basePosition;

            var startToTargetDistance = startToTargetOffset.magnitude;

            if(startToTargetDistance <= Mathf.Epsilon)
            {
                pressPc = 0f;

                return _basePosition;
            }

            var startToTargetDirection = startToTargetOffset / startToTargetDistance;

            var projectionLength = Vector3.Dot(startToAttachOffset, startToTargetDirection);
            projectionLength = Mathf.Clamp(projectionLength, 0f, startToTargetDistance);

            var grabPosition = _basePosition + startToTargetDirection * projectionLength;

            pressPc = projectionLength / startToTargetDistance;

            return grabPosition;
        }

        private void UpdatePressState(float pressPc)
        {
            var isOverPressStartThreshold = pressPc > pressStartThreshold;
            var isOverPressEndThreshold = pressPc < pressEndThreshold;
            if (isOverPressStartThreshold && _isPressStarted == false)
            {
                _isPressStarted = true;
                OnPressEnter?.Invoke(_pressingInteractor);
            }
            else if (isOverPressEndThreshold && _isPressStarted)
            {
                _isPressStarted = false;
                OnPressExit?.Invoke();
            }
        }

        private void ValidateParams()
        {
            pressEndThreshold = Mathf.Min(pressEndThreshold, pressStartThreshold - 0.01f);


            var distanceToTarget = targetPoint != null ?
                (interactable.transform.position - targetPoint.position).magnitude 
                :0f;

            if(distanceToTarget <= Mathf.Epsilon)
                Debug.LogError($"It seems that {nameof(targetPoint)} is very small or equal to 0");
        }
    }
}
