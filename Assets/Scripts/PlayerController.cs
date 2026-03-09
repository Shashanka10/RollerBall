using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{
    // Speed at which the player moves.
    public float speed = 0;
    // UI text component to display count of "PickUp" objects collected.
    public TextMeshProUGUI countText;
    // UI object to display winning text.
    public GameObject winTextObject;

    public GameObject loseTextObject;

    public GameObject playAgainButton;

    // Rigidbody of the player.
    private Rigidbody rb;

    private int count;

    // Movement along X and Y axes.
    private float movementX;
    private float movementY;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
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
        loseTextObject.SetActive(false);
        playAgainButton.SetActive(false);
    }

    private void OnMove(InputValue movementValue)
    {
        // Convert the input value into a Vector2 for movement.
        Vector2 movementVector = movementValue.Get<Vector2>();
        // Store the X and Y components of the movement.
        movementX = movementVector.x;
        movementY = movementVector.y;
    }

    private void SetCountText()
    {
        countText.text = "Count: " + count.ToString();
         // Check if the count has reached or exceeded the win condition.
        if(count >= 9)
        {
            winTextObject.SetActive(true);
            Destroy(GameObject.FindGameObjectWithTag("Enemy"));     
            playAgainButton.SetActive(true);
        }
    }

    void FixedUpdate()
    {
        // Create a 3D movement vector using the X and Y inputs.
        Vector3 movement = new Vector3(movementX, 0.0f, movementY);
         // Apply force to the Rigidbody to move the player.
        rb.AddForce(movement * speed);
    }

    private void OnCollisionEnter(Collision collision)
    {
        // Check if the player collided with an object tagged "Enemy".
        if(collision.gameObject.CompareTag("Enemy"))
        {
            gameObject.SetActive(false);

            loseTextObject.SetActive(true);
            playAgainButton.SetActive(true);
        }
    }

    public void PlayAgain()
    {
        // Reload the current scene to restart the game.
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    private void OnTriggerEnter(Collider other)
    {
        // Check if the object the player collided with has the "PickUp" tag.
        if(other.gameObject.CompareTag("PickUp"))
        {
            // Deactivate the collided object (making it disappear).
            other.gameObject.SetActive(false);
            count++;
             // Update the count display.
            SetCountText();
        }
    }
}
