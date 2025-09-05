using UnityEngine.Events;

namespace Client.Gameplay
{
    public abstract class GameplayEvents
    {
        public static readonly UnityEvent TransitionToSecondPhaseEvent = new UnityEvent();
        public static readonly UnityEvent MatchFinishEvent = new UnityEvent();
    }
}