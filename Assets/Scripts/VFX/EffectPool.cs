using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;
using UnityEngine.SceneManagement;

/// <summary>
/// One UnityEngine.Pool.ObjectPool per effect prefab (explosion, run/jump/landing dust, enemy death).
/// Effects are deactivated and reused instead of Instantiate/Destroy, so a fight does not allocate
/// a new GameObject for every bomb and every step of dust.
/// </summary>
public static class EffectPool
{
    const int DefaultCapacity = 8, MaxSize = 32;
    static readonly Dictionary<GameObject, ObjectPool<GameObject>> pools = new Dictionary<GameObject, ObjectPool<GameObject>>();
    static readonly Dictionary<GameObject, ObjectPool<GameObject>> owners = new Dictionary<GameObject, ObjectPool<GameObject>>();

    /// <summary>How many effect objects were really created and how many times one was reused (shown on the FPS label).</summary>
    public static int Created { get; private set; }
    public static int Reused { get; private set; }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics()
    {
        pools.Clear(); owners.Clear(); Created = Reused = 0;
        SceneManager.sceneUnloaded -= OnSceneUnloaded;
        SceneManager.sceneUnloaded += OnSceneUnloaded;
    }

    // Pooled objects live in the gameplay scene and are destroyed with it; forget them on reload.
    static void OnSceneUnloaded(Scene _) { pools.Clear(); owners.Clear(); }

    public static GameObject Spawn(GameObject prefab, Vector3 position, Quaternion rotation)
    {
        if (prefab == null) return null;
        if (!pools.TryGetValue(prefab, out var pool))
        {
            ObjectPool<GameObject> created = null;
            created = new ObjectPool<GameObject>(
                createFunc: () => {
                    var go = Object.Instantiate(prefab);
                    go.name = prefab.name + " (pooled)";
                    go.SetActive(false);
                    owners[go] = created;
                    Created++;
                    return go;
                },
                actionOnGet: null,
                actionOnRelease: go => go.SetActive(false),
                actionOnDestroy: go => { owners.Remove(go); Object.Destroy(go); },
                collectionCheck: false,
                defaultCapacity: DefaultCapacity,
                maxSize: MaxSize);
            pool = created;
            pools[prefab] = pool;
        }

        int before = pool.CountInactive;
        var instance = pool.Get();
        // A pooled object can be destroyed by something else (scene unload in the middle of a frame).
        while (instance == null) { instance = pool.Get(); }
        if (before > 0) Reused++;
        instance.transform.SetPositionAndRotation(position, rotation);
        instance.SetActive(true); // OnEnable restarts the Animator / ParticleSystem / lifetime timer.
        return instance;
    }

    /// <summary>Return an effect to its pool. Objects that were not spawned from a pool are destroyed.</summary>
    public static void Release(GameObject instance)
    {
        if (instance == null) return;
        if (owners.TryGetValue(instance, out var pool)) { if (instance.activeSelf) pool.Release(instance); }
        else Object.Destroy(instance);
    }
}
