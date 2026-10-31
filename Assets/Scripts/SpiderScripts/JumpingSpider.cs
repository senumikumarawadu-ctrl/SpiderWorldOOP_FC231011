using UnityEngine;

public class JumpingSpider : SpiderLokka
{
    public void Jump()
    {
        PlayAnim("Jump");
        Debug.Log(SpiderName + " is jumping!");
        WalkForward(0.8f);              // jumps and moves forward
    }

    public override void Move()
    {
        Jump();
    }

    public override void OnTap()
    {
        // Jumping spiders hop rather than walk, so one tap does nothing
        Debug.Log(SpiderName + " does not walk. Double tap to make it jump.");
    }

    public override void OnDoubleTap()
    {
        Jump();                         // SpiderJumper uses this
    }

    public override string Describe() => SpiderName + " leaps to catch prey.";
}