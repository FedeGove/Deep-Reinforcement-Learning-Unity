using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public EvolutionManager manager;
    public float smooth = 5f;

    void LateUpdate()
    {
        StickmanAgent target = manager.GetFollowTarget();
        if (target == null) return;

        Vector3 pos = transform.position;
        pos.x = Mathf.Lerp(pos.x, target.rb.position.x, smooth * Time.deltaTime);
        transform.position = pos;
    }
}