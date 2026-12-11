using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public sealed class CashPickup : MonoBehaviour
{
    [SerializeField, Min(0)] private int value = 5;
    [SerializeField, Min(0.1f)] private float collectionRadius = 0.45f;
    private ArenaLoop arenaLoop;
    private readonly object rewardSource = new object();

    public void Initialize(ArenaLoop loop, int amount)
    {
        arenaLoop = loop;
        value = Mathf.Max(0, amount);
        var circle = GetComponent<CircleCollider2D>();
        if (circle != null)
        {
            float multiplier = RunSession.Current?.ResolveStat(RunStat.PickupRange, 1f) ?? 1f;
            circle.radius = collectionRadius * Mathf.Clamp(multiplier, 0.1f, 5f) / Mathf.Max(0.01f, transform.lossyScale.x);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        PlayerController player = other.GetComponentInParent<PlayerController>();
        if (player != null && arenaLoop != null && arenaLoop.TryCollectCash(rewardSource, value))
            Destroy(gameObject);
    }
}
