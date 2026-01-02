using TMPro;
using UnityEngine;

public class LockedRefund : MonoBehaviour
{
    private static powerUp powerUpData;
    private bool Available = false;
    [SerializeField]
    public TMP_Text ItemText;
    public int SlotNumber = 1;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ItemText = GetComponentInChildren<TMP_Text>();
    }

    // Update is called once per frame
    void Update()
    {
        if (SlotNumber + 1 <= ConnectionManager.UpgradesEquiped)
        {
            powerUpData = ConnectionManager.CURRENTpowerUps[SlotNumber];
            Available = true;
            ItemText.text = new string(powerUpData.name);
        }
        else
        {
            powerUpData = null;
            Available = false;
            ItemText.text = new string("Empty");
        }
    }
}
