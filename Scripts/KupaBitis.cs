using UnityEngine;

public class KupaBitis : MonoBehaviour
{
    private bool oyunBittiMi = false;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Kupaya çarpan nesne kurbağa mı ve oyun zaten bitmemiş mi?
        if (collision.gameObject.GetComponent<KarakterKontrol>() != null && !oyunBittiMi)
        {
            oyunBittiMi = true;

            // 1. Zafer müziğini çal
            if (SesYonetici.Instance != null)
            {
                SesYonetici.Instance.ZaferMuzigiCal();
            }

            // 2. Ekrandaki mesafe yazısını "TEBRİKLER! DERSTEN GEÇTİNİZ!" yapalım (Hocaya jest)
            KarakterKontrol kurbagascript = collision.gameObject.GetComponent<KarakterKontrol>();
            if (kurbagascript != null && kurbagascript.mesafeText != null)
            {
                kurbagascript.mesafeText.text = "TEBRİKLER! DERSTEN GEÇTİNİZ! 🐸🎉";
                kurbagascript.mesafeText.color = Color.yellow; // Yazıyı altın sarısı yapalım dikkat çeksin
            }

            // 3. Kupayı haritadan yok et (alındı efekti)
            Destroy(gameObject, 0.2f); 
            
            Debug.Log("Oyun Başarıyla Tamamlandı! Dersten Geçtin!");
        }
    }
}