using UnityEngine;

public class JhinBullet : MonoBehaviour
{
    public float speed = 20f;
    public float baseDamage = 50f;
    public float lifetime = 3f;

    [HideInInspector] public bool isFourthShot = false;

    void Start()
    {
        Destroy(gameObject, lifetime);

        if (isFourthShot)
        {
            Renderer bulletRenderer = GetComponent<Renderer>();
            if (bulletRenderer != null)
            {
                bulletRenderer.material.color = Color.black;
            }
        }
    }

    void Update()
    {
        transform.Translate(Vector3.forward * speed * Time.deltaTime);
    }

    private void OnTriggerEnter(Collider other)
    {
        EnemyTarget enemy = other.GetComponent<EnemyTarget>();

        if (enemy != null)
        {
            float finalDamage = isFourthShot ? baseDamage * 2.5f : baseDamage;

            enemy.TakeDamage(finalDamage, isFourthShot);

            Destroy(gameObject);
        }
    }
}