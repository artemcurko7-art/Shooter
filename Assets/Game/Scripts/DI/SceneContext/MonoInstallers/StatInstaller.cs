using Game.Scripts.MV.StatContext;
using Game.Scripts.MV.StatContext.Modifer;
using UnityEngine;
using Zenject;

namespace Game.Scripts.DI.SceneContext.MonoInstallers
{
    public class StatInstaller : MonoInstaller
    {
        [SerializeField] private int _valueMagnet;
        
        public override void InstallBindings()
        {
            Container
                .BindInterfacesAndSelfTo<StatModifer>()
                .AsSingle();
            
            Container
                .BindInterfacesAndSelfTo<MagnetStat>()
                .AsSingle()
                .WithArguments(_valueMagnet, false);
        }
    }
}