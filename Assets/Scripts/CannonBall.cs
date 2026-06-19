using UnityEngine;

namespace CannonApp
{
    public class CannonBall : MonoBehaviour
    {
        private static readonly int ExplodedHash = Animator.StringToHash("Exploded");

        public float explosionForce = 9.0f;
        public float explosionRadius = 7.0f;
        public float explosionUpwardsModifier = 1.0f;

        public Animator animator;

        protected Rigidbody ballRigidbody;

        public virtual void Setup(Vector3 fireForce)
        {
            ballRigidbody.AddForce(fireForce, ForceMode.Impulse);
            ballRigidbody.angularVelocity = new Vector3(Random.Range(-10, 10), Random.Range(-10, 10), Random.Range(-10, 10));
        }

        public void OnFinishedExplosionAnimation()
        {
            Destroy(gameObject);
        }

        protected virtual void OnCollisionEnter(Collision collision)
        {
            ballRigidbody.angularVelocity = Vector3.zero;
            ballRigidbody.linearVelocity = Vector3.zero;
            ballRigidbody.isKinematic = true;
            ballRigidbody.detectCollisions = false;

            animator.SetTrigger(ExplodedHash);

            Vector3 explosionPos = transform.position;
            Collider[] colliders = Physics.OverlapSphere(explosionPos, explosionRadius, LayerMask.GetMask("Targets"));

            foreach (Collider hit in colliders)
            {
                Rigidbody collidedRigidbody = hit.GetComponent<Rigidbody>();

                if (collidedRigidbody != null)
                {
                    collidedRigidbody.AddExplosionForce(
                        explosionForce,
                        explosionPos,
                        explosionRadius,
                        explosionUpwardsModifier,
                        ForceMode.Impulse);
                }
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            Destroy(gameObject);
        }

        private void Awake()
        {
            ballRigidbody = GetComponent<Rigidbody>();
        }
    }
}