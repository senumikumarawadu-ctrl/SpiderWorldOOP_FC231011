using UnityEngine;
using UnityEngine.EventSystems;

public class SpiderTapHandler : MonoBehaviour
{
    [SerializeField] private Camera arCamera;
    [SerializeField] private GameObject lessonUI;
    [SerializeField] private LessonManager lessonManager;
    [SerializeField] private float doubleTapTime = 0.4f;

    private SpiderLokka pending;       // spider waiting to see if a second tap comes
    private float pendingTime;

    void Start()
    {
        lessonUI.SetActive(false);
    }

    void Update()
    {
        // No second tap arrived in time, so this was a single tap
        if (pending != null && Time.time - pendingTime >= doubleTapTime)
        {
            pending.OnTap();
            pending = null;
        }

        Vector2 screenPos;

        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);
            if (touch.phase != TouchPhase.Began) return;
            if (EventSystem.current.IsPointerOverGameObject(touch.fingerId)) return;
            screenPos = touch.position;
        }
        else if (Input.GetMouseButtonDown(0))
        {
            if (EventSystem.current.IsPointerOverGameObject()) return;
            screenPos = Input.mousePosition;
        }
        else
        {
            return;
        }

        Ray ray = arCamera.ScreenPointToRay(screenPos);

        if (Physics.Raycast(ray, out RaycastHit hit))
        {
            SpiderLokka spider = hit.collider.GetComponentInParent<SpiderLokka>();
            if (spider == null) return;

            if (pending == spider && Time.time - pendingTime < doubleTapTime)
            {
                pending = null;                 // second tap, so cancel the walk
                spider.OnDoubleTap();
            }
            else
            {
                if (pending != null) pending.OnTap();   // finish the earlier spider's tap

                lessonUI.SetActive(true);
                lessonManager.SelectSpider(spider);
                pending = spider;
                pendingTime = Time.time;
            }
        }
    }

    public void CloseUI()
    {
        lessonUI.SetActive(false);
    }
}
