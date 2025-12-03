using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using System;
using System.Collections;

public class PoolManager : MonoBehaviour
{
    [SerializeField] private Transform poolObjectsHolder = null;

    private List<ObjectPool> objectPools = new();
    private Dictionary<GameObject, Coroutine> activeCoroutines = new();

    private void OnDisable()
    {
        foreach (ObjectPool ObjectPool in objectPools)
        {
            ObjectPool.InactiveObjects.Clear();
        }

        foreach (var coroutine in activeCoroutines.Values)
        {
            if (coroutine != null)
            {
                StopCoroutine(coroutine);
            }
        }

        activeCoroutines.Clear();
    }

    public T InstantiateObject<T>(T objectToSpawn, Vector3 spawnPosition, Quaternion spawnRotation, Transform parent = null) where T : Component
    {
        GameObject prefab = objectToSpawn.gameObject;
        GameObject spawnedObject = InstantiateObject(prefab, spawnPosition, spawnRotation, parent);
        return spawnedObject.GetComponent<T>();
    }

    public GameObject InstantiateObject(GameObject prefab, Vector3 spawnPosition, Quaternion spawnRotation, Transform parent = null)
    {
        ObjectPool pool = null;

        foreach (ObjectPool objectPool in objectPools)
        {
            if (objectPool.PoolName == prefab.name)
            {
                pool = objectPool;
                break;
            }
        }

        if (pool == null)
        {
            pool = new ObjectPool() { PoolName = prefab.name };
            objectPools.Add(pool);
        }

        GameObject poolObject = pool.InactiveObjects.FirstOrDefault();
        GameObject spawnedObject;

        if (poolObject == null)
        {
            if (parent == null)
            {
                spawnedObject = Instantiate(prefab, spawnPosition, spawnRotation, poolObjectsHolder);
            }
            else
            {
                spawnedObject = Instantiate(prefab, spawnPosition, spawnRotation, parent);
            }
        }
        else
        {
            spawnedObject = poolObject;
            spawnedObject.transform.SetPositionAndRotation(spawnPosition, spawnRotation);
            pool.InactiveObjects.Remove(spawnedObject);
            spawnedObject.SetActive(true);
        }

        return spawnedObject;
    }

    public void DestroyObject(GameObject objectToReturn, float delay = 0)
    {
        if (objectToReturn == null || !objectToReturn.activeInHierarchy)
        {
            return;
        }

        if (activeCoroutines.ContainsKey(objectToReturn))
        {
            StopCoroutine(activeCoroutines[objectToReturn]);
            activeCoroutines.Remove(objectToReturn);
        }

        if (delay == 0)
        {
            ReturnObjectToPool(objectToReturn);
        }
        else
        {
            Coroutine coroutine = StartCoroutine(DestroyObjectRoutine(objectToReturn, delay));
            activeCoroutines[objectToReturn] = coroutine;
        }
    }

    private void ReturnObjectToPool(GameObject objectToReturn)
    {
        if (objectToReturn == null)
        {
            return;
        }

        string realObjectName = objectToReturn.name.Replace("(Clone)", "");
        ObjectPool pool = objectPools.FirstOrDefault(p => p.PoolName == realObjectName);

        if (pool == null)
        {
            Debug.LogWarning($"There's no pool for: {realObjectName}");
            Destroy(objectToReturn);
        }
        else
        {
            objectToReturn.SetActive(false);
            if (!pool.InactiveObjects.Contains(objectToReturn))
                pool.InactiveObjects.Add(objectToReturn);
        }
    }

    private IEnumerator DestroyObjectRoutine(GameObject objectToReturn, float delay)
    {
        yield return new WaitForSeconds(delay);

        if (activeCoroutines.ContainsKey(objectToReturn))
        {
            activeCoroutines.Remove(objectToReturn);
            ReturnObjectToPool(objectToReturn);
        }
    }
}

[Serializable]
public class ObjectPool
{
    public string PoolName;
    public List<GameObject> InactiveObjects = new();
}