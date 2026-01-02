using NUnit.Framework;
using System.Threading;
using TMPro;
using UnityEditor.UI;
using UnityEngine;

public class Refund : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    private bool Available = false;
    [SerializeField]
    public static powerUp powerUpData;
    public TMP_Text ItemText;
    public int SlotNumber = 1;
    private float Basex = 0f;
    private float Basey = 0f;
    private float Movingx = 0;
    private bool JustBought = false;
    void Start()
    {
        ItemText  = GetComponentInChildren <TMP_Text>();
        Basex = transform.position.x;
        Basey = transform.position.y;
        if (SlotNumber + 1 > ConnectionManager.UpgradesEquiped)
        {
            Movingx = -10;
        }
    }

    private void OnMouseDown()
    {
        if (Available)
        {


            Available = false;

            powerUpData = ConnectionManager.CURRENTpowerUps[SlotNumber];
            ConnectionManager.UpgradesEquiped--;

            ConnectionManager.TrueSpeedMult -= powerUpData.SpeedAdd;
            ConnectionManager.TruescaleMult -= powerUpData.SizeAdd;
            ConnectionManager.TrueTimeToShootMult -= powerUpData.TimeToShootAdd;
            ConnectionManager.TruelifetimeMult -=powerUpData.LifetimeAdd;
            ConnectionManager.TrueAddBullet -= powerUpData.AddBullet;
            ConnectionManager.TrueBulletSpread -=powerUpData.BulletSpread;
            ConnectionManager.TrueADDpierce -= powerUpData.PierceAdd;


            ConnectionManager.CURRENTpowerUps.RemoveAt(SlotNumber);

            ConnectionManager.ClampStats();

        }
    }
    void Update()
    {
        if (SlotNumber + 1  <= ConnectionManager.UpgradesEquiped)
        {
            powerUpData = ConnectionManager.CURRENTpowerUps[SlotNumber];
            ItemText.text = new string(powerUpData.name);
            if (SlotNumber + 1 == ConnectionManager.UpgradesEquiped)
            {
                Available = true;
            }
            else
            {
                Available = false;
            }
            if (!JustBought) 
            {

            }
            JustBought = true;
            Movingx += 10 * Time.deltaTime * Mathf.Abs(Mathf.Sin(Movingx/4));
        }
        else
        {
            //powerUpData = null;
            Available = false;
            JustBought = false;
            Movingx -= 20 * Time.deltaTime * Mathf.Abs(Mathf.Cos(Movingx/4));
        }
        Movingx = Mathf.Clamp(Movingx, -8, 0);
        transform.position = new Vector2(Basex + Movingx, Basey);
    }
}
