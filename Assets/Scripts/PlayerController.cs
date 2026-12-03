using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class PlayerController : MonoBehaviour
{
    // Rigidbody of the player.
    private Rigidbody rb;

    // Variable to keep track of collected "PickUp" objects.
    private int count;

    // Movement along X and Y axes.
    private float movementX;
    private float movementY;

    // Speed at which the player moves.
    public float speed = 0;

    // UI text component to display count of "PickUp" objects collected.
    public TextMeshProUGUI countText;

    // UI object to display winning text.
    public GameObject winTextObject;

    // Total number of "PickUp" objects needed to win.
    public int totalPickUps = 12;

    // ---- Modification: Speed Boost pickup ----
    // Speed multiplier while the boost is active.
    public float boostMultiplier = 1.8f;

    // How long the boost lasts (seconds).
    public float boostDuration = 5f;

    // UI text shown while the boost is active.
    public TextMeshProUGUI boostText;

    // Remaining boost time.
    private float boostTimeLeft;

    // Start is called before the first frame update.
    void Start()
    {
        // Get and store the Rigidbody component attached to the player.
        rb = GetComponent<Rigidbody>();

        // Initialize count to zero.
        count = 0;

        // Update the count display.
        SetCountText();

        // Initially set the win text to be inactive.
        winTextObject.SetActive(false);

        // Hide boost text at start.
        if (boostText != null) boostText.gameObject.SetActive(false);
    }

    // This function is called when a move input is detected.
    void OnMove(InputValue movementValue)
    {
        // Convert the input value into a Vector2 for movement.
        Vector2 movementVector = movementValue.Get<Vector2>();

        // Store the X and Y components of the movement.
        movementX = movementVector.x;
        movementY = movementVector.y;
    }

    // Update handles the boost countdown.
    void Update()
    {
        if (boostTimeLeft > 0f)
        {
            boostTimeLeft -= Time.deltaTime;

            if (boostText != null)
            {
                if (boostTimeLeft > 0f)
                    boostText.text = "Speed Boost! " + boostTimeLeft.ToString("0.0") + "s";
                else
                    boostText.gameObject.SetActive(false);
            }
        }
    }

    // FixedUpdate is called once per fixed frame-rate frame.
    void FixedUpdate()
    {
        // Create a 3D movement vector using the X and Y inputs.
        Vector3 movement = new Vector3(movementX, 0.0f, movementY);

        // Apply a multiplier while the boost is active.
        float currentSpeed = boostTimeLeft > 0f ? speed * boostMultiplier : speed;

        // Apply force to the Rigidbody to move the player.
        rb.AddForce(movement * currentSpeed);
    }

    void OnTriggerEnter(Collider other)
    {
        // Check if the object the player collided with has the "PickUp" tag.
        if (other.gameObject.CompareTag("PickUp"))
        {
            // Deactivate the collided object (making it disappear).
            other.gameObject.SetActive(false);

            // Increment the count of "PickUp" objects collected.
            count = count + 1;

            // Update the count display.
            SetCountText();
        }
        // Modification: Speed Boost pickup.
        else if (other.gameObject.CompareTag("SpeedBoost"))
        {
            other.gameObject.SetActive(false);
            boostTimeLeft = boostDuration;

            if (boostText != null)
            {
                boostText.gameObject.SetActive(true);
                boostText.text = "Speed Boost! " + boostDuration.ToString("0.0") + "s";
            }
        }
    }

    // Function to update the displayed count of "PickUp" objects collected.
    void SetCountText()
    {
        // Update the count text with the current count.
        countText.text = "Count: " + count.ToString();

        // Check if the count has reached or exceeded the win condition.
        if (count >= totalPickUps)
        {
            // Display the win text.
            winTextObject.SetActive(true);

            // Destroy the enemy GameObject.
            Destroy(GameObject.FindGameObjectWithTag("Enemy"));
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            // Destroy the current object
            Destroy(gameObject);

            // Update the winText to display "You Lose!"
            winTextObject.gameObject.SetActive(true);
            winTextObject.GetComponent<TextMeshProUGUI>().text = "You Lose!";

            if (boostText != null) boostText.gameObject.SetActive(false);
        }
    }
}
