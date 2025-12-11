using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SpawnManager : MonoBehaviour
{
    public GameObject[] itemPrefab;

    public float minTime = 1f;
    public float maxTime = 2f;
    [SerializeField] private float moveSpeed = 12f;
    [SerializeField] private float directionChangeInterval = 0.35f;
    [SerializeField] private bool usePhysics = false;
    [SerializeField] private bool autoStartSpawning = true;
    [SerializeField] private float itemLifetime = 5f; // segundos; 0 o menos = infinito

    private Rigidbody2D rb;
    private Vector2 moveDir;
    private float dirTimer;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (autoStartSpawning)
        {
            StartCoroutine(SpawnCoRutine(0));
        }
        rb = GetComponent<Rigidbody2D>();
        PickRandomDirection();
    }

    IEnumerator SpawnCoRutine(float waitTime)
    {
        yield return new WaitForSeconds(waitTime);

        if (itemPrefab == null || itemPrefab.Length == 0)
        {
            Debug.LogWarning("SpawnManager: 'itemPrefab' no tiene prefabs asignados. No se puede instanciar.");
        }
        else
        {
            int index = Random.Range(0, itemPrefab.Length);
            var prefab = itemPrefab[index];
            if (prefab != null)
            {
                var spawned = Instantiate(prefab, transform.position, Quaternion.identity);
                if (itemLifetime > 0f)
                {
                    Destroy(spawned, itemLifetime);
                }
            }
        }

        StartCoroutine(SpawnCoRutine(Random.Range(minTime, maxTime)));
    }

    // Update is called once per frame
    void Update()
    {
        dirTimer += Time.deltaTime;
        if (dirTimer >= directionChangeInterval)
        {
            PickRandomDirection();
        }

        if (usePhysics && rb != null && rb.bodyType == RigidbodyType2D.Dynamic)
        {
            rb.linearVelocity = moveDir * moveSpeed;
        }
        else
        {
            transform.Translate((Vector3)(moveDir * moveSpeed * Time.deltaTime), Space.World);
        }
    }

    private void PickRandomDirection()
    {
        moveDir = Random.insideUnitCircle;
        if (moveDir.sqrMagnitude < 0.0001f)
        {
            moveDir = Vector2.right;
        }
        moveDir.Normalize();
        dirTimer = 0f;
    }

    private void ReflectDirection(Vector2 normal)
    {
        moveDir = Vector2.Reflect(moveDir, normal).normalized;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.contacts.Length > 0)
        {
            ReflectDirection(collision.contacts[0].normal);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // If using triggers as boundaries, approximate normal by direction to center
        var boundary = other.bounds;
        Vector3 closestPoint = boundary.ClosestPoint(transform.position);
        Vector2 normal = (Vector2)(transform.position - closestPoint);
        if (normal.sqrMagnitude > 0.0001f)
        {
            normal.Normalize();
            ReflectDirection(normal);
        }
    }
}
