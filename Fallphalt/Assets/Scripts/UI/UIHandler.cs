using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UIElements;
using static UnityEditor.Timeline.TimelinePlaybackControls;
public class UIHandler : MonoBehaviour
{
    [SerializeField] private TMP_Text controlText;

    // Update is called once per frame
    void Update()
    {
        if (controlText != null)
        {
            controlText.text = "WASD: Move Left Click: Attack Left Shift: Sprint";
            controlText.gameObject.SetActive(true);
            Destroy(controlText.gameObject, 3f);
        }
    }
}
