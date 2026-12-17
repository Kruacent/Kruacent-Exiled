using Exiled.API.Features;
using Exiled.API.Features.Components;
using Exiled.API.Features.Pickups;
using Exiled.API.Features.Pickups.Projectiles;
using Exiled.Events.EventArgs.Map;
using Exiled.Events.EventArgs.Player;
using InventorySystem.Items.ThrowableProjectiles;
using KruacentExiled.CustomItems.API.Events;

namespace KruacentExiled.CustomItems.API.Features
{
    public abstract class KECustomGrenade : KECustomItem
    {
        public virtual float DamageModifier { get; } = 1f;
        public abstract bool ExplodeOnCollision { get; }
        public abstract float FuseTime { get;  }
        protected override void SubscribeEvents()
        {
            Exiled.Events.Handlers.Player.ThrowingRequest += OnInternalThrowingRequest;
            Exiled.Events.Handlers.Player.ThrownProjectile += OnInternalThrownProjectile;
            Exiled.Events.Handlers.Map.ExplodingGrenade += OnInternalExplodingGrenade;
            Exiled.Events.Handlers.Map.ChangedIntoGrenade += OnInternalChangedIntoGrenade;
            ExplodeEvent.ExplodeDestructible += OnInternalExplodeDestructible;
            base.SubscribeEvents();
        }

        protected override void UnsubscribeEvents()
        {
            Exiled.Events.Handlers.Player.ThrowingRequest -= OnInternalThrowingRequest;
            Exiled.Events.Handlers.Player.ThrownProjectile -= OnInternalThrownProjectile;
            Exiled.Events.Handlers.Map.ExplodingGrenade -= OnInternalExplodingGrenade;
            Exiled.Events.Handlers.Map.ChangedIntoGrenade -= OnInternalChangedIntoGrenade;
            ExplodeEvent.ExplodeDestructible -= OnInternalExplodeDestructible;
            base.UnsubscribeEvents();
        }


        public virtual bool Check(Projectile grenade)
        {
            if (grenade != null)
            {
                return TrackedSerials.Contains(grenade.Serial);
            }

            return false;
        }

        public virtual bool Check(ExplosionGrenade explosionGrenade)
        {
            return Check(Pickup.Get(explosionGrenade));
        }
        private void OnInternalExplodeDestructible(OnExplodeDestructibleEventsArgs ev)
        {

            if (Check(ev.ExplosionGrenade))
            {
                if(ev.Damage > 0f)
                {
                    ev.Damage *= DamageModifier;
                }

                OnExplodeDestructible(ev);
            }
        }


        private void OnInternalThrowingRequest(ThrowingRequestEventArgs ev)
        {
            if (Check(ev.Item))
            {
                OnThrowingRequest(ev);
            }
        }
        private void OnInternalThrownProjectile(ThrownProjectileEventArgs ev)
        {
            if (Check(ev.Throwable))
            {
                OnThrownProjectile(ev);
                if (ev.Projectile is TimeGrenadeProjectile timeGrenadeProjectile)
                {
                    timeGrenadeProjectile.FuseTime = FuseTime;
                }

                if (ExplodeOnCollision)
                {
                    ev.Projectile.GameObject.AddComponent<CollisionHandler>().Init((ev.Player ?? Server.Host).GameObject, ev.Projectile.Base);
                }
            }
        }
        private void OnInternalExplodingGrenade(ExplodingGrenadeEventArgs ev)
        {
            if (Check(ev.Projectile))
            {
                OnExplodingGrenade(ev);
            }
        }
        private void OnInternalChangedIntoGrenade(ChangedIntoGrenadeEventArgs ev)
        {


            if (Check(ev.Grenade))
            {
                if (ev.Projectile is TimeGrenadeProjectile timeGrenadeProjectile)
                {
                    timeGrenadeProjectile.FuseTime = FuseTime;
                }

                OnChangedIntoGrenade(ev);
                if (ExplodeOnCollision)
                {
                    ev.Projectile.GameObject.AddComponent<CollisionHandler>().Init((ev.Grenade.PreviousOwner ?? Server.Host).GameObject, ev.Projectile.Base);
                }
            }

        }


        protected virtual void OnExplodeDestructible(OnExplodeDestructibleEventsArgs ev)
        {

        }
        protected virtual void OnThrowingRequest(ThrowingRequestEventArgs ev)
        {

        }
        protected virtual void OnThrownProjectile(ThrownProjectileEventArgs ev)
        {

        }
        protected virtual void OnExplodingGrenade(ExplodingGrenadeEventArgs ev)
        {

        }
        protected virtual void OnChangedIntoGrenade(ChangedIntoGrenadeEventArgs ev)
        {

        }

        protected override void ShowPickedUpMessage(Player player)
        {
            Message(this, player, true);
        }

        protected override void ShowSelectedMessage(Player player)
        {
            Message(this, player);
        }
    }
}
