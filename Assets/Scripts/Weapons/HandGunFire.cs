using System.Collections;
using UnityEngine;

public class HandGunFire : MonoBehaviour
{

    [SerializeField] AudioSource gunFire;
    [SerializeField] AudioSource emptyFire;
    [SerializeField] GameObject handgun;
    [SerializeField] bool canFire = true;
    [SerializeField] GameObject extraCross;
  [SerializeField] Camera shootCamera;
  [SerializeField] float fireRange = 200f;
  [SerializeField] LayerMask hitLayers = ~0;
  [SerializeField] int targetDamage = 1;

    void Update()
    {
    if (!GameController.GameIsPlaying)
    {
      return;
    }

        if (Input.GetMouseButton(0) && canFire)
        {
          if (GlobalAmmo.handgunAmmoCount == 0)
          {
            canFire = false;
            StartCoroutine(EmptyGun());
      }
      else
      {
        
            canFire = false;
            StartCoroutine(FiringGun());
      }
        }
    }

    IEnumerator FiringGun()
    {
      gunFire.Play();
      extraCross.SetActive(true);
        GlobalAmmo.handgunAmmoCount--;
      ProcessHit();
        handgun.GetComponent<Animator>().Play("HandGunFire");
        yield return new WaitForSeconds(0.5f);
        handgun.GetComponent<Animator>().Play("New State");
        extraCross.SetActive(false);
        yield return new WaitForSeconds(0.1f);
        canFire = true;
    }

    void ProcessHit()
    {
      Camera cameraToUse = shootCamera != null ? shootCamera : Camera.main;
      Vector3 rayOrigin;
      Vector3 rayDirection;

      if (cameraToUse != null)
      {
        Ray centerRay = cameraToUse.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
        rayOrigin = centerRay.origin;
        rayDirection = centerRay.direction;
      }
      else
      {
        rayOrigin = transform.position;
        rayDirection = transform.forward;
      }

      if (!Physics.Raycast(rayOrigin, rayDirection, out RaycastHit hit, fireRange, hitLayers))
      {
        return;
      }

      TargetDummy target = hit.collider.GetComponent<TargetDummy>();

      if (target == null)
      {
        target = hit.collider.GetComponentInParent<TargetDummy>();
      }

      if (target != null)
      {
        target.ApplyHit(targetDamage);
      }
    }

    IEnumerator EmptyGun()
  {
    emptyFire.Play();
    yield return new WaitForSeconds(0.6f);
    canFire = true;
  }
}
