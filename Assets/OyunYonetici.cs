using UnityEngine;
using TMPro;
using System.Collections.Generic;

[System.Serializable]
public class Kart
{
    public string konusan;
    public string soru;
    public int sagPara, sagMoral, sagMemnuniyet, sagzaman;
    public int solPara, solMoral, solMemnuniyet, solzaman;

}

public class OyunYonetici:MonoBehaviour
{
    public List<Kart> kartlar;
    public TMP_Text soruText, paraText, moralText, zamanText, memnuniyetText;
    bool oyunBitti = false;

    int para = 100, moral =100, zaman =100 , memnuniyet =100;
    int sira = 0;

    private void Start()
    {
        Goster();
    }
    public void Sec(bool sag)
    {
        if (oyunBitti) return;
        Kart k = kartlar[sira];
        if (sag)
        {
            para += k.sagPara;
            moral += k.sagMoral;
            memnuniyet += k.sagMemnuniyet;
            zaman += k.sagzaman;
        }
        else
        {
            para += k.solPara;
            moral += k.solMoral;
            memnuniyet += k.solMemnuniyet;
            zaman += k.solzaman;
        }
        sira = (sira + 1) % kartlar.Count;
        Goster();
        if (para<=0 || moral<=0 || memnuniyet<=0 || zaman<=0)
        {
            oyunBitti=true;
            soruText.text = "Stüdyo Battı!";
        }
   
   

    }
    void Goster()
    {
        Kart k= kartlar[sira];
        soruText.text = k.konusan + ": " +k.soru;
        paraText.text = "Para: " + para;
        moralText.text = "Moral: " + moral;
        memnuniyetText.text = "Memnuniyet: " + memnuniyet;
        zamanText.text = "Zaman: " + zaman;
    }
}