using TMPro;
using UnityEngine;

public class DashUnlock : MonoBehaviour
{
    [SerializeField] private TMP_Text winText;

    private bool collected;

    private void Start()
    {
        if (winText != null)
        {
            winText.gameObject.SetActive(false);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (collected)
        {
            return;
        }

        MovementRegular movement =
            other.GetComponentInParent<MovementRegular>();

        if (movement == null)
        {
            return;
        }

        collected = true;

        movement.UnlockDash();

        if (winText != null)
        {
            winText.text = "Dash Unlocked! Press Q to use";
            winText.gameObject.SetActive(true);
            Destroy(winText.gameObject, 3f);
        }

        Destroy(gameObject);
    }
}
