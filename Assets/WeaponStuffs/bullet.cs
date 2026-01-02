using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class bullet : MonoBehaviour
{
    public float speed = 1f;
    public float lifeTime = .1f;
    public int pierce = 0;
    public bool unlimitedPierce = false;
    private int pierceCounter = 0;
    public List<string> AbilityList = new List<string>();
    public GameObject ExplosionOBJ;
    public GameObject Explosion;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Destroy(gameObject,lifeTime);
    }

    // Update is called once per frame
    void Update()
    {
        transform.position += transform.up * Time.deltaTime * speed;


    }




    public void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Astroid"))
        {
            pierceCounter++;
            if (!unlimitedPierce && pierceCounter >= pierce)
            {
                print(AbilityList);
                if (AbilityList.Contains("Explode"))
                {
                    Explosion = Instantiate(ExplosionOBJ, transform.position, Quaternion.identity);
                    Debug.Log("supme");
                }
                Destroy(gameObject);
            }
        }


    }
}
