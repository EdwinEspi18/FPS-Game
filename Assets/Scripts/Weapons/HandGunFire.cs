using System.Collections;
using UnityEngine;

public class HandGunFire : MonoBehaviour
{

    [SerializeField] AudioSource gunFire;
    [SerializeField] AudioSource emptyFire;
    [SerializeField] GameObject handgun;
    [SerializeField] bool canFire = true;
    [SerializeField] GameObject extraCross;

    void Update()
    {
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
        handgun.GetComponent<Animator>().Play("HandGunFire");
        yield return new WaitForSeconds(0.5f);
        handgun.GetComponent<Animator>().Play("New State");
        extraCross.SetActive(false);
        yield return new WaitForSeconds(0.1f);
        canFire = true;
    }
    IEnumerator EmptyGun()
  {
    emptyFire.Play();
    yield return new WaitForSeconds(0.6f);
    canFire = true;
  }
}
