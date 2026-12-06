using Game.Scripts.CardContext;
using Game.Scripts.CardContext.Data;
using Game.Scripts.CardContext.Handler;
using Game.Scripts.Factory;
using Game.Scripts.LootItemContext.Data;
using Game.Scripts.MV.GameplayLevelContext.Model;
using Game.Scripts.Service.Card;
using UnityEngine;
using Zenject;

namespace Game.Scripts.DI.SceneContext.MonoInstallers
{
    public class CardInstaller : MonoInstaller
    {
        [SerializeField] private CardView _view;
        [SerializeField] private Transform _container;
        [SerializeField] private int _maxValueLevel;
        
        public override void InstallBindings()
        {
            BindCard();
            BindHandler();
            BindGameplayLevel();
            BindLootItem();
            BindSkill();
        }

        private void BindCard()
        {
            Container
                .Bind<ICardData>()
                .To<CardData>()
                .AsSingle();

            Container
                .Bind<CardViewFactory>()
                .AsSingle()
                .WithArguments(_view);

            // Container // Bind, To
            //     .Bind<ISubscriber>()
            //     .To<CardService>()
            //     .AsSingle()
            //     .WithArguments(_container);
            
            Container // Bind, To
                .BindInterfacesAndSelfTo<CardService>()
                .AsSingle()
                .WithArguments(_container);
        }

        private void BindHandler()
        {
            Container
                .Bind<ICardHandler>()
                .To<ProjectileCardHandler>()
                .AsCached();
            
            Container
                .Bind<ICardHandler>()
                .To<MagnetCardHandler>()
                .AsCached();
        }
        
        private void BindGameplayLevel()
        {
            Container
                .BindInterfacesAndSelfTo<GameplayLevel>()
                .AsSingle()
                .WithArguments(_maxValueLevel);
        }

        private void BindLootItem()
        {
            Container
                .Bind<ILootItemData>()
                .To<LootItemData>()
                .AsSingle();

            Container
                .Bind<LootItemFactory>()
                .AsSingle();
        }

        private void BindSkill()
        {
            Container
                .Bind<ProjectileCardFactory>()
                .AsSingle();
        }
    }
}