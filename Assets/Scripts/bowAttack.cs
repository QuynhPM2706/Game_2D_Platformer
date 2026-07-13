using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class bowAttack : MonoBehaviour
{
    public Transform launchPoint;
    public GameObject arrowPrefab;

    public void fireArrow()
    {
        GameObject arrow = Instantiate(arrowPrefab, launchPoint.position, launchPoint.transform.rotation);

        float direction = transform.localScale.x < 0 ? -1f : 1f;
        Arrow arrowScript = arrow.GetComponent<Arrow>();
        if (arrowScript != null)
        {
            arrowScript.direction = direction;
        }

        SpriteRenderer spriteRenderer = arrow.GetComponentInChildren<SpriteRenderer>();
        if (spriteRenderer != null)
        {
            spriteRenderer.flipX = direction < 0;
        }
    }
}
