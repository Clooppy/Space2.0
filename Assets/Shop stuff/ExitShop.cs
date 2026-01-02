using UnityEngine;
using UnityEngine.SceneManagement;

public class ExitShop : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }


    private void OnMouseDown()
    {
        ConnectionManager.round += 1;
        SceneManager.LoadScene("Gameplay");

    }
    void Update()
    {
        
    }
}
