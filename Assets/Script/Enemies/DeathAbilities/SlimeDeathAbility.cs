using UnityEngine;

public class SlimeDeathAbility : MonoBehaviour, IDeathAbility
{
    [HideInInspector] public bool triggered
    {
        get
        {
            return activeAbility;
        }


    }

    private bool activeAbility = false;

    private int currentTile = 0;

    [SerializeField] private GameObject bSlimePrefab;

    private float newbiePushForce = 6;
    private float separationForce = 8.3333f;

    private void OnEnable()
    {
        activeAbility = false;
    }

    public void OnDeathAbility()
    {
        activeAbility = true;
        /*if(WaveManager.instance != null)
        {
            //Debug.Log(currentTile);
            if (currentTile == 0)
            {
                SpawnBaby(new Vector3(newbiePushForce, 0, 0));
                SpawnBaby(new Vector3(newbiePushForce, 0, -separationForce));
                //Debug.Log("One same, one below");
            }
            else if (currentTile == WaveManager.instance.spawnPoints.Count - 1)
            {
                SpawnBaby(new Vector3(newbiePushForce, 0, separationForce));
                SpawnBaby(new Vector3(newbiePushForce, 0, 0));
                //Debug.Log("One above, one same");
            }
            else
            {
                SpawnBaby(new Vector3(newbiePushForce, 0, separationForce));
                SpawnBaby(new Vector3(newbiePushForce, 0, -separationForce));
                Debug.Log("One above, one below");
            }
        }*/

        if (transform.position.z <= -4)
        {
            SpawnBaby(new Vector3(newbiePushForce, 0, separationForce));
            SpawnBaby(new Vector3(newbiePushForce, 0, 0));
        }
        else if (transform.position.z >= 4)
        {
            SpawnBaby(new Vector3(newbiePushForce, 0, 0));
            SpawnBaby(new Vector3(newbiePushForce, 0, -separationForce));
        }
        else
        {
            SpawnBaby(new Vector3(newbiePushForce, 0, separationForce));
            SpawnBaby(new Vector3(newbiePushForce, 0, -separationForce));
        }
    }

    private void SpawnBaby(Vector3 spawnPush)
    {
        GameObject newBaby = ObjectPool.pool.Create(bSlimePrefab, transform.position, Quaternion.identity);
        if (WaveManager.instance)
        {
            WaveSpawner.instance.BonusSpawn(newBaby);
        }
        if (newBaby.TryGetComponent<IMovement>(out IMovement move))
        {
            move.Push(spawnPush, true);
        }
    }

    public void SetTile(int newTile)
    {
        currentTile = newTile;
    }
}
