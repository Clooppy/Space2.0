using UnityEngine;

public class ExplosionScript : MonoBehaviour
{
    public float lifeTime = .1f;
    public float ExistedFor = 0;
    void Start()
    {
            ExistedFor = 0;
    }

    // Update is called once per frame
    void Update()
    {
        if (ExistedFor >= 1)
        {
            Destroy(gameObject);
        }
        transform.localScale = new Vector2(4 * Mathf.Sin(ExistedFor * 3), 4 * Mathf.Sin(ExistedFor*3));
        ExistedFor += Time.deltaTime * 3.14f;
    }
}
