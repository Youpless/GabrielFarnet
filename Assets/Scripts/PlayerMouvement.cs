using UnityEngine;

public class PlayerMouvement : MonoBehaviour
{
    private Rigidbody rb;
    private float HorizontalMovement;
    private float VerticalMovement;
    private Vector3 mouvement;

    [Header("Movement Settings")]
    [SerializeField] private float speed = 14f;

    private float speedBoostMultiplier = 1f;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        HorizontalMovement = Input.GetAxis("Horizontal");
        VerticalMovement = Input.GetAxis("Vertical");
        mouvement = new Vector3(HorizontalMovement, 0.0f, VerticalMovement);
        mouvement.Normalize();
        mouvement *= speed * speedBoostMultiplier;
        mouvement.y = rb.linearVelocity.y;

        if (rb != null)
        {
            rb.linearVelocity = mouvement;
        }
        else
        {
            Debug.LogError("No Rigidbody attached !");
        }
    }

    public void ApplySpeedBoost(float multiplier)
    {
        speedBoostMultiplier = multiplier;
    }

    public void RemoveSpeedBoost()
    {
        speedBoostMultiplier = 1f;
    }
}
