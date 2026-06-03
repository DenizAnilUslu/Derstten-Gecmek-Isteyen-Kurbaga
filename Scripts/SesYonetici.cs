using UnityEngine;

public class SesYonetici : MonoBehaviour
{
    public static SesYonetici Instance;

    [Header("Ses Kaynakları")]
    public AudioSource arkaPlanMuzikSource;
    public AudioSource sesEfektiSource;

    [Header("Ses Dosyaları (Audio Clip)")]
    public AudioClip arkaPlanMuzigi;
    public AudioClip ziplamaSesi;
    public AudioClip meyveToplamaSesi;
    public AudioClip olmeSesi;
    public AudioClip zaferMuzigi; // 🚨 YENİ: Kazanma müziği buraya gelecek

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        if (arkaPlanMuzikSource != null && arkaPlanMuzigi != null)
        {
            arkaPlanMuzikSource.clip = arkaPlanMuzigi;
            arkaPlanMuzikSource.loop = true;
            arkaPlanMuzikSource.volume = 0.3f;
            arkaPlanMuzikSource.Play();
        }
    }

    public void ZiplamaSesiCal() { SesEfektiCal(ziplamaSesi, 0.5f); }
    public void MeyveSesiCal() { SesEfektiCal(meyveToplamaSesi, 0.6f); }
    public void OlmeSesiCal() { SesEfektiCal(olmeSesi, 0.7f); }

    // 🚨 YENİ: Kupayı alınca arka plan müziğini susturup zafer müziğini patlatan fonksiyon
    public void ZaferMuzigiCal()
    {
        if (arkaPlanMuzikSource != null) arkaPlanMuzikSource.Stop(); // Arkadaki oyun müziğini sustur
        if (sesEfektiSource != null && zaferMuzigi != null)
        {
            sesEfektiSource.PlayOneShot(zaferMuzigi, 0.8f); // Zafer müziğini çal
        }
    }

    private void SesEfektiCal(AudioClip clip, float sesSeviyesi)
    {
        if (sesEfektiSource != null && clip != null)
        {
            sesEfektiSource.PlayOneShot(clip, sesSeviyesi);
        }
    }
}