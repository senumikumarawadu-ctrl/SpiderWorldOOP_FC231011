using UnityEngine;

public class WebSpider : SpiderLokka
{
    [SerializeField] private GameObject webPrefab;   // drag the SpiderWeb prefab here
    private GameObject currentWeb;

    public void SpinWeb()
    {
        PlayAnim("Spin");
        Debug.Log(SpiderName + " is spinning a web...");

        if (webPrefab != null && currentWeb == null)
        {
            Vector3 position = transform.position + transform.forward * 0.5f + Vector3.up * 0.5f;
            currentWeb = Instantiate(webPrefab, position, transform.rotation);
        }
    }

    public override void Move()
    {
        base.Move();
        SpinWeb();
    }
        public override void OnDoubleTap()
    {
        SpinWeb();
    }

    public override string Describe() => SpiderName + " builds webs.";
}
