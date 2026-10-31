using UnityEngine;

public class CrossSpider : WebSpider
{
    public override void Move()
    {
        base.Move();
        Debug.Log(SpiderName + " builds a large, round orb web.");
    }

    public override string Describe() => SpiderName + " is a cross spider, named for the cross on its back.";
}
