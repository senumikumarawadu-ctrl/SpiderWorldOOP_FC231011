using UnityEngine;

public class BlueTarantula : TarantulaLokka
{
    public override void Move()
    {
        base.Move();
        Debug.Log("Its blue legs shimmer as it walks.");
    }

    public override string Describe() => SpiderName + " is a rare blue tarantula.";
}
