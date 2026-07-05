using UnityEngine;

public class CurtainCall : MonoBehaviour
{
    [Header("Setup")]
    public GameObject bulletPrefab;
    public Transform firePoint;

    [Header("Ultimate Stats")]
    public int maxShots = 4;
    public float cooldownBetweenShots = 1f;

    private int shotsFired = 0;
    private bool isUltActive = false;
    private float nextFireTime = 0f;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            ToggleUltimate();
        }

        if (isUltActive)
        {
            AimAtMouse();

            if (Input.GetMouseButtonDown(0) && Time.time >= nextFireTime)
            {
                FireShot();
            }
        }
    }

    private void ToggleUltimate()
    {
        isUltActive = !isUltActive;
        shotsFired = 0;
    }

    private void AimAtMouse()
    {
        Plane groundPlane = new Plane(Vector3.up, Vector3.zero);
        Ray cameraRay = Camera.main.ScreenPointToRay(Input.mousePosition);

        if (groundPlane.Raycast(cameraRay, out float hitDistance))
        {
            Vector3 targetPoint = cameraRay.GetPoint(hitDistance);

            Vector3 lookTarget = new Vector3(targetPoint.x, transform.position.y, targetPoint.z);
            transform.LookAt(lookTarget);
        }
    }

    private void FireShot()
    {
        shotsFired++;
        nextFireTime = Time.time + cooldownBetweenShots;

        GameObject bulletObj = Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
        JhinBullet bulletScript = bulletObj.GetComponent<JhinBullet>();

        if (shotsFired == maxShots)
        {
            bulletScript.isFourthShot = true;

            isUltActive = false;
        }
        else
        {
            Debug.Log($"Shot {shotsFired} Fired.");
        }
    }
}