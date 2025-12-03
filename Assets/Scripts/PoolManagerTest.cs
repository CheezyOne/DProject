using System.Collections;
using UnityEngine;
using Zenject;

public class PoolManagerTest : MonoBehaviour
{
    [SerializeField] private GameObject _testGameObject;
    [SerializeField] private float _spawnDelta;
    [SerializeField] private Transform _diSpawnPosition;
    [SerializeField] private Transform _singletonSpawnPosition;

    [Inject] private PoolManager _poolManager;

    private WaitForSeconds _spawnWait;

    private void Awake()
    {
        _spawnWait = new(_spawnDelta);
        StartCoroutine(DISpawnRoutine());
        StartCoroutine(SingletonSpawnRoutine());
    }

    //1) Singleton may not be initialized in Awake()
    //2) We could have made different pool systems with an interface. In order to change it in Singleton - we'd have to change every script using it. Here we need to change it in Installer
    private IEnumerator DISpawnRoutine()
    {
        while (true)
        {
            GameObject testGameObject = _poolManager.InstantiateObject(_testGameObject, _diSpawnPosition.position, Quaternion.identity, _diSpawnPosition);
            yield return _spawnWait;
            _poolManager.DestroyObject(testGameObject);
            yield return _spawnWait;
        }
    }

    private IEnumerator SingletonSpawnRoutine()
    {
        while (true)
        {
            GameObject testGameObject = PoolManagerSingleton.Instance.InstantiateObject(_testGameObject, _singletonSpawnPosition.position, Quaternion.identity, _singletonSpawnPosition);
            yield return _spawnWait;
            PoolManagerSingleton.Instance.DestroyObject(testGameObject);
            yield return _spawnWait;
        }
    }
}