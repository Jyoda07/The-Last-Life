using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class StaminaHUD : MonoBehaviour
{
    [Header("Referrences")]
    [SerializeField] private PlayerMovement playermovement;
    [SerializeField] private Transform segmentsContainer;
    [SerializeField] private TMP_Text staminaValue;
    [SerializeField] private TMP_Text staminaStatus;

    [Header("Colors")]
    [SerializeField] private Color activeColor = new Color(0.71f, 0.54f, 0.26f);
    [SerializeField] private Color inactiveColor = new Color(0.19f, 0.23f, 0.20f);
    [SerializeField] private Color criticalColor = new Color(0.73f, 0.35f, 0.31f);

    private Image[] segments;

    private void Awake()
    {
        int count = segmentsContainer.childCount;
        segments = new Image[count];

        for (int i=0; i< count; i++)
        {
            segments[i] =
                segmentsContainer.GetChild(i).GetComponent<Image>();
        }
    }

    private void Update()
    {
        float stamina = playermovement.NormalizedStamina;
        int activeSegments = Mathf.CeilToInt(stamina * segments.Length);

        for (int i=0; i< segments.Length;i++)
        {
            segments[i].color = i < activeSegments ? activeColor : inactiveColor;
        }

        int percentage = Mathf.RoundToInt(stamina * 100f);
        staminaValue.text = percentage.ToString("00") + "%";

        if (stamina > 0.6f)
            {
            staminaStatus.text = "NOMINAL";
            staminaStatus.color = activeColor;
            }
        else if (stamina > 0.25f)
        {
            staminaStatus.text = "LOW";
            staminaStatus.color = activeColor;
        }
        else
        {
            staminaStatus.text = "CRITICAL";
            staminaStatus.color = criticalColor;
        }

    }
}