using UnityEngine;

public class SpiderJumper : JumpingSpider
{
    public override void Move()
    {
        base.Move();                        // runs Jump() from JumpingSpider
        Debug.Log(SpiderName + " makes a long leap!");
    }

    public override string Describe() => SpiderName + " is a spider jumper, built for long leaps.";
}