using Game.Scripts.CardContext;
using Game.Scripts.CardContext.Registry;
using Game.Scripts.CardContext.Trajectory;
using Game.Scripts.CardContext.Type;
using UnityEngine;
using Zenject;

namespace Game.Scripts.Factory
{
    public class ProjectileCardFactory
    {
        private readonly ITrajectoryRegistry _trajectoryRegistry;
        private readonly DiContainer _container;
        
        public ProjectileCardFactory(ITrajectoryRegistry trajectoryRegistry, DiContainer container)
        {
            _trajectoryRegistry = trajectoryRegistry;
            _container = container;
        }

        public ProjectileCard Create(TrajectoryType trajectoryType, ProjectileCard projectileCard)
        {
            var view = _container.InstantiatePrefabForComponent<ProjectileCard>(projectileCard, Vector3.zero, Quaternion.identity, null);
            var trajectory = (ITrajectory)_container.Instantiate(_trajectoryRegistry.Types[trajectoryType], new [] { view.transform });
            view.Initialize(trajectory);
            
            return view;
        }
    }
}