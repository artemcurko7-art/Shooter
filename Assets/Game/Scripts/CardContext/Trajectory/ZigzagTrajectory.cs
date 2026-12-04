using Game.Scripts.CardContext.AttributeContext;
using Game.Scripts.CardContext.Type;
using Game.Scripts.PlayerContext;
using UnityEngine;

namespace Game.Scripts.CardContext.Trajectory
{
    [TrajectoryType(TrajectoryType.Zigzag)]
    public class ZigzagTrajectory : ITrajectory
    {
        private readonly Transform _projectile;
        private readonly ITransformable _playerTransformable;
        private readonly LayerMask _obstacleMask;
        private readonly float _radius = 0.5f; 
        
        private float _speed = 100f;
        private float _maxDistanceFromPlayer = 7f; 
        private float _bounceAngle = 45f; // Угол отскока

        private Vector3 _moveDirection;
        private float _fixedY;

        public ZigzagTrajectory(Transform projectile, ITransformable playerTransformable)
        {
            _projectile = projectile;
            _playerTransformable = playerTransformable;
            _obstacleMask = LayerMask.GetMask("Wall"); 
            
            // Начальное направление (вперед)
            _moveDirection = _projectile.forward;
            _moveDirection.y = 0;
            _moveDirection.Normalize();

            _fixedY = _projectile.position.y;
        }

        public void Apply()
        {
            if (_projectile == null || _playerTransformable?.Transform == null) return;

            float deltaTime = Time.deltaTime;
            float moveDistance = _speed * deltaTime;

            // 1. Проверяем дистанцию до игрока (по плоскости XZ)
            Vector3 playerPos = _playerTransformable.Transform.position;
            Vector3 projectileFlatPos = new Vector3(_projectile.position.x, 0, _projectile.position.z);
            Vector3 playerFlatPos = new Vector3(playerPos.x, 0, playerPos.z);
            float distanceToPlayer = Vector3.Distance(projectileFlatPos, playerFlatPos);

            // Если улетел далеко — плавно разворачиваем к игроку
            if (distanceToPlayer > _maxDistanceFromPlayer)
            {
                Vector3 directionToPlayer = (playerPos - _projectile.position);
                directionToPlayer.y = 0; 
                directionToPlayer.Normalize();
                
                _moveDirection = Vector3.Lerp(_moveDirection, directionToPlayer, 5f * deltaTime).normalized;
            }

            // 2. Проверяем столкновение со стеной
            if (Physics.SphereCast(_projectile.position, _radius, _moveDirection, out RaycastHit hit, moveDistance, _obstacleMask))
            {
                // Прижимаем к стене
                _projectile.position = hit.point + hit.normal * (_radius + 0.01f);

                // ✅ ОТСКОК ПОД 45 ГРАДУСОВ:
                // 1. Отражаем направление (как бильярдный шар)
                Vector3 reflectDir = Vector3.Reflect(_moveDirection, hit.normal);
                reflectDir.y = 0;
                reflectDir.Normalize();

                // 2. Поворачиваем отраженный вектор на 45 градусов (зигзаг)
                // Используем детерминированный угол, чтобы он всегда летел в одну сторону
                _moveDirection = Quaternion.Euler(0, _bounceAngle, 0) * reflectDir;
                _moveDirection.Normalize();
            }
            else
            {
                // Двигаем бумеранг
                _projectile.position += _moveDirection * moveDistance;
            }

            // Фиксируем Y и НЕ ТРОГАЕМ rotation
            _projectile.position = new Vector3(_projectile.position.x, _fixedY, _projectile.position.z);
        }
    }
}