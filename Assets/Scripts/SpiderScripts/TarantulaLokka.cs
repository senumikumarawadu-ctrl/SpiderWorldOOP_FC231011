using UnityEngine;

public class TarantulaLokka : SpiderLokka
{
    public override void Move()
    {
        base.Move();
        Debug.Log("Tarantula walks slowly and heavily.");
    }

    public override string Describe() => SpiderName + " is a big, hairy tarantula.";
}