using UnityEngine;
using TMPro;
using System.Collections.Generic;
using JetBrains.Annotations;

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
    public GameObject yenidenbutton;

    int para = 100, moral =100, zaman =100 , memnuniyet =100;
    int sira = 0;

    private void Start()
    {
        yenidenbutton.SetActive(false);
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
        int yeni;
        do
        {
            yeni = Random.Range(0, kartlar.Count);
        }
        while (yeni == sira);
        sira = yeni;
        Goster();
        if (para<=0 || moral<=0 || memnuniyet<=0 || zaman<=0)
        {
            oyunBitti=true;
            yenidenbutton.SetActive(true);
            soruText.text = "Stüdyo Battı!";
        }
        
   

    }
    public void YenidenBasla()
    {
        yenidenbutton.SetActive(false);
        para = 100;
        moral = 100;
        memnuniyet = 100;
        zaman = 100;
        sira = 0;
        oyunBitti = false;
        Goster() ;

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