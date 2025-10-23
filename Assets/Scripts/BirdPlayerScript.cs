using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class BirdPlayerScript : MonoBehaviour
{
    [Header("Planet")]
    public Transform planet;
    public float planetRadius = 25f;
    public Vector3 worldAxis = Vector3.up;
    public PlanetSpinner spinner;

    [Header("Side movement")]
    public float sideSpeedDeg = 120f;        // degrees/sec around the planet

    [Header("Jump (radial)")]
    public float groundClearance = 0.33f;    // base height above the surface (min)
    public float jumpHeight = 2f;            // how high a tap lifts you (in world units)
    public float gravity = 9.81f;            // inward acceleration (positive value)
    public float radialDamping = 1.5f;       // light damping for smooth arcs

    // [Header("Movement")]
    // public float moveSpeed = 8f;
    // public float jumpHeight = 5f;
    // public float gravity = 9.81f; 
    // private bool isGrounded;

    // [Header("Grounding")]
    // public float groundClearance = 0.05f;

    [Header("Animation / Logic")]
    public Animator anim;
    public LogicScript logic;

    // private CharacterController controller;
    // private Vector3 velocity;
    // private Vector3 radialVel; 
    private bool isAlive;

    // internal radial state (scalar, outward is positive)
    float radialVel = 0f;                    // m/s along the surface normal
    float altitude = 0f;                     // extra height above surface beyond clearance

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // controller = GetComponent<CharacterController>();
        if (!logic) logic = GameObject.FindGameObjectWithTag("Logic").GetComponent<LogicScript>();
        if (anim) anim.Play("Fly");

        altitude = 0f;
        SnapToSurface();
        AlignToSurface();
        isAlive = true;
    }

    void Update()
    {

        float dt = Time.deltaTime;

        // --- SIDE-ONLY (strafe): rotate around the local normal at the bird
        Vector3 n = (transform.position - planet.position).normalized;
        float input = Input.GetAxis("Horizontal"); // A/D or arrows
        float sideAngle = input * sideSpeedDeg * dt;
        if (Mathf.Abs(sideAngle) > Mathf.Epsilon)
        {
            transform.RotateAround(planet.position, n, sideAngle);
        }

        // --- JUMP (radial)
        if (Input.GetKeyDown(KeyCode.Space) && isAlive)
        {
            float v = Mathf.Sqrt(2f * Mathf.Abs(gravity) * Mathf.Max(0f, jumpHeight));
            radialVel += v; // outward impulse
        }

        radialVel -= Mathf.Abs(gravity) * dt;   // inward pull
        altitude  += radialVel * dt;

        if (altitude < 0f)
        {
            altitude = 0f;
            if (radialVel < 0f) radialVel = 0f; // cancel inward on contact
        }

        radialVel -= radialVel * radialDamping * dt;

        // --- APPLY POSITION at constant radius + clearance + altitude
        n = (transform.position - planet.position).normalized;
        float r = planetRadius + groundClearance + altitude;
        transform.position = planet.position + n * r;

        // --- ORIENT to face the running direction from the planet spinner
        Vector3 A = (spinner ? spinner.CurrentAxisWorld : Vector3.up).normalized;
        if (A.sqrMagnitude < 1e-6f) A = Vector3.up;

        Vector3 forwardRun = -Vector3.Cross(A, n); // ground moves toward bird along this
        if (forwardRun.sqrMagnitude < 1e-6f)
            forwardRun = Vector3.ProjectOnPlane(transform.forward, n).normalized;

        transform.rotation = Quaternion.LookRotation(forwardRun.normalized, n);
    }

    void SnapToSurface()
    {
        Vector3 dir = transform.position - planet.position;
        if (dir.sqrMagnitude < 1e-6f) dir = Vector3.up;
        dir.Normalize();
        float r = planetRadius + groundClearance + altitude;
        transform.position = planet.position + dir * r;
    }

    void AlignToSurface()
    {
        Vector3 normal = (transform.position - planet.position).normalized;
        Vector3 forwardTangent = Vector3.Cross(worldAxis.normalized, normal);
        if (forwardTangent.sqrMagnitude < 1e-6f)
            forwardTangent = Vector3.ProjectOnPlane(transform.forward, normal).normalized; // fallback

        transform.rotation = Quaternion.LookRotation(forwardTangent.normalized, normal);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (isAlive) {
            anim.Play("Dead");
            logic.gameOver();
            isAlive = false;
        }
    }

    void OnValidate()
    {
        planetRadius = Mathf.Max(0f, planetRadius);
        groundClearance = Mathf.Max(0f, groundClearance);
        jumpHeight = Mathf.Max(0f, jumpHeight);
        gravity = Mathf.Abs(gravity);
        radialDamping = Mathf.Max(0f, radialDamping);
    }
}
