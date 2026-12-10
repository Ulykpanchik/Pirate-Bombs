using System.Collections;
using UnityEngine;

/// <summary>Plays the explosion animation once, then returns the object to EffectPool (no Destroy).</summary>
public class ExplosionEffect : MonoBehaviour
{
    [Header("Explosion Animation")]
    public AnimationClip explosionClip;

    // OnEnable (not Start) because a pooled explosion is enabled again for every bomb.
    void OnEnable()
    {
        StartCoroutine(ReleaseAfterAnimation());
    }

    IEnumerator ReleaseAfterAnimation()
    {
        if (explosionClip == null)
        {
            Debug.LogError("ExplosionEffect: Explosion Clip is not assigned!");
            EffectPool.Release(gameObject);
            yield break;
        }

        // Wait for the explosion animation to finish
        yield return new WaitForSeconds(explosionClip.length);
        EffectPool.Release(gameObject);
    }
}
