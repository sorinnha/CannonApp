using UnityEngine;

namespace CannonApp
{
    public class CannonController : Weapon
    {
        public float maxYRotation;
        public float minYRotation;
        public float maxXRotation;
        public float minXRotation;
        public float rotationSpeed;

        public Transform barrelTransform;
        public Transform baseTransform;
        public Transform firePointTransform;

        private bool fireDisabled;

        public void DisableFire()
        {
            fireDisabled = true;
            Cursor.lockState = CursorLockMode.None;
        }

        protected override void Aim()
        {
            float newBaseRotation = baseTransform.localRotation.eulerAngles.y + rotationSpeed * Input.GetAxis("Mouse X");
            newBaseRotation = Mathf.Clamp(newBaseRotation, minYRotation, maxYRotation);
            baseTransform.localRotation = Quaternion.Euler(0, newBaseRotation, 0);

            float newBarrelRotation = barrelTransform.localRotation.eulerAngles.x - rotationSpeed * Input.GetAxis("Mouse Y");
            newBarrelRotation = Mathf.Clamp(newBarrelRotation, minXRotation, maxXRotation);
            barrelTransform.localRotation = Quaternion.Euler(newBarrelRotation, 0, 0);
        }

        protected override void TryFire()
        {
            if (fireDisabled || !Input.GetButtonDown("Fire1"))
                return;

            CannonBall instantiatedBall =
                Instantiate(projectilePrefab, firePointTransform.position, Quaternion.identity);
            instantiatedBall.Setup(firePointTransform.forward * projectileFireForce);
        }

        private void Awake()
        {
            Cursor.lockState = CursorLockMode.Locked;
        }
    }
}