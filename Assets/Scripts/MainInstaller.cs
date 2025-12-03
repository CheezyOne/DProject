using UnityEngine;
using Zenject;

public class MainInstaller : MonoInstaller
{
    [SerializeField] private PoolManager _poolManager;

    public override void InstallBindings()
    {
        Container.Bind<PoolManager>().FromInstance(_poolManager).AsSingle();
    }
}