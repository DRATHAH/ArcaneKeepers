using UnityEngine;
using UnityEngine.SceneManagement;

public class LossTrigger : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.tag == "Enemy")
        {
            if (SceneManager.GetActiveScene().name.Equals("Endless"))
            {
                WinLossManager.instance.SetFocus(other.bounds.center);
                EndlessWave.instance.EndGame();
            }
            else
            {
                WinLossManager.instance.SetFocus(other.bounds.center);
                WinLossManager.instance.loser = true;
            }
        }
    }
}
