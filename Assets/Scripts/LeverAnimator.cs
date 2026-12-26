using System.Collections;
using UnityEngine;

public class LeverAnimator : MonoBehaviour
{
    [SerializeField] private SpriteRenderer lever;
    [SerializeField] private Sprite pulledSprite;
    [SerializeField] private float pulledTime = 0.3f;

    private Sprite normalSprite;

    private void Awake()
    {
        normalSprite = lever.sprite;
    }

    public void Pull()
    {
        StopAllCoroutines();
        StartCoroutine(PullRoutine());
    }

    private IEnumerator PullRoutine()
    {
        lever.sprite = pulledSprite;
        yield return new WaitForSeconds(pulledTime);
        lever.sprite = normalSprite;
    }
}