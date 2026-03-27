using UnityEngine;

public class PistolAmmoCollect : MonoBehaviour
{
    [SerializeField] AudioSource ammoCollect;

    void OnTriggerEnter(Collider other)
    {
        if (other.GetComponent<PlayerHealth>() == null && other.GetComponentInParent<PlayerHealth>() == null)
        {
            return;
        }

        this.gameObject.GetComponent<BoxCollider>().enabled = false;
        ammoCollect.Play();
        GlobalAmmo.handgunAmmoCount += 10;
        Destroy(gameObject);
    }
}
