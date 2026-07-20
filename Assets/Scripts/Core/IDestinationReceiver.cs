using CafeGame.Interaction;
using UnityEngine;

namespace CafeGame.Core
{
    public interface IDestinationReceiver
    {
        void MoveTo(Vector2 destination);
        void MoveTo(Interactable interactable);
    }
}
