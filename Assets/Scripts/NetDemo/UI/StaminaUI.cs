using TMPro;
using UnityEngine;

public class StaminaUI : MonoBehaviour
{
    [SerializeField] TMP_Text text;

    private void Update()
    {
        if (NetRBController.LocalController == null)
        {
            text.text = "No stamina found";
            return;
        }

        text.text = NetRBController.LocalController.stamina.ToString();
    }
}
