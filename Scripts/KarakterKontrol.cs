using UnityEngine;
using UnityEngine.InputSystem;
using TMPro; 
using UnityEngine.UI;

public class KarakterKontrol : MonoBehaviour
{
    [Header("Hareket Ayarları")]
    public float hareketHizi = 6f;
    public float ziplamaKuvveti = 12f;
    
    [Header("Yeniden Doğma Ayarı")]
    public Transform baslangicNoktasi; 

    [Header("Boşluğa Düşme Sınırı")]
    [Tooltip("Karakter bu Y değerinin altına düşerse otomatik olarak ölür ve başlangıçta doğar.")]
    public float dusmeSiniriY = -6f; 

    [Header("UI (Arayüz) Elemanları")]
    public TextMeshProUGUI skorText;   
    public TextMeshProUGUI mesafeText; 

    private Rigidbody2D rb;
    private float yatayHareket;
    private bool yerdeMi = true;
    
    private int skor = 0;
    private float enUzakNokta = 0f;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        enUzakNokta = transform.position.x; 
        ArayuzuGuncelle();
    }

    void Update()
    {
        // 1. Giriş Menüsü Kontrolü
        if (GameObject.Find("GirisMenusu") != null)
        {
            yatayHareket = 0f;
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
            return;
        }

        // 2. Kupa Alındı / Zafer Durumu Kontrolü
        if (mesafeText != null && mesafeText.text.Contains("TEBRİKLER"))
        {
            yatayHareket = 0f;
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
            return;
        }

        // 3. Boşluğa Düşünce Ölme Mekanizması
        if (transform.position.y < dusmeSiniriY)
        {
            OlveYenidenBasla();
            return; 
        }

        // Unity 6 Yeni Giriş Sistemi Kontrolleri
        if (Keyboard.current != null)
        {
            float sol = Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed ? 1 : 0;
            float sag = Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed ? 1 : 0;
            yatayHareket = sag - sol;

            if (Keyboard.current.spaceKey.wasPressedThisFrame && yerdeMi)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, ziplamaKuvveti);
                yerdeMi = false;

                if (SesYonetici.Instance != null) 
                {
                    SesYonetici.Instance.ZiplamaSesiCal();
                }
            }
        }

        // Mesafe Hesaplama
        if (transform.position.x > enUzakNokta)
        {
            enUzakNokta = transform.position.x;
            if (mesafeText != null)
            {
                mesafeText.text = "Mesafe: " + Mathf.RoundToInt(enUzakNokta).ToString() + "m";
            }
        }
    }

    void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(yatayHareket * hareketHizi, rb.linearVelocity.y);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.name.Contains("Tilemap") || collision.gameObject.CompareTag("Zemin"))
        {
            yerdeMi = true;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Meyve Toplama
        if (collision.gameObject.name.Contains("Strawberry") || collision.gameObject.name.Contains("Fruit"))
        {
            Destroy(collision.gameObject);
            skor += 1; 
            ArayuzuGuncelle();

            // 🚨 DOĞRU FONKSİYON: 'o' harfi 'e' yapıldı, hata çözüldü!
            if (SesYonetici.Instance != null) 
            {
                SesYonetici.Instance.MeyveSesiCal();
            }
        }

        // Tuzaklara Çarpınca Ölme
        if (collision.gameObject.name.Contains("Diken") || collision.gameObject.name.Contains("Testere"))
        {
            OlveYenidenBasla();
        }
    }

    void ArayuzuGuncelle()
    {
        if (skorText != null)
        {
            skorText.text = "Meyve: " + skor.ToString();
        }
    }

    void OlveYenidenBasla()
    {
        if (baslangicNoktasi != null)
        {
            transform.position = baslangicNoktasi.position;
            rb.linearVelocity = Vector2.zero; 
            
            if (SesYonetici.Instance != null) 
            {
                SesYonetici.Instance.OlmeSesiCal();
            }
        }
    }
}