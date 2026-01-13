using UnityEngine;

public class WingFlap : MonoBehaviour
{
    [Header("Wing Animation")]
    public float flapSpeed = 5f;
    public float flapAngle = 30f;
    public bool isLeftWing = true;

    private Vector3 originalLocalRotation;
    private bool shouldFlap = false;

    void Start()
    {
        originalLocalRotation = transform.localEulerAngles;
    }

    void Update()
    {
        // Check if ball has started moving (simple gameplay detection)
        BallController ball = FindObjectOfType<BallController>();
        if (ball != null)
        {
            Rigidbody2D ballRb = ball.GetComponent<Rigidbody2D>();
            shouldFlap = (ballRb != null && ballRb.gravityScale > 0f);
        }

        if (shouldFlap)
        {
            // Flap wings
            float flap = Mathf.Sin(Time.time * flapSpeed) * flapAngle;
            Vector3 newRotation = originalLocalRotation;
            newRotation.z = originalLocalRotation.z + flap;
            transform.localEulerAngles = newRotation;
        }
        else
        {
            // Keep wings still
            transform.localEulerAngles = originalLocalRotation;
        }
    }
}