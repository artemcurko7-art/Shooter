using Game.Scripts.Equipment.CharacterContext;
using Game.Scripts.Equipment.CharacterContext.Resolver;
using Game.Scripts.Equipment.CharacterContext.Resolver.Damage;
using Game.Scripts.Equipment.CharacterContext.Resolver.Health;
using Game.Scripts.Factory;
using Game.Scripts.Service.Equipment.CharacterContext;
using Game.Scripts.SquadContext;
using UnityEngine;
using Zenject;

namespace Game.Scripts.DI.SceneContext.MonoInstallers
{
    public class CharacterInstaller : MonoInstaller
    {
        [SerializeField] private SquadPosition[] _squadPositions;
        
        public override void InstallBindings()
        {
            Container
                .BindInterfacesAndSelfTo<CharacterService>()
                .AsSingle()
                .WithArguments(_squadPositions);

            Container
                .Bind<CharacterFactory>()
                .AsSingle();

            Container
                .Bind<ICharacterStatResolver>()
                .To<CharacterStatResolver>()
                .AsSingle();
            
            Container
                .Bind<ICharacterHealthStatResolver>()
                .To<CharacterHealthStatResolver>()
                .AsSingle();
            
            Container
                .Bind<ICharacterDamageStatResolver>()
                .To<CharacterDamageStatResolver>()
                .AsSingle();
        }
    }
}