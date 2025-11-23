using TMPro;
using UnityEngine;

public class Gun : MonoBehaviour
{
    float rotateOffset = 180f;
    [SerializeField] Transform firepPos;
    [SerializeField] GameObject bulletPrefabs;
    [SerializeField] float shotdelay = 0.15f;
    float nextShot;
    private int maxAmmo = 24;
    [SerializeField] int currentAmmo;
    [SerializeField] TextMeshProUGUI ammoText;
    void Start()
    {
        currentAmmo = maxAmmo;
        UpdateAmmoText();
    }


    void Update()
    {
        RotateGun();
        Shoot();
        Reload();
    }


    void RotateGun()
    {
        Vector3 inputMouse = Input.mousePosition;

        if (inputMouse.x < 0 || inputMouse.x > Screen.width || inputMouse.y < 0 || inputMouse.y > Screen.height) return;

        Vector3 displacement = transform.position - Camera.main.ScreenToWorldPoint(inputMouse);
        float angle = Mathf.Atan2(displacement.y, displacement.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0, 0, angle + rotateOffset);

        if (angle > 90 || angle < -90)
        {
            transform.localScale = new Vector3(1, 1, 1);
        }
        else
        {
            transform.localScale = new Vector3(1, -1, 1);
        }
    }

    //private void OnDrawGizmos()
    //{
    //    Gizmos.color = Color.yellow;
    //    Gizmos.DrawLine(Camera.main.ScreenToWorldPoint(Input.mousePosition), transform.position);

    //    Vector3 inputMouse = Input.mousePosition;

    //    Vector3 displacement = transform.position - Camera.main.ScreenToWorldPoint(inputMouse);
    //    Gizmos.color = Color.green;
    //    float angle = Mathf.Atan2(displacement.y, displacement.x) * Mathf.Rad2Deg;
    //    Gizmos.DrawLine(Vector3.left, Vector3.right);
    //}
    void Shoot()
    {
        if (Input.GetMouseButtonDown(0) && currentAmmo > 0 && Time.time > nextShot)
        {
            nextShot = Time.time + shotdelay;

            Instantiate(bulletPrefabs, firepPos.position, firepPos.rotation);
            currentAmmo--;
            UpdateAmmoText();
        }
    }

    void Reload()
    {
        if (Input.GetMouseButtonDown(1) && currentAmmo < maxAmmo)
        {
            currentAmmo = maxAmmo;
            UpdateAmmoText();
        }
    }

    void UpdateAmmoText()
    {
        if (ammoText != null)
        {
            if (currentAmmo > 0)
            {
                ammoText.text = currentAmmo.ToString();
            }
            else
            {
                ammoText.text = "EMPTY";
            }

        }
    }
}
