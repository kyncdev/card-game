using UnityEngine;
using UnityEngine.EventSystems;
public class KartSurukle : MonoBehaviour, IDragHandler, IEndDragHandler
{
    RectTransform rt;
    Canvas canvas;
    Vector2 baslangic;
    public OyunYonetici yonetici;

    void Start()
    {
        rt=GetComponent<RectTransform> ();
        canvas= GetComponentInParent<Canvas> ();
        baslangic = rt.anchoredPosition;

    }
    public void OnDrag(PointerEventData e)
    {
        rt.anchoredPosition += new Vector2(e.delta.x / canvas.scaleFactor, 0);
        float fark = rt.anchoredPosition.x - baslangic.x;
        rt.rotation=Quaternion .Euler(0,0, -fark* 0.05f);
        yonetici.Onizle(transform.localPosition.x);
    }
    public void OnEndDrag(PointerEventData e)
    {
        float fark = rt.anchoredPosition.x - baslangic.x;
        if (fark > 300) yonetici.Sec(true);
        else if (fark < -300) yonetici.Sec(false);

        rt.anchoredPosition = baslangic;
        rt.rotation = Quaternion.identity;
        yonetici.Onizle(0);
            }
}