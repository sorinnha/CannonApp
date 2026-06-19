using UnityEngine;

namespace CannonApp
{
    public abstract class Weapon : MonoBehaviour
    {
        public float projectileFireForce;
        public CannonBall projectilePrefab;

        private void Update()
        {
            Aim();
            TryFire();
        }

        protected abstract void Aim();
        protected abstract void TryFire();
    }
}