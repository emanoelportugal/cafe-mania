using UnityEngine;

namespace CafeGame.Interaction
{
    public sealed class DebugInteractable : Interactable
    {
        [SerializeField] private string interactionMessage = "Object Interacted";
        public override void Interact() => Debug.Log(interactionMessage, this);
    }
}
