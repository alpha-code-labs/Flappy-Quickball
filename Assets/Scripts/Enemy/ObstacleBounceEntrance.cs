using UnityEngine;
using System.Collections;

public class ObstacleBounceEntrance : MonoBehaviour
{
    [Header("Bounce Settings")]
    public float bounceHeight = 2f;
    public float bounceDuration = 0.8f;
    public int numberOfBounces = 2;
    public AnimationCurve bounceCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);

    [Header("Scale Animation")]
    public bool useScaleAnimation = false;
    public float startScale = 1f;
    public float overshootScale = 1f;
    public float finalScale = 1f;

    protected Vector3 finalPosition;
    protected Vector3 startPosition;
    protected Vector3 originalScale;
    private bool animationComplete = false;

    void Start()
    {
        StartBounceAnimation();
    }

    public void StartBounceAnimation()
    {
        // Store final position and calculate start position
        finalPosition = transform.position;
        startPosition = new Vector3(finalPosition.x, finalPosition.y - bounceHeight, finalPosition.z);
        originalScale = transform.localScale;

        // Set initial state
        transform.position = startPosition;
        if (useScaleAnimation)
        {
            transform.localScale = originalScale * startScale;
        }

        // Start the bounce animation
        StartCoroutine(BounceAnimation());
    }

    IEnumerator BounceAnimation()
    {
        float elapsedTime = 0f;

        while (elapsedTime < bounceDuration)
        {
            float progress = elapsedTime / bounceDuration;

            // Position animation with multiple bounces
            float bounceProgress = Mathf.Sin(progress * Mathf.PI * numberOfBounces) * (1 - progress);
            float currentHeight = Mathf.Lerp(0, bounceHeight, bounceCurve.Evaluate(progress));

            Vector3 currentPos = Vector3.Lerp(startPosition, finalPosition, progress);
            currentPos.y += bounceProgress * (bounceHeight * 0.5f);
            transform.position = currentPos;

            // Scale animation
            if (useScaleAnimation)
            {
                float scaleProgress = bounceCurve.Evaluate(progress);
                float currentScale;

                if (progress < 0.7f)
                {
                    // Scale up with overshoot
                    currentScale = Mathf.Lerp(startScale, overshootScale, scaleProgress / 0.7f);
                }
                else
                {
                    // Scale back to normal
                    currentScale = Mathf.Lerp(overshootScale, finalScale, (scaleProgress - 0.7f) / 0.3f);
                }

                transform.localScale = originalScale * currentScale;
            }

            elapsedTime += Time.deltaTime;
            yield return null;
        }

        // Ensure final position and keep original scale
        transform.position = finalPosition;
        transform.localScale = originalScale; // Keep the original scale you set manually

        animationComplete = true;
        OnAnimationComplete();
    }

    protected virtual void OnAnimationComplete()
    {
        // Override this in derived classes if needed
        Debug.Log($"Bounce animation completed for {gameObject.name}");

        // Enable any components that should be active after animation
        EnableObstacleComponents();
    }

    void EnableObstacleComponents()
    {
        // Enable collider after animation completes
        Collider2D col = GetComponent<Collider2D>();
        if (col != null)
        {
            col.enabled = true;
        }

        // Enable any movement scripts
        ObstacleMover mover = GetComponent<ObstacleMover>();
        if (mover != null)
        {
            mover.enabled = true;
        }

        SideObstacleMover sideMover = GetComponent<SideObstacleMover>();
        if (sideMover != null)
        {
            sideMover.enabled = true;
        }
    }

    public bool IsAnimationComplete()
    {
        return animationComplete;
    }
}

// Extension for different bounce types
public class GroundBounceEntrance : ObstacleBounceEntrance
{
    [Header("Ground Bounce Settings")]
    public float groundY = -5f; // Where the "ground" is

    void Start()
    {
        // Override start position to come from ground
        finalPosition = transform.position;
        startPosition = new Vector3(finalPosition.x, groundY, finalPosition.z);
        bounceHeight = finalPosition.y - groundY;

        StartBounceAnimation();
    }
}

public class DropBounceEntrance : ObstacleBounceEntrance
{
    [Header("Drop Bounce Settings")]
    public float dropHeight = 3f;
    public float gravity = 9.8f;

    void Start()
    {
        // Override to drop from above
        finalPosition = transform.position;
        startPosition = new Vector3(finalPosition.x, finalPosition.y + dropHeight, finalPosition.z);

        StartCoroutine(DropAnimation());
    }

    IEnumerator DropAnimation()
    {
        float fallTime = Mathf.Sqrt(2 * dropHeight / gravity);
        float elapsedTime = 0f;

        Vector3 velocity = Vector3.zero;

        while (elapsedTime < fallTime || transform.position.y > finalPosition.y)
        {
            // Apply gravity
            velocity.y -= gravity * Time.deltaTime;
            transform.position += velocity * Time.deltaTime;

            // Bounce when hitting target
            if (transform.position.y <= finalPosition.y && velocity.y < 0)
            {
                velocity.y = -velocity.y * 0.6f; // Bounce with energy loss
                Vector3 pos = transform.position;
                pos.y = finalPosition.y;
                transform.position = pos;

                // Stop bouncing when velocity is too small
                if (Mathf.Abs(velocity.y) < 1f)
                {
                    break;
                }
            }

            elapsedTime += Time.deltaTime;
            yield return null;
        }

        // Settle to final position
        transform.position = finalPosition;
        OnAnimationComplete();
    }
}