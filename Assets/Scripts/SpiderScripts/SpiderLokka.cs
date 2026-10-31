using System.Collections;
using UnityEngine;

public class SpiderLokka : MonoBehaviour
{
    [SerializeField] private string spiderName = "Spider";
    [SerializeField] private float speed = 1f;
    protected Animator animator;
    private Coroutine moveRoutine;

    public string SpiderName => spiderName;
    public float Speed
    {
        get => speed;
        set => speed = Mathf.Max(0, value);
    }

    protected virtual void Awake()
    {
        animator = GetComponentInChildren<Animator>();
    }

    protected void PlayAnim(string stateName)
    {
        if (animator == null) return;
        int hash = Animator.StringToHash(stateName);
        if (!animator.HasState(0, hash))
        {
            Debug.LogWarning(spiderName + " has no animation state called " + stateName);
            return;
        }
        animator.CrossFade(stateName, 0.1f);
    }

    // Walk forward for a few seconds, then go back to Idle
    protected void WalkForward(float seconds = 2f)
    {
        if (moveRoutine != null) StopCoroutine(moveRoutine);
        moveRoutine = StartCoroutine(WalkRoutine(seconds));
    }

    private IEnumerator WalkRoutine(float seconds)
    {
        float t = 0f;
        while (t < seconds)
        {
            transform.Translate(Vector3.forward * speed * Time.deltaTime);
            t += Time.deltaTime;
            yield return null;
        }
        PlayAnim("Idle");
    }

    public virtual void Move()
    {
        PlayAnim("Walk");
        Debug.Log(spiderName + " crawls at speed " + speed);
        WalkForward(2f);
    }
     public virtual void OnTap()
    {
        Move();
    }

    public virtual string Describe()
    {
        return spiderName + " is a spider.";
    }
        // Called when the spider is double-tapped. Children override it.
    public virtual void OnDoubleTap()
    {
        Debug.Log(spiderName + " was double-tapped, but has nothing special to do.");
    }
}
