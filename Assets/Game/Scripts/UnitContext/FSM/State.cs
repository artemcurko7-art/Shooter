using System.Collections.Generic;
using System.Linq;
using Game.Scripts.GameCoreContext.Paused;
using Game.Scripts.GameCoreContext.Paused.Type;

namespace Game.Scripts.UnitContext.FSM
{
    public class State
    {
        private StateMachine _currentState;

        private readonly Dictionary<System.Type, StateMachine> _states = new();

        public void Add(StateMachine stateMachine)
        {
            _states.Add(stateMachine.GetType(), stateMachine);
        }

        public void Set<T>() where T : StateMachine
        {
            var requestedType = typeof(T);
            
            var newState = _states.Values.FirstOrDefault(stateMachine => requestedType.IsAssignableFrom(stateMachine.GetType()));

            _currentState?.Exit();
            _currentState = newState;
            _currentState?.Enter();
        }

        public void Update()
        {
            if (GamePaused.Type == GamePausedType.Pause)
                return;
            
            _currentState?.Update();
        }
    }
}
