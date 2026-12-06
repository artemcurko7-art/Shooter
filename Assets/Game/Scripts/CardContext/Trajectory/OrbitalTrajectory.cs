using System;
using Game.Scripts.CardContext.AttributeContext;
using Game.Scripts.CardContext.Type;
using Game.Scripts.Damagable;
using Game.Scripts.HitImpacted;
using Game.Scripts.PlayerContext;
using Game.Scripts.WeaponContext;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Game.Scripts.CardContext.Trajectory
{
    [TrajectoryType(TrajectoryType.Orbital)]
    public class OrbitalTrajectory : ITrajectory
    {
        private const float MoveSpeed = 30f;
        private const float InitialAngleDeg = 45f;
        private const float MinBounceAngleDeg = 30f;
        private const float MaxBounceAngleDeg = 50f;
        private const float MaxDistanceFromPlayer = 12f;
        private const float SphereRadius = 0.5f;
        private const float ColliderCooldown = 0.12f;
        private const float SafeOffset = 0.08f;

        private readonly ITransformable _transformable;
        private readonly Transform _transform;
        private readonly Collider[] _overlapBuffer = new Collider[8];
        private readonly LayerMask _obstacleMask;

        private ITrajectory _trajectory;

        private Vector3 _moveDir;
        private float _fixedY;
        private float _cooldownTimer;

        private bool _isInitialized;
        
        public OrbitalTrajectory(Transform transform, ITransformable transformable)
        {
            _transformable = transformable;
            _transform = transform;
            _obstacleMask = LayerMask.GetMask("Wall", "Unit");
            StartSequence();
        }
        
        public void Apply()
        {
            float dt = Time.deltaTime;
            
            if (dt <= 0f)
            {
                return;
            }

            if (_cooldownTimer > 0f)
            {
                _cooldownTimer -= dt;
            }

            StepRicochetNearPlayer(dt);
        }

        private void StartSequence()
        {
            if (_isInitialized || _transformable?.Transform == null)
            {
                return;
            }

            Transform playerTransform = _transformable.Transform;
            _fixedY = playerTransform.position.y;
            _transform.position = new Vector3(playerTransform.position.x, _fixedY, playerTransform.position.z);

            Vector3 forward = playerTransform.forward;
            forward.y = 0f;
            if (forward.sqrMagnitude < 0.0001f)
            {
                forward = Vector3.forward;
            }

            Vector3 initial = Quaternion.Euler(0f, InitialAngleDeg, 0f) * forward.normalized;
            initial.y = 0f;
            _moveDir = initial.sqrMagnitude < 0.0001f ? Vector3.forward : initial.normalized;

            _cooldownTimer = 0f;
            _isInitialized = true;
        }

        private void StepRicochetNearPlayer(float dt)
        {
            Vector3 currentPos = new Vector3(_transform.position.x, _fixedY, _transform.position.z);
            Vector3 dir = ApplyPlayerLeash(currentPos, _moveDir, dt);
            float step = MoveSpeed * dt;

            if (Physics.SphereCast(
                    currentPos,
                    SphereRadius,
                    dir,
                    out RaycastHit hit,
                    step + SafeOffset,
                    _obstacleMask,
                    QueryTriggerInteraction.Ignore))
            {
                if (hit.collider.TryGetComponent(out IDamageable damageable))
                {
                    damageable.TakeDamage(10000);
                }
                
                Debug.Log($"hit : {hit.collider.name}");
                
                Vector3 normalXZ = GetFlatNormal(hit.normal, dir);
                Vector3 touchPos = currentPos + dir * Mathf.Max(0f, hit.distance);
                Vector3 safePos = touchPos + normalXZ * SafeOffset;
                safePos.y = _fixedY;

                _transform.position = safePos;
                _moveDir = GetRandomBounceDirection(dir, normalXZ);
                _cooldownTimer = ColliderCooldown;

                ResolveWallOverlap(safePos);
                return;
            }

            _moveDir = dir;
            Vector3 nextPos = currentPos + _moveDir * step;
            nextPos.y = _fixedY;
            _transform.position = nextPos;

            ResolveWallOverlap(nextPos);
        }

        private void ResolveWallOverlap(Vector3 pos)
        {
            int count = Physics.OverlapSphereNonAlloc(
                pos,
                SphereRadius,
                _overlapBuffer,
                _obstacleMask,
                QueryTriggerInteraction.Ignore);

            if (count == 0)
            {
                return;
            }

            Vector3 pushOut = Vector3.zero;
            for (int i = 0; i < count; i++)
            {
                Collider col = _overlapBuffer[i];
                if (col == null)
                {
                    continue;
                }

                Vector3 closest = col.ClosestPoint(pos);
                Vector3 away = pos - closest;
                away.y = 0f;

                if (away.sqrMagnitude > 0.0001f)
                {
                    float dist = away.magnitude;
                    float penetration = Mathf.Max(0f, SphereRadius - dist) + SafeOffset;
                    pushOut += (away / dist) * penetration;
                }
                else
                {
                    pushOut += -_moveDir * (SphereRadius + SafeOffset);
                }
            }

            if (pushOut.sqrMagnitude > 0.0001f)
            {
                Vector3 corrected = pos + pushOut;
                corrected.y = _fixedY;
                _transform.position = corrected;

                Vector3 normalXZ = pushOut.normalized;
                _moveDir = GetRandomBounceDirection(_moveDir, normalXZ);
                _cooldownTimer = ColliderCooldown;
            }
        }

        private Vector3 ApplyPlayerLeash(Vector3 currentPos, Vector3 currentDir, float dt)
        {
            if (_transformable?.Transform == null || _cooldownTimer > 0f)
            {
                return currentDir;
            }

            Vector3 playerPos = _transformable.Transform.position;
            Vector3 toPlayer = new Vector3(playerPos.x - currentPos.x, 0f, playerPos.z - currentPos.z);
            float dist = toPlayer.magnitude;

            if (dist <= MaxDistanceFromPlayer || dist < 0.0001f)
            {
                return currentDir;
            }

            Vector3 desiredDir = toPlayer / dist;
            float turnSpeed = 6f;
            Vector3 blended = Vector3.Slerp(currentDir, desiredDir, Mathf.Clamp01(turnSpeed * dt));
            blended.y = 0f;
            return blended.sqrMagnitude < 0.0001f ? desiredDir : blended.normalized;
        }

        private static Vector3 GetFlatNormal(Vector3 rawNormal, Vector3 fallbackDir)
        {
            Vector3 normalXZ = new Vector3(rawNormal.x, 0f, rawNormal.z);
            if (normalXZ.sqrMagnitude < 0.0001f)
            {
                return -fallbackDir;
            }
            return normalXZ.normalized;
        }

        private static Vector3 GetRandomBounceDirection(Vector3 incomingDir, Vector3 normalXZ)
        {
            Vector3 reflected = Vector3.Reflect(incomingDir, normalXZ);
            reflected.y = 0f;
            if (reflected.sqrMagnitude < 0.0001f)
            {
                reflected = -incomingDir;
            }
            reflected.Normalize();

            float randomAngle = Random.Range(MinBounceAngleDeg, MaxBounceAngleDeg);
            float sign = Random.value < 0.5f ? -1f : 1f;

            Vector3 randomized = Quaternion.Euler(0f, randomAngle * sign, 0f) * reflected;
            randomized.y = 0f;
            return randomized.sqrMagnitude < 0.0001f ? reflected : randomized.normalized;
        }
    }
}

