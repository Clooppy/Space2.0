using System.Collections.Generic;
using UnityEngine;

public class pewpew : MonoBehaviour

{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [Space(50)]
    public GameObject player;
    public GameObject pelletPrefab;


    [Space(50)]
    public float bomb_timeToShoot = 3f;
    public GameObject bomb_prefab;
    public float bomb_forceForward = 5f;
    public float bomb_lifetime = .75f;
    public float bomb_speed;     //please note; also gets the the player and prefab variables auto : D

    [Space(50)]
    public bool break_isOn;
    [Range(0, 100)] public float break_strength;

    [Space(50)]
    public float speed = 1f;
    public float lifetime = .5f;
    public float timeToShoot = .25f;
    public bool unlimitedPierce = false;
    public int Bulletcount = 1;
    public List<string> AbilityList = new List<string>();



    [Header("private / debug")]
    private float timeSINCEShoot = 0f;
    private Rigidbody2D _rb;

    private Dictionary<string, object>  initialPewPew;







    void Awake()
    {
        initialPewPew = new Dictionary<string, object>();
        
        // Get all public instance fields
        var fields = this.GetType().GetFields();
        foreach (var field in fields)
        {
            initialPewPew[field.Name] = field.GetValue(this);
        }
        speed = 1f;
        lifetime = .5f;
        timeToShoot = .25f;
        unlimitedPierce = false;
        Bulletcount = 1;
}

    //////////////////////////////////////////////////////////////////////////////////////////////////////

    GameObject CreateDefaultPewPew(float deltaAngle)
    {
        GameObject newnew = Instantiate(pelletPrefab, transform.position, Quaternion.identity);



        // Step 1: Get direction to (0, 0)
        Vector3 direction = (transform.position - player.transform.position).normalized;

        // Step 2: Rotate to face that direction
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - 90f + deltaAngle;
        newnew.transform.rotation = Quaternion.Euler(0f, 0f, angle);

        speed = 25f;
        lifetime = .5f;
        timeToShoot = .25f;
        unlimitedPierce = false;
        Bulletcount = 1;

        newnew.GetComponent<bullet>().speed = speed * ConnectionManager.SpeedMult ;
        newnew.GetComponent<bullet>().lifeTime = lifetime * ConnectionManager.lifetimeMult;
        newnew.GetComponent<bullet>().unlimitedPierce = unlimitedPierce;
        newnew.GetComponent<bullet>().pierce += ConnectionManager.ADDpierce;
        newnew.transform.localScale *= ConnectionManager.scaleMult;
        newnew.GetComponent<bullet>().AbilityList = ConnectionManager.AbiltiesEquiped;



        return newnew;
    }





    //////////////////////////////////////////////////////////////////////////////////////////////////////


    void Update()
    {
        if (Input.GetKey(KeyCode.Space) && timeSINCEShoot >= timeToShoot/ConnectionManager.TimeToShootMult)
        {
            timeSINCEShoot = 0;

            for (int i = 0; i < Bulletcount + ConnectionManager.AddBullet; i++)
            {
                GameObject pewpew = CreateDefaultPewPew(Random.Range(-ConnectionManager.BulletSpread, ConnectionManager.BulletSpread));
            }

            Audio.playaudio("Shoot");


            SceenShake.ScreenShake(-1);
        }



        timeSINCEShoot += Time.deltaTime;
    }






    //////////////////////////////////////////////////////////////////////////////////////////////////////''



    public void CM_bombStart()
    {
        if (GetComponent<bombCREATER>() != null)
        {
            return;

            //gameObject.AddComponent<Bombmaker>();
        }


        bombCREATER bomb = gameObject.AddComponent(typeof(bombCREATER)) as bombCREATER;
        print("UwU x3 nuzzles");
        bomb.prefab = bomb_prefab;
        bomb.player = player;
        bomb.pelletGameObject = pelletPrefab;


        bomb.timeToShoot = bomb_timeToShoot;

        bomb.forceForward = bomb_forceForward;

        bomb.lifetime = bomb_lifetime;

        bomb.speed = bomb_speed;

        // this.enabled = false;
    }


    public void CM_bombUpdate()
    {
        bombCREATER bomb = GetComponent<bombCREATER>();
        bomb.timeToShoot = bomb_timeToShoot;

        bomb.forceForward = bomb_forceForward;

        bomb.lifetime = bomb_lifetime;

        bomb.speed = bomb_speed;
    }











    //////////////////////////////////////////////////////////////////////////////////////////////////////''




    public void CM_breakStart()
    {
        break_isOn = true;
        _rb = transform.root.GetComponent<Rigidbody2D>();
    }



    void LateUpdate()
    {
        // Brake if down arrow is held
        if (Input.GetKey(KeyCode.DownArrow) && break_isOn)
        {
            _rb.linearVelocity *= (100 - break_strength) / 100;
        }
    }




}
