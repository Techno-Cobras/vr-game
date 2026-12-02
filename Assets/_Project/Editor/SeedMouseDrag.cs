using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit.Inputs.Simulation;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using VrGame.VRInteraction.SeedStorage;

namespace VrGame.Editor
{
    // Keep the seed under the pointer until it is released over the physical socket.
    internal sealed class SeedMouseDrag
    {
        private readonly XRInteractionSimulator simulator;
        private readonly Collider plantingZone;
        private readonly InputAction click;
        private readonly List<RaycastResult> uiHits = new();
        private Rigidbody heldBody;
        private XRGrabInteractable heldInteractable;
        private Plane dragPlane;
        private Vector3 pointerOffset;
        private Vector3 colliderOffset;
        private Vector3 originalPosition;
        private bool restorePointAndClick;

        private SeedMouseDrag(XRInteractionSimulator simulator, Collider plantingZone, InputAction click)
        {
            this.simulator = simulator;
            this.plantingZone = plantingZone;
            this.click = click;
        }

        public static void Register(XRInteractionSimulator simulator)
        {
            var receiver = Object.FindFirstObjectByType<SeedPlantingReceiver>();
            if (simulator == null || receiver == null || !receiver.TryGetComponent<Collider>(out var zone))
                return;

            var click = simulator.mouseClickInput.inputActionReferencePerformed?.action;
            if (click == null)
                return;

            var drag = new SeedMouseDrag(simulator, zone, click);
            click.performed += drag.OnPress;
            click.canceled += drag.OnRelease;
            InputSystem.onAfterUpdate += drag.Update;
            EditorApplication.playModeStateChanged += drag.OnPlayModeStateChanged;
        }

        private static bool CanUseGameView =>
            EditorApplication.isPlaying && !EditorApplication.isPaused &&
            EditorWindow.focusedWindow?.GetType().FullName == "UnityEditor.GameView";

        private void OnPress(InputAction.CallbackContext context)
        {
            if (!CanUseGameView || heldBody != null || context.control.device is not Mouse mouse ||
                Camera.main is not Camera camera)
                return;

            var pointer = mouse.position.ReadValue();
            if (!IsOverControl(pointer))
                TryGrab(camera.ScreenPointToRay(pointer));
        }

        private void OnRelease(InputAction.CallbackContext context)
        {
            if (heldBody == null)
                return;

            if (CanUseGameView && context.control.device is Mouse mouse && Camera.main is Camera camera &&
                TryGetPlantingPosition(camera.ScreenPointToRay(mouse.position.ReadValue()), out var dropPosition))
            {
                heldBody.position = dropPosition;
                Release(true);
                return;
            }

            Release(false);
        }

        private void Update()
        {
            if (heldBody == null)
                return;

            var mouse = Mouse.current;
            var camera = Camera.main;
            if (!CanUseGameView || mouse == null || camera == null)
            {
                Release(false);
                return;
            }

            var ray = camera.ScreenPointToRay(mouse.position.ReadValue());
            if (TryGetPlantingPosition(ray, out var dropPosition))
                heldBody.position = dropPosition;
            else if (dragPlane.Raycast(ray, out var distance))
                heldBody.position = ray.GetPoint(distance) + pointerOffset;
        }

        private bool IsOverControl(Vector2 pointer)
        {
            var events = EventSystem.current;
            if (events == null)
                return false;

            events.RaycastAll(new PointerEventData(events) { position = pointer }, uiHits);
            foreach (var hit in uiHits)
            {
                if (hit.gameObject.GetComponentInParent<Selectable>() != null)
                    return true;
            }

            return false;
        }

        private void TryGrab(Ray ray)
        {
            if (simulator == null || !simulator.usePointAndClick ||
                !Physics.Raycast(ray, out var hit, 12f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
                return;

            var seed = hit.collider.GetComponentInParent<SeedItemInstance>();
            if (seed == null || !seed.IsInitialized || seed.IsConsumed ||
                !seed.TryGetComponent<XRGrabInteractable>(out var grab) || grab.isSelected ||
                !seed.TryGetComponent<Rigidbody>(out var body) || body.isKinematic)
                return;

            heldBody = body;
            heldInteractable = grab;
            originalPosition = body.position;
            colliderOffset = hit.collider.bounds.center - body.position;
            dragPlane = new Plane(Vector3.up, hit.point);
            pointerOffset = body.position - hit.point;
            body.linearVelocity = Vector3.zero;
            body.angularVelocity = Vector3.zero;
            body.isKinematic = true;
            grab.enabled = false;
            restorePointAndClick = true;
            simulator.usePointAndClick = false;
        }

        private bool TryGetPlantingPosition(Ray ray, out Vector3 position)
        {
            position = default;
            if (plantingZone == null || !plantingZone.enabled)
                return false;

            if (!plantingZone.Raycast(ray, out _, 12f))
                return false;

            position = plantingZone.bounds.center - colliderOffset;
            return true;
        }

        private void Release(bool drop)
        {
            if (heldBody != null)
            {
                if (!drop)
                    heldBody.position = originalPosition;
                heldBody.isKinematic = false;
            }

            if (heldInteractable != null)
                heldInteractable.enabled = true;
            heldBody = null;
            heldInteractable = null;
            if (restorePointAndClick && simulator != null)
                simulator.usePointAndClick = true;
            restorePointAndClick = false;
        }

        private void OnPlayModeStateChanged(PlayModeStateChange state)
        {
            if (state != PlayModeStateChange.ExitingPlayMode)
                return;

            Release(false);
            click.performed -= OnPress;
            click.canceled -= OnRelease;
            InputSystem.onAfterUpdate -= Update;
            EditorApplication.playModeStateChanged -= OnPlayModeStateChanged;
        }
    }
}
