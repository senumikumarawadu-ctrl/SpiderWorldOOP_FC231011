using System.Collections;
using UnityEngine;

public class PeacockSpider : JumpingSpider
{
    [SerializeField] private float danceSeconds = 3f;
    private Coroutine danceRoutine;

    public void Dance()
    {
        PlayAnim("Dance");
        Debug.Log(SpiderName + " raises its colourful abdomen and dances!");

        if (danceRoutine != null) StopCoroutine(danceRoutine);
        danceRoutine = StartCoroutine(DanceRoutine());
    }

    private IEnumerator DanceRoutine()
    {
        Vector3 startPos = transform.localPosition;
        Quaternion startRot = transform.localRotation;
        float t = 0f;

        while (t < danceSeconds)
        {
            t += Time.deltaTime;
            transform.Rotate(0f, 180f * Time.deltaTime, 0f);                       // spin
            float bounce = Mathf.Abs(Mathf.Sin(t * 8f)) * 0.05f;                   // bounce
            transform.localPosition = startPos + Vector3.up * bounce;
            yield return null;
        }

        transform.localPosition = startPos;
        transform.localRotation = startRot;
        PlayAnim("Idle");
    }

    public override void OnDoubleTap()
    {
        Dance();
    }

    public override void Move()
    {
        base.Move();
        Dance();
    }

    public override string Describe() => SpiderName + " is a peacock spider that dances to attract a mate.";
}