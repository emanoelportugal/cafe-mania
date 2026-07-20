using UnityEngine;

namespace CafeGame.Interaction
{
    [RequireComponent(typeof(Collider2D))]
    public abstract class Interactable : MonoBehaviour
    {
        [SerializeField] private Transform interactionPoint;
        [SerializeField] private SpriteRenderer highlightRenderer;
        [SerializeField] private Color highlightColor = new(1f, 0.85f, 0.25f, 1f);
        private Color originalColor;

        protected virtual void Awake()
        {
            if (highlightRenderer != null) originalColor = highlightRenderer.color;
        }

        public abstract void Interact();
        public virtual bool CanInteract() => isActiveAndEnabled;
        public virtual Vector2 GetInteractionPoint() => interactionPoint != null ? interactionPoint.position : transform.position;
        public virtual void Highlight() { if (highlightRenderer != null) highlightRenderer.color = highlightColor; }
        public virtual void UnHighlight() { if (highlightRenderer != null) highlightRenderer.color = originalColor; }
    }
}
