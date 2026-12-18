using UnityEngine;

public class GunBehaviour : MonoBehaviour
{

    [Header("References")]
    [SerializeField] private Transform muzzle;
    [SerializeField] private ParticleSystem muzzleFlash;
    [SerializeField] private GameObject bloodEffect;
    [SerializeField] private Transform bulletTarget;

    [Header("Stats")]
    [SerializeField] private float maxDistance;

    private void FixedUpdate()
    {
        bool firePressed = InputBehaviour.Instance.GetFirePressed();

        if(firePressed)
        {
            FireBullet();
            transform.LookAt(bulletTarget.position);
        }else{
            transform.localEulerAngles = Vector3.zero;
        }
    }
    
    private void FireBullet()
    {
        muzzleFlash.Play();

        Ray ray = new Ray(muzzle.position, muzzle.forward);
        RaycastHit hit;

        if(Physics.Raycast(ray, out hit, maxDistance))
        {
            GameObject hitEffectGameObject = Instantiate(bloodEffect, hit.point, Quaternion.LookRotation(hit.normal));
            Destroy(hitEffectGameObject, 0.5f);
        }
    }
}
