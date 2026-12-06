using Game.Scripts.CardContext.Trajectory;
using Game.Scripts.MV.StatContext;
using Game.Scripts.PlayerContext;
using UnityEngine;
using Zenject;

namespace Game.Scripts.CardContext
{
    public class ProjectileCard : MonoBehaviour
    {
        private ITrajectory _trajectory;
        private DamageStat _damage;
        private ITransformable _transformable;

        [Inject]
        public void Construct(ITransformable transformable)
        {
            _transformable = transformable; 
        }
        
        private void Update()
        {
            _trajectory.Apply();
            
            Debug.Log($"Damage: {_damage.Value}");
        }

        public void Initialize(ITrajectory trajectory, DamageStat damage)
        {
            _trajectory = trajectory;
            _damage = damage;
            transform.position = _transformable.Transform.position;
        }

        public void IncreaseDamage(int value)
        {
            _damage.Increase(value);
        }
    }
}