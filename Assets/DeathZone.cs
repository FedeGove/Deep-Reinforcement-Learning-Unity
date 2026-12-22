using UnityEngine;

public class DeathZone : MonoBehaviour
{
    public LayerMask groundMask;
    private StickmanAgent agent;

    void Start()
    {
        agent = GetComponentInParent<StickmanAgent>();
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        // se collision.gameObject è sul layer Ground -> agent.Die()
        if ((groundMask.value & (1 << collision.gameObject.layer)) != 0)
        {
            agent.Die();
        }
    }
}