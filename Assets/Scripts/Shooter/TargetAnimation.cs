using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TargetAnimation : MonoBehaviour
{
    public float riseDistance = 1f;
    public float animationDuration = 0.2f;
    public float damageAngle = 25f;
    public float damageDuration = 0.12f;

    private Vector3 visiblePosition;
    private Vector3 hiddenPosition;

    public float hitDuration = 0.15f;

    private bool isDying;

    private Collider2D targetCollider;

    public Transform pivot;

    private Coroutine damageCoroutine;

    public void PlayAnimation(float lifetime)
    {
        visiblePosition = transform.position;

        hiddenPosition = visiblePosition
            - Vector3.up * riseDistance;

        targetCollider = GetComponent<Collider2D>();

        StartCoroutine(TargetRoutine(lifetime));
    }

    IEnumerator TargetRoutine(float lifetime)
    {
        targetCollider.enabled = false;

        transform.position = hiddenPosition;

        yield return MoveTarget(
            hiddenPosition,
            visiblePosition
        );

        targetCollider.enabled = true;

        yield return new WaitForSeconds(lifetime);

        targetCollider.enabled = false;

        yield return MoveTarget(
            visiblePosition,
            hiddenPosition
        );

        Destroy(gameObject);
    }

    IEnumerator MoveTarget(Vector3 from, Vector3 to)
    {
        float elapsed = 0f;

        while (elapsed < animationDuration)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.Clamp01(
                elapsed / animationDuration
            );

            t = Mathf.SmoothStep(0f, 1f, t);

            transform.position = Vector3.Lerp(from, to, t);

            yield return null;
        }

        transform.position = to;
    }

    public void PlayDeathAnimation()
    {
        if (isDying)
            return;

        isDying = true;

        StopAllCoroutines();

        targetCollider.enabled = false;

        StartCoroutine(DeathRoutine());
    }

    IEnumerator DeathRoutine()
    {
        Quaternion initialRotation = pivot.localRotation;

        Quaternion finalRotation = initialRotation *
            Quaternion.Euler(-90f, 0f, 0f);

        float elapsed = 0f;

        while (elapsed < hitDuration)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.Clamp01(elapsed / hitDuration);

            t = 1f - Mathf.Pow(1f - t, 3f);

            pivot.localRotation = Quaternion.Slerp(
                initialRotation,
                finalRotation,
                t
            );

            yield return null;
        }

        pivot.localRotation = finalRotation;

        Destroy(gameObject);
    }

    public void PlayDamageAnimation()
    {
        if (isDying)
            return;

        if (damageCoroutine != null)
            StopCoroutine(damageCoroutine);

        damageCoroutine = StartCoroutine(DamageRoutine());
    }

    IEnumerator DamageRoutine()
    {
        Quaternion initialRotation = Quaternion.identity;

        Quaternion damageRotation =
            Quaternion.Euler(-damageAngle, 0f, 0f);

        float elapsed = 0f;

        while (elapsed < damageDuration)
        {
            elapsed += Time.deltaTime;

            pivot.localRotation = Quaternion.Slerp(
                initialRotation,
                damageRotation,
                Mathf.Clamp01(elapsed / damageDuration)
            );

            yield return null;
        }

        elapsed = 0f;

        while (elapsed < damageDuration)
        {
            elapsed += Time.deltaTime;

            pivot.localRotation = Quaternion.Slerp(
                damageRotation,
                initialRotation,
                Mathf.Clamp01(elapsed / damageDuration)
            );

            yield return null;
        }

        pivot.localRotation = initialRotation;
        damageCoroutine = null;
    }
}
