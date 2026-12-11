using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(CircleCollider2D))]
public sealed class Projectile : MonoBehaviour
{
    [SerializeField, Min(0.1f)] private float lifetime = 2.5f;

    private Rigidbody2D body;
    private int damage;
    private bool initialized;
    private bool hostile;
    public bool Hostile => hostile;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
    }

    public void Launch(Vector2 direction, float speed, int damageAmount, bool hitsPlayer = false)
    {
        damage = Mathf.Max(1, damageAmount);
        hostile = hitsPlayer;
        if (hostile) GetComponent<SpriteRenderer>().color = new Color(1f, 0.25f, 0.65f);
        initialized = true;
        transform.up = direction.normalized;
        body.linearVelocity = direction.normalized * speed;
        Destroy(gameObject, lifetime);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!initialized)
            return;

        Health target = other.GetComponentInParent<Health>();
        if (target == null)
        {
            if (!other.isTrigger && other.GetComponent<Projectile>() == null)
            {
                initialized = false;
                Destroy(gameObject);
            }
            return;
        }
        PlayerController player = target.GetComponent<PlayerController>();
        if (hostile != (player != null))
            return;

        initialized = false;
        if (player != null) player.ReceiveContactDamage(damage);
        else target.ApplyDamage(damage);
        Destroy(gameObject);
    }
}
