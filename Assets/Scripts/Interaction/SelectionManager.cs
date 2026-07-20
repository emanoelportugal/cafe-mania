using CafeGame.Core;
using CafeGame.Input;
using UnityEngine;

namespace CafeGame.Interaction
{
    public sealed class SelectionManager : MonoBehaviour
    {
        [SerializeField] private InputManager inputManager;
        [SerializeField] private GameSettings settings;
        [SerializeField] private MonoBehaviour destinationReceiver;
        private IDestinationReceiver Receiver => destinationReceiver as IDestinationReceiver;
        private Interactable selected;

        private void OnEnable() => inputManager.SelectRequested += HandleSelection;
        private void OnDisable() => inputManager.SelectRequested -= HandleSelection;

        private void HandleSelection(Vector2 worldPoint)
        {
            Collider2D hit = Physics2D.OverlapPoint(worldPoint, settings.InteractableLayer);
            Interactable interactable = hit != null ? hit.GetComponentInParent<Interactable>() : null;
            if (interactable != null && interactable.CanInteract())
            {
                Select(interactable);
                Receiver?.MoveTo(interactable);
                return;
            }

            ClearSelection();
            if (Physics2D.OverlapPoint(worldPoint, settings.WalkableLayer) != null)
                Receiver?.MoveTo(worldPoint);
        }

        private void Select(Interactable interactable)
        {
            ClearSelection();
            selected = interactable;
            selected.Highlight();
        }

        private void ClearSelection()
        {
            if (selected != null) selected.UnHighlight();
            selected = null;
        }
    }
}
