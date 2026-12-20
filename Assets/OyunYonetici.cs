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
    public int sagKod;
    public int solKod;
    public bool bug;
}

public class OyunYonetici:MonoBehaviour
{
    public List<Kart> kartlar;
    public TMP_Text soruText, paraText, moralText, zamanText, memnuniyetText;
    bool oyunBitti = false;
    int skor = 0;
    int kodKalitesi = 100;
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
        skor++;
        Kart k = kartlar[sira];
        if (sag)
        {
            para += k.sagPara;
            moral += k.sagMoral;
            memnuniyet += k.sagMemnuniyet;
            zaman += k.sagzaman;
            kodKalitesi += k.sagKod;
        }
        else
        {
            para += k.solPara;
            moral += k.solMoral;
            memnuniyet += k.solMemnuniyet;
            zaman += k.solzaman;
            kodKalitesi += k.solKod;
        }
        int yeni;
        do
        {
            yeni = Random.Range(0, kartlar.Count);
        }
        while (yeni == sira || (kartlar[yeni].bug && kodKalitesi>=50));
        sira = yeni;
        Goster();
        if (para<=0 || moral<=0 || memnuniyet<=0 || zaman<=0)
        {
            oyunBitti=true;
            int rekor = PlayerPrefs.GetInt("rekor", 0);
            if (skor > rekor)
            {
                rekor = skor;
                PlayerPrefs.SetInt("rekor", rekor);
            }
            yenidenbutton.SetActive(true);
            soruText.text = "Stüdyo Battı!\n"+ skor +" kart dayandın\nRekor: " +rekor;
        }
        
   

    }
    public void YenidenBasla()
    {
        yenidenbutton.SetActive(false);
        kodKalitesi = 100;
        skor = 0;
        para = 100;
        moral = 100;
        memnuniyet = 100;
        zaman = 100;
        sira = 0;
        oyunBitti = false;
        Goster() ;

    }
    public void Onizle(float fark)
    {
        Kart k = kartlar[sira];
        bool sag = fark > 0;
        bool goster = Mathf.Abs(fark) > 50;

        Boya(paraText, goster ? (sag ? k.sagPara : k.solPara) : 0);
        Boya(moralText,goster ? (sag ? k.sagMoral: k.solMoral) : 0);
        Boya(memnuniyetText, goster ? (sag ? k.sagMemnuniyet : k.solMemnuniyet) : 0);
        Boya(zamanText, goster?(sag ? k.sagzaman : k.solzaman) : 0);
            }
    void Boya(TMP_Text t ,int deger)
    {
        if (deger > 0) t.color = Color.green;
        else if (deger<0 ) t.color = Color.red;
        else t.color = Color.white;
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