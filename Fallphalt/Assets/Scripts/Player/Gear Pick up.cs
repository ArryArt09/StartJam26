using TMPro;
using UnityEngine;

public class GearPickup : MonoBehaviour
{
    [SerializeField] private TMP_Text winText;

    private bool collected;

    private void OnTriggerEnter2D(Collider2D other)
    {
        GameObject player = other.transform.root.gameObject;

        if (collected || !player.CompareTag("Player"))
        {
            return;
        }

        collected = true;

        Debug.Log("Gear Picked Up");

        if (winText != null)
        {
            winText.text = "Gear Picked Up, You Win!";
            winText.gameObject.SetActive(true);
            Destroy(winText.gameObject, 3f);
        }

        // Hide the player and end the game
        player.SetActive(false);

        // Remove the gear
        Destroy(gameObject);
    }
}
