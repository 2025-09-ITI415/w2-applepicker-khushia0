using UnityEngine;

public class Apple : MonoBehaviour
{
    // Lowest Y position before the apple is considered "missed"
    public static float bottomY = -20f;

    void Update()
    {
        // Check if the apple has fallen below the bottomY threshold
        if (transform.position.y < bottomY)
        {
            // Destroy this Apple GameObject
            Destroy(this.gameObject);

            // Get a reference to the ApplePicker component on the Main Camera
            ApplePicker apScript = Camera.main.GetComponent<ApplePicker>();

            // Call the AppleMissed() method on ApplePicker
            apScript.AppleMissed();
        }
    }
}
