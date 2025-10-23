using UnityEngine;

public class PipeDespawner : MonoBehaviour
{
    public Transform planet;
    public Camera cam;

    [Header("Behind-camera rule")]
    [Tooltip("Despawn when the pipe is this many degrees behind the camera direction.")]
    public float despawnBehindAngleDeg = 75f; // 30–60 feels good

    [Header("Never-seen rule")]
    [Tooltip("If the pipe has never been on screen after this many seconds, despawn it.")]
    public float neverSeenGraceSeconds = 0.5f;
    float neverSeenTimer = 0f;
    bool hasEverBeenVisible = false;

    Renderer[] rends;

    void Awake()
    {
        rends = GetComponentsInChildren<Renderer>(true);
    }

    void Update()
    {
        if (!planet || !cam) return;

        // --- 1) Despawn when sufficiently behind camera
        Vector3 pipeDir = (transform.position - planet.position).normalized;
        Vector3 camDir  = (cam.transform.position - planet.position).normalized;

        float dot = Vector3.Dot(camDir, pipeDir);
        // e.g. for 30°, cutoff = cos(180-30) = cos(150°) ≈ -0.866
        float behindCutoff = Mathf.Cos(Mathf.Deg2Rad * (180f - despawnBehindAngleDeg));

        if (dot < behindCutoff)
        {
            Destroy(gameObject);
            return;
        }

        // --- 2) Track visibility; if never seen within grace → despawn
        bool visible = IsVisible();
        if (visible)
        {
            hasEverBeenVisible = true;
            neverSeenTimer = 0f;
        }
        else if (!hasEverBeenVisible)
        {
            neverSeenTimer += Time.deltaTime;
            if (neverSeenTimer >= neverSeenGraceSeconds)
            {
                Destroy(gameObject);
                return;
            }
        }
    }

    bool IsVisible()
    {
        // Prefer renderer bounds for tall pipes; falls back to viewport point if no renderers
        if (rends != null && rends.Length > 0)
        {
            foreach (var r in rends)
                if (r && r.isVisible) return true; // true if visible by any camera
            return false;
        }
        else
        {
            Vector3 vp = cam.WorldToViewportPoint(transform.position);
            return vp.z > 0f && vp.x >= 0f && vp.x <= 1f && vp.y >= 0f && vp.y <= 1f;
        }
    }
}
