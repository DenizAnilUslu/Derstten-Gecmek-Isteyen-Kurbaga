using UnityEngine;

public class KameraTakip : MonoBehaviour
{
    [Header("Takip Edilecek Karakter")]
    public Transform hedefKarakter;

    [Header("Mesafe Ayarları")]
    [Tooltip("Kameranın karakterin ne kadar önünü göstereceğini belirler. Tam ortalamak için 0 yapabilirsin.")]
    public float xOfset = 1.5f; 
    
    [Tooltip("Kameranın kurbağaya göre dikey konumunu ayarlar.")]
    public float yOfset = 0.5f;

    [Header("Takip Hızı")]
    [Tooltip("Kameranın karaktere ne kadar sıkı yapışacağını belirler. Değer arttıkça daha sert ve tam takip eder.")]
    public float takipHizi = 10f;

    private float orijinalZ;

    void Start()
    {
        // Kameranın derinliğini (Z eksenini) oyun başındaki haliyle koruyoruz
        orijinalZ = transform.position.z;
    }

    void LateUpdate()
    {
        if (hedefKarakter != null)
        {
            // 🚨 TAM KİLİTLEME: 
            // Kamera X'te karakter nereye giderse oraya, Y'de karakter nereye zıplarsa tam oraya odaklanır!
            Vector3 hedefPozisyon = new Vector3(
                hedefKarakter.position.x + xOfset, 
                hedefKarakter.position.y + yOfset, 
                orijinalZ
            );

            // Kamerayı kurbağanın pozisyonuna çok hızlı ve yumuşak bir şekilde eşitliyoruz
            transform.position = Vector3.Lerp(transform.position, hedefPozisyon, takipHizi * Time.deltaTime);
        }
    }
}