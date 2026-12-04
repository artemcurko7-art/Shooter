using Game.Scripts.MV.StatContext;
using Game.Scripts.PlayerContext;
using Game.Scripts.PlayerContext.GameInput;
using Game.Scripts.Service.Subscriber;
using UnityEngine;
using YG;
using Zenject;

namespace Game.Scripts.DI.SceneContext.MonoInstallers
{
    public class PlayerInstaller : MonoInstaller
    {
        [SerializeField] private LayerMask _unitLayerMask;
        [SerializeField] private LayerMask _lootItemLayerMask;
        [SerializeField] private Player _player;
        [SerializeField] private FixedJoystick _joystick;
        [SerializeField] private float _radius;
    
        public override void InstallBindings()
        {
            if (YG2.envir.isMobile)
            {
                Container
                    .Bind<IInput>()
                    .To<MobileInput>()
                    .AsSingle()
                    .WithArguments(_joystick);
            }
            else
            {
                Container
                    .Bind<IInput>()
                    .To<DesktopInput>()
                    .AsSingle();
            }
        
            Container
                .BindInterfacesAndSelfTo<Mover>()
                .AsSingle();
        
            Container
                .Bind<Rotator>()
                .AsSingle();
        
            Container
                .BindInterfacesTo<Player>()
                .FromInstance(_player)
                .AsSingle();

            Container
                .Bind<TrackerUnits>()
                .AsSingle()
                .WithArguments(_unitLayerMask, _radius);
            
            Container
                .Bind<ISubscriber>()
                .To<LootItemCollector>()
                .AsSingle()
                .WithArguments(_lootItemLayerMask, _player.transform);
            
            Container
                .Bind<RotatorToTarget>()
                .AsSingle();
        
            Container
                .Bind<CalculationRotatorAngle>()
                .AsSingle();
        }
    }
}