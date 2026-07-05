using System.Collections;
using UnityEngine;

public class EnemyTarget : MonoBehaviour
{
    public float moveSpeed = 3f;
    public float moveDistance = 5f;
    public float maxHealth = 1000f;

    private float currentHealth;
    private Vector3 startPosition;

    private float movementProgress = 0f;

    private float originalSpeed;
    private Color originalColor;
    private Renderer enemyRenderer;
    private Coroutine slowCoroutine;

    void Start()
    {
        startPosition = transform.position;
        currentHealth = maxHealth;

        enemyRenderer = GetComponent<Renderer>();
        if (enemyRenderer != null)
        {
            originalColor = enemyRenderer.material.color;
        }
        originalSpeed = moveSpeed;
    }

    void Update()
    {
        movementProgress += Time.deltaTime * moveSpeed;

        float offset = Mathf.Sin(movementProgress) * moveDistance;
        transform.position = startPosition + new Vector3(offset, 0, 0);
    }

    public void TakeDamage(float damageAmount, bool isCrit)
    {
        currentHealth -= damageAmount;

        if (isCrit)
        {
            Debug.Log($"<color=red>CRITICAL HIT!</color> Took {damageAmount} damage. Health: {currentHealth}");
        }
        else
        {
            Debug.Log($"Hit! Took {damageAmount} damage. Health: {currentHealth}");
        }

        ApplySlow(0.80f, 0.5f);

        if (currentHealth <= 0)
        {
            Debug.Log("Target Destroyed!");
            Destroy(gameObject);
        }
    }

    private void ApplySlow(float reductionPercent, float duration)
    {
        if (slowCoroutine != null)
        {
            StopCoroutine(slowCoroutine);
        }
        slowCoroutine = StartCoroutine(SlowRoutine(reductionPercent, duration));
    }

    private IEnumerator SlowRoutine(float reductionPercent, float duration)
    {
        moveSpeed = originalSpeed * (1f - reductionPercent);

        if (enemyRenderer != null)
        {
            enemyRenderer.material.color = Color.white;
        }

        yield return new WaitForSeconds(duration);

        moveSpeed = originalSpeed;
        if (enemyRenderer != null)
        {
            enemyRenderer.material.color = originalColor;
        }

        slowCoroutine = null;
    }
}