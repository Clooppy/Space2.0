using System.Buffers.Text;
using TMPro;
using UnityEngine;
using Random = UnityEngine.Random;

public class Purchaseable : MonoBehaviour
{
    //-----------------------------
    //def global vars
    //replace Temp Vars with Real Vars
    [Header("General")]
    public bool TopOrBottom = false;

    [Header("Stuffs")]
    public TMP_Text PriceText;
    public ParticleSystem CanBuyParts;
    public powerUp powerUpData;
    public TMP_Text Signtext;

    [Header("private stuffs")] //not shown
    private float jiggleReducer = 0;
    private float ExpandedSize = 0;
    private float basesizeX = 0;
    private float basesizeY = 0;
    private float baseX = 0;
    private float baseY = 0;
    private float MovingY = 0;
    byte baseR = 0;
    byte baseG = 0;
    byte baseB = 0;
    public bool Canbuy = false;
    private bool Sold = false;
    private bool PartsPlaying = false;
    public int temprarity = 0;
    public int temprarity2 = 0;
    public int MaxEquips = 3;


    //---------------------------------------------------------Start down
    void Start()
    {
        powerUpData = new powerUp();



        Transform parentTransform = transform.parent;
        Signtext = transform.parent.transform.parent.Find("sign text").GetComponent<TMP_Text>();
        PriceText = transform.parent.GetComponentInChildren<TMP_Text>();
        basesizeX = transform.localScale.x;
        basesizeY = transform.localScale.y;
        baseX = transform.position.x;
        baseY = transform.position.y;
        if  (TopOrBottom)
        {
            temprarity = Random.Range(9, 17);
        }
        else
        {
            temprarity = Random.Range(0, 15); 
        }


        if (temprarity <= 7)
        {
            temprarity2 = 0;
        }
        else if (temprarity <= 12)
        {
            temprarity2 = 1;
        }
        else if (temprarity <= 15)
        {
            
            temprarity2 = 2;
        }
        else
        {
            temprarity2 = 3;
        }
        powerUpData = ConnectionManager.GetRandomAbilOfRarity(temprarity2);

        if (temprarity2 is 0)
        {
            baseR = 136;
            baseG = 255;
            baseB = 0;
            powerUpData.price = 000;
        }
        else if (temprarity2 is 1)
        {
            baseR = 0;
            baseG = 215;
            baseB = 255;
            powerUpData.price = 2000;
        }
        else if (temprarity2 is 2)
        {
            baseR = 170;
            baseG = 0;
            baseB = 255;
            powerUpData.price = 4500;
        }
        else if (temprarity2 is 3)
        {
            baseR = 255;
            baseG = 170;
            baseB = 0;
            powerUpData.price = 9000;

        }

        PriceText.text = new string(" $" + powerUpData.price);

        CanBuyParts.startColor = new Color32(baseR, baseG, baseB, 50);
        CanBuyParts.startLifetime = .5f;
        CanBuyParts.Play(true);
        PartsPlaying = true;

    }
    //---------------------------------------------------------Start up
    //effects when hover over
    void OnMouseOver()
    {
        if (MaxEquips > ConnectionManager.UpgradesEquiped)
        {

            if (Canbuy)
            {
                jiggleReducer = jiggleReducer + 10;
                ExpandedSize = ExpandedSize + 1;
                CanBuyParts.startLifetime = 1f;
                CanBuyParts.startColor = new Color32(baseR, baseG, baseB, 200);
                Signtext.text = new string("" + powerUpData.name + " - " + powerUpData.summary);
               
            }
        }
    }
    private void OnMouseExit()
    {
        CanBuyParts.startLifetime = .5f;
        CanBuyParts.startColor = new Color32(baseR, baseG, baseB, 50);
    }
    //-----------------------------
    //purchase effects
    private void OnMouseDown()
    {
        if (MaxEquips > ConnectionManager.UpgradesEquiped)
        {
            if (ConnectionManager.CURRENTscore >= powerUpData.price)
            {
                if (!Sold)
                {

                    Sold = true;
                    ConnectionManager.AddPowerUp(powerUpData.name);
                    ConnectionManager.TrueADDpierce += powerUpData.PierceAdd;
                    ConnectionManager.TrueSpeedMult += powerUpData.SpeedAdd;
                    ConnectionManager.TruescaleMult +=powerUpData.SizeAdd;
                    ConnectionManager.TrueTimeToShootMult += powerUpData.TimeToShootAdd;
                    ConnectionManager.TruelifetimeMult += powerUpData.LifetimeAdd;
                    ConnectionManager.TrueAddBullet += powerUpData.AddBullet;
                    ConnectionManager.TrueBulletSpread +=powerUpData.BulletSpread;



                    CanBuyParts.Stop();
                    PartsPlaying = false;
                    ConnectionManager.CURRENTscore -= powerUpData.price;
                    ConnectionManager.UpgradesEquiped++;

                    ConnectionManager.ClampStats();
                }
            }
        }

    }
    //---------------------------------------------------------updates down
    void Update()
    {
        //Checks if its purchasable
        if (ConnectionManager.CURRENTscore >= powerUpData.price)
        {
            Canbuy = true;
        }
        else
        {
            Canbuy = false;
        }
        if (Sold)
        {
            Canbuy = false;
            if (TopOrBottom)
            {
                MovingY += 20 * Time.deltaTime * Mathf.Abs(Mathf.Cos(MovingY / 4));
            }
            else
            {
                MovingY -= 20 * Time.deltaTime * Mathf.Abs(Mathf.Cos(MovingY / 4));
            }

            MovingY = Mathf.Clamp(MovingY, -10, 60);
            transform.position = new Vector2(baseX, baseY + MovingY);
        }
        //-----------------------------
        // Particle Emmitter
        if (!Canbuy)
        {
            CanBuyParts.Stop(true);
            // Debug.Log("suppose to stop parts");
            PartsPlaying = false;
        }
        else if (!PartsPlaying) 
        {
            CanBuyParts.Play(true);
            // Debug.Log("suppose to play parts");
            PartsPlaying = true;
        }
        //-----------------------------
        //appling hover effects
        transform.rotation = Quaternion.Euler(0, 0, Mathf.Sin(Time.time * 3) * jiggleReducer / 5);
        transform.localScale = new Vector3(basesizeX + ExpandedSize / 20, basesizeY + ExpandedSize / 10);
        if (jiggleReducer >= .5)
        {
            jiggleReducer = jiggleReducer - 1;
        }
        if (jiggleReducer >= 60)
        {
            jiggleReducer = 60;
        }
        if (ExpandedSize >= 1)
        {
            ExpandedSize = ExpandedSize - .5f;
        }
        if (ExpandedSize >= 10)
        {
            ExpandedSize = 10;
        }
        //-----------------------------
    }
    //---------------------------------------------------------updates up






}
