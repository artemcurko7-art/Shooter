using Game.Scripts.CardContext.Trajectory;
using Game.Scripts.PlayerContext;
using UnityEngine;
using Zenject;

namespace Game.Scripts.CardContext
{
    public class ProjectileCard : MonoBehaviour
    {
        private ITrajectory _trajectory;
        private ITransformable _transformable;

        [Inject]
        public void Construct(ITransformable transformable)
        {
            _transformable = transformable;
        }
        
        private void Update()
        {
            _trajectory.Apply();
        }

        public void Initialize(ITrajectory trajectory)
        {
            _trajectory = trajectory;
            
            transform.position = _transformable.Transform.position;
        }
    }
}