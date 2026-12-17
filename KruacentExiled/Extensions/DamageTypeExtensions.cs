using Exiled.API.Enums;

namespace KruacentExiled.Extensions
{
    public static class DamageTypeExtensions
    {
        public static bool IsExplosion(this DamageType type)
        {
            switch (type)
            {
                case DamageType.ExplosionGrenade:
                case DamageType.ExplosionScp018:
                case DamageType.ExplosionCola:
                case DamageType.ExplosionPinkCandy:
                case DamageType.ExplosionDisruptor:
                case DamageType.ExplosionJailbird:
                case DamageType.ExplosionCustom:
                    return true;
                default:
                    return false;
            }
        }

        public static bool IsParticleDisruptor(this DamageType type)
        {
            return type == DamageType.ParticleDisruptorOther
                || type == DamageType.ParticleDisruptorSingleShot
                || type == DamageType.ParticleDisruptorRapidShot;
        }
    }
}
