using UnityEngine;

public class ArgiopeSpider : WebSpider
{
    public override void Move()
    {
        base.Move();
        Debug.Log(SpiderName + " adds a zigzag pattern to its web.");
    }

    public override string Describe() => SpiderName + " is an Argiope, a striped garden orb-weaver.";
}
