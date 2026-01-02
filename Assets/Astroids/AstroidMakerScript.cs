using System.Collections.Generic;
using NUnit.Framework;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;

public class AstroidMakerScript : MonoBehaviour
{

    [SerializeField, Header("General")]
    private float timeToSpawn = 10f;
    [SerializeField]
    private List<Vector3> twoPointsToDefPlace = new List<Vector3>();
    [SerializeField]
    private float forceAmount = 1;

    [UnityEngine.Range(0, 100)] public float randomSize = 50f;


    [SerializeField]
    public GameObject Big;
    public GameObject Medium;
    public GameObject Small;


    [SerializeField, Header("Debug bc I'm DUM DUM"), Space(20)]
    private float timeSinceSpawn = 0;

    public int count = 0;
    private float TimeSinceSpawn = 0;




    void SPAWNTHINGY()
    {
        Vector3 startPoint = twoPointsToDefPlace[0];
        Vector2 endPoint = twoPointsToDefPlace[1];

        int side = (int)Mathf.Floor(Random.Range(0, 3));
        float randomLerp = Random.Range(0, 100) / 100f;
        //print(randomLerp);

        Vector3 newPos = Vector3.zero;

        switch (side)
        {
            case 0:
                newPos.y = startPoint.y;
                break;
            case 1:
                newPos.x = endPoint.x;
                break;
            case 2:
                newPos.y = endPoint.y;
                break;
            case 3:
                newPos.y = endPoint.x;
                break;
        }

        if (newPos.x == 0)
        {
            newPos.x = Mathf.Lerp(startPoint.x, endPoint.x, randomLerp);
        }
        else if (newPos.y == 0)
        {
            newPos.y = Mathf.Lerp(startPoint.y, endPoint.y, randomLerp);
        }


        GameObject newAstroid = Instantiate(Big, newPos, Quaternion.identity);


        float randomScale = (Random.Range(-randomSize, randomSize) / 100) + 1;
        newAstroid.transform.localScale = new Vector3(newAstroid.transform.localScale.x * randomScale,
                                                      newAstroid.transform.localScale.y * randomScale,
                                                      newAstroid.transform.localScale.z * randomScale);



        newAstroid.GetComponent<AstroidLocalObj>().randomSize = randomSize;
    } 



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        for (int i = 0; i < 3 + (ConnectionManager.round * 2); i++)
        {
            SPAWNTHINGY();
        }
    }

    // Update is called once per frame
    void Update()
    {
        TimeSinceSpawn = TimeSinceSpawn + Time.deltaTime;
        if (TimeSinceSpawn >= 10 - Mathf.Clamp(ConnectionManager.round,0,6))
        {
            for (int i = 0; i < 3 + (ConnectionManager.round * 2); i++)
            {
                SPAWNTHINGY();
            }
            TimeSinceSpawn = 0;;
        }
    }
}
