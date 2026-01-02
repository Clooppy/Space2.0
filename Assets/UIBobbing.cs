using System.Net.Sockets;
using UnityEngine;
using UnityEngine.UIElements;

public class Bobbing : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public float BaseX = 0f;
    public float BaseY = 0f;
    public float BobIntsity = 1f;
    private float BobSeed = 0;
    public bool Anchored;
    public GameObject AnchoredObj;
    void Start()
    {
        BobSeed = Random.Range(1, 100);
        Vector3 position = transform.position;
        BaseY = position.y;
        BaseX = position.x;
        if (Anchored)
        {
            Transform parentobj = transform.parent;
            foreach (Transform Child in parentobj.transform) 
            {
                if (Child.CompareTag("Anchor"))
                {
                    AnchoredObj = Child.gameObject;
                }
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (!Anchored)
        {
            transform.position = new Vector2(BaseX, (Mathf.Sin(Time.time + BobSeed) / 5) * BobIntsity + BaseY);
        }
        else
        {
            transform.position = new Vector2(BaseX + AnchoredObj.transform.localPosition.x, (Mathf.Sin(Time.time + BobSeed) / 5) * BobIntsity + BaseY +AnchoredObj.transform.localPosition.y);
        }
    }
}
