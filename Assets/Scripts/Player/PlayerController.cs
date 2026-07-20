using CafeGame.Core;
using CafeGame.Interaction;
using UnityEngine;

namespace CafeGame.Player
{
    [RequireComponent(typeof(ClickToMove))]
    public sealed class PlayerController : MonoBehaviour, IDestinationReceiver
    {
        [SerializeField] private PlayerSettings settings;
        [SerializeField] private ClickToMove movement;
        private Interactable pendingInteraction;

        public void Initialize(IPathfinder pathfinder) => movement.Initialize(pathfinder);

        public void MoveTo(Vector2 destination)
        {
            pendingInteraction = null;
            movement.SetDestination(destination);
        }

        public void MoveTo(Interactable interactable)
        {
            pendingInteraction = interactable;
            movement.SetDestination(interactable.GetInteractionPoint());
        }

        private void Update()
        {
            if (pendingInteraction == null || movement.IsMoving) return;
            if (!pendingInteraction.CanInteract())
            {
                pendingInteraction = null;
                return;
            }

            if (Vector2.Distance(transform.position, pendingInteraction.GetInteractionPoint()) <= settings.InteractionDistance)
            {
                Interactable target = pendingInteraction;
                pendingInteraction = null;
                target.Interact();
            }
        }
    }
}
