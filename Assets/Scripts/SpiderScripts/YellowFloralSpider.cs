using UnityEngine;

public class YellowFloralSpider : WebSpider
{
    public void Camouflage()
    {
        PlayAnim("Idle");
        Debug.Log(SpiderName + " hides on a flower, camouflaged by its yellow colour.");
    }

    public override void Move()
    {
        Camouflage();                       // replaces the parent's behaviour
    }

    public override string Describe() => SpiderName + " is a yellow floral spider that ambushes prey on flowers.";
}
