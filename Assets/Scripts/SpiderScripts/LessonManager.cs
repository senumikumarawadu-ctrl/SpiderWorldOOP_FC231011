using UnityEngine;
using TMPro;

public class LessonManager : MonoBehaviour
{
    [SerializeField] private SpiderLokka[] spiders;   // drag all spiders here
    [SerializeField] private TMP_Text infoText;
    [SerializeField] private TMP_Text codeText;

    private SpiderLokka selected;

    // ----- Called by SpiderTapHandler when a spider is tapped -----

    public void SelectSpider(SpiderLokka s)
    {
        selected = s;
        ShowChainFor(s);
    }

    // ----- Inheritance chain of the tapped spider only -----

    public void ShowInheritanceChain()
    {
        if (!HasSelection()) return;
        ShowChainFor(selected);
    }

    private void ShowChainFor(SpiderLokka s)
    {
        infoText.text = s.SpiderName + " (" + s.GetType().Name + ")\n" +
                        s.Describe() + "\n\n" +
                        "Inheritance chain:\n" + Chain(s);
        codeText.text = ChainCode(s);
    }

    // ----- OOP concept buttons (all use the tapped spider) -----

    public void ShowInheritance()
    {
        if (!HasSelection()) return;
        SpiderLokka s = selected;

        infoText.text = "INHERITANCE: free stuff from the family!\n\n" +
                        Chain(s) + "\n\n" +
                        s.SpiderName + " got name, Speed, Walk(), Move() and Describe() " +
                        "without writing a single line, like inheriting Granny's recipes.\n" +
                        "Its own trick: " + OwnTrick(s);
        codeText.text = ChainCode(s);
    }

    public void ShowPolymorphism()
    {
        if (!HasSelection()) return;
        SpiderLokka s = selected;

        SpiderLokka asParent = s;        // treated as a plain SpiderLokka
        asParent.Move();                 // same call...

        infoText.text = "POLYMORPHISM: same shout, different reaction!\n\n" +
                        "I only shouted Move() at a SpiderLokka.\n" +
                        s.SpiderName + " decided to " + ActionName(s) + ".\n\n" +
                        "Tap another spider and shout the same thing. Watch it do something else.";
        codeText.text = "SpiderLokka s = tappedSpider;\ns.Move();   // same call\n" +
                        "// " + s.GetType().Name + " runs ITS OWN Move()";
    }

    public void ShowEncapsulation()
    {
        if (!HasSelection()) return;
        SpiderLokka s = selected;

        float before = s.Speed;
        s.Speed = -5f;                   // try to cheat
        float after = s.Speed;
        s.Speed = before;                // restore

        infoText.text = "ENCAPSULATION: a private diary with a bouncer!\n\n" +
                        s.SpiderName + "'s speed is locked away.\n" +
                        "I tried to set it to -5...\n" +
                        "The bouncer (Speed property) said: \"Nope!\" and made it " + after + ".\n" +
                        "Speed is back to " + before + ".";
        codeText.text = "private float speed;       // the diary\n\n" +
                        "public float Speed         // the bouncer\n{\n" +
                        "    get => speed;\n" +
                        "    set => speed = Mathf.Max(0, value);\n}";
    }

    public void ShowAbstraction()
    {
        if (!HasSelection()) return;
        SpiderLokka s = selected;

        infoText.text = "ABSTRACTION: press the pedal, ignore the engine!\n\n" +
                        "To make " + s.SpiderName + " walk you only call Walk().\n" +
                        "You never see the animation switching or the coroutine moving it.\n" +
                        "Hiding the messy HOW and showing only the simple WHAT is abstraction.\n\n" +
                        "(An abstract class goes further: it says what every spider MUST do, never how.)";
        codeText.text = "// You write:\nspider.Walk();\n\n" +
                        "// Hidden inside Walk():\nPlayAnim(\"Walk\");\nWalkForward(2f);   // coroutine";
    }

    public void ShowBaseCall()
    {
        infoText.text = "BASE CALL: ask Mum first, then add your own twist!\n\n" +
                        "A child can call base.Move() to reuse the parent's code, " +
                        "then add its own behaviour on top.";
        codeText.text = "public override void Move()\n{\n" +
                        "    base.Move();   // parent's code first\n" +
                        "    Dance();       // then my own trick\n}";
    }

    // ----- Action buttons -----

    public void MoveAll()
    {
        infoText.text = "";
        foreach (SpiderLokka s in spiders)
        {
            s.Move();
            infoText.text += s.SpiderName + " tries to " + ActionName(s) + ".\n";
        }
        codeText.text = "foreach (SpiderLokka s in spiders)\n    s.Move();   // each spider moves its own way";
    }

    public void MoveSelected()
    {
        if (!HasSelection()) return;
        selected.Move();
        infoText.text = selected.SpiderName + " moves.\n" + selected.Describe();
    }

    public void DescribeAll()
    {
        infoText.text = "";
        foreach (SpiderLokka s in spiders)
            infoText.text += s.Describe() + "\n";
        codeText.text = "foreach (SpiderLokka s in spiders)\n    s.Describe();   // overridden in each class";
    }

    // ----- Helpers -----

    private string Chain(SpiderLokka s)
    {
        string chain = s.GetType().Name;
        System.Type parent = s.GetType().BaseType;
        while (parent != null && parent != typeof(MonoBehaviour))
        {
            chain += " -> " + parent.Name;
            parent = parent.BaseType;
        }
        return chain;
    }

    private string ChainCode(SpiderLokka s)
    {
        string code = "";
        System.Type current = s.GetType();
        while (current != null && current != typeof(MonoBehaviour))
        {
            code += "public class " + current.Name + " : " + current.BaseType.Name + "\n";
            current = current.BaseType;
        }
        return code;
    }

    private string ActionName(SpiderLokka s)
    {
        if (s is PeacockSpider) return "dance";
        if (s is JumpingSpider) return "jump";
        if (s is YellowFloralSpider) return "hide on a flower";
        if (s is WebSpider) return "spin a web";
        if (s is TarantulaLokka) return "stomp around slowly";
        return "crawl";
    }

    private string OwnTrick(SpiderLokka s)
    {
        if (s is PeacockSpider) return "Dance()";
        if (s is JumpingSpider) return "Jump()";
        if (s is YellowFloralSpider) return "Camouflage()";
        if (s is WebSpider) return "SpinWeb()";
        if (s is TarantulaLokka) return "no new trick, just tarantula swagger";
        return "none";
    }

    private bool HasSelection()
    {
        if (selected != null) return true;
        infoText.text = "Tap a spider first!";
        codeText.text = "";
        return false;
    }
}
