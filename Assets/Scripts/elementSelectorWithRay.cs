using UnityEngine;
using UnityEngine.XR;
using System.Collections.Generic;
using System.Linq;

// JSON Data Classes
[System.Serializable]
public class ElementsData
{
    public List<ElementInfo> elements;
}

[System.Serializable]
public class ElementInfo
{
    public string name;
    public string symbol;
    public string tag;
    public ElementColor liquidColor;
}

[System.Serializable]
public class ElementColor
{
    public float r;
    public float g;
    public float b;
    public float a;
    
    public Color ToColor()
    {
        return new Color(r, g, b, a);
    }
}

// Button Mapping Class
[System.Serializable]
public class ElementButton
{
    [Tooltip("Button objesi (sahneye yerleştirilmiş)")]
    public GameObject buttonObject;
    
    [Tooltip("Bu button hangi elementi temsil ediyor (JSON'daki tag ile eşleşmeli)")]
    public string elementTag;
    
    [Header("Görsel (Opsiyonel)")]
    [Tooltip("Button'un highlight materyali (tıklandığında)")]
    public Material highlightMaterial;
    
    [Tooltip("Button'un normal materyali")]
    public Material normalMaterial;
}

[System.Serializable]
public class TagObjeEslesmesi
{
    [Tooltip("Algılanacak tag")]
    public string tag;
    
    [Tooltip("Spawn edilecek obje")]
    public GameObject spawnObjesi;
    
    [Tooltip("Bu objenin spawn olacağı konum (Transform)")]
    public Transform spawnPozisyonu;
    
    [Tooltip("Spawn pozisyonu offset (opsiyonel)")]
    public Vector3 spawnPozisyonOffset = Vector3.zero;
    
    [Tooltip("Spawn rotasyonu offset (opsiyonel)")]
    public Vector3 spawnRotasyonOffset = Vector3.zero;
}

public class elementSelectorWithRay : MonoBehaviour
{
    [Header("Ray Ayarları")]
    [Tooltip("Ray'in başlayacağı obje (boş bırakılırsa bu obje kullanılır)")]
    public Transform rayBaslangicObje;
    
    [Tooltip("Ray'in yönü (varsayılan: -Z yönü)")]
    public Vector3 rayYonu = Vector3.back; // Vector3.back = -Z yönü
    
    [Tooltip("Ray'in uzunluğu")]
    public float rayUzunlugu = 10f;
    
    [Header("Görselleştirme")]
    [Tooltip("Ray'i oyunda göster")]
    public bool rayGoster = true;
    
    [Tooltip("Ray'in rengi (çarpma durumunda)")]
    public Color rayRengi = Color.red;
    
    [Tooltip("Ray'in rengi (çarpmadığında)")]
    public Color rayRengiCarpmaYok = Color.gray;
    
    [Tooltip("Ray çizgisinin kalınlığı")]
    public float rayKalinligi = 0.02f;
    
    [Header("VR Kontrol Ayarları")]
    [Tooltip("Sol veya sağ controller")]
    public XRNode controllerNode = XRNode.RightHand;
    
    [Header("Mod Kontrol")]
    [Tooltip("Selector modu başlangıçta aktif mi?")]
    public bool baslangictaAktif = false;
    
    [Header("Tag ve Obje Eşleşmeleri")]
    [Tooltip("Tag ve spawn edilecek obje eşleşmelerini buraya ekleyin")]
    public List<TagObjeEslesmesi> tagObjeListesi = new List<TagObjeEslesmesi>();
    
    [Header("Spawn Ayarları")]
    [Tooltip("Spawn edilen objelerin parent'ı (hepsini organize etmek için)")]
    public Transform spawnParent;
    
    [Header("Window Element Hareket Ayarları")]
    [Tooltip("windowElement tag'ine sahip obje hareket hızı çarpanı")]
    public float windowHareketHizi = 1f;
    
    [Tooltip("windowElement objesinin maksimum hareket mesafesi")]
    public float maxHareketMesafesi = 5f;
    
    [Header("Custom Element Sistemi")]
    [Tooltip("JSON'dan element spawn etme sistemini kullan")]
    public bool jsonSistemiKullan = true;
    
    [Tooltip("CustomElement Prefab (ElementMaterial ve DroppedElement child'ları ile)")]
    public GameObject customElementPrefab;
    
    [Header("Element Button'ları")]
    [Tooltip("Sahneye yerleştirilmiş element button'ları")]
    public List<ElementButton> elementButtons = new List<ElementButton>();
    
    [Header("Spawn Pozisyonları")]
    [Tooltip("Element spawn olabilecek pozisyonlar (rastgele seçilecek)")]
    public List<Transform> spawnPozisyonlari = new List<Transform>();
    
    [Tooltip("Spawn pozisyonu yoksa varsayılan offset")]
    public Vector3 varsayilanSpawnOffset = new Vector3(0, 0.2f, 0);
    
    [Header("Görsel Efektler")]
    [Tooltip("Button tıklandığında highlight süresi (saniye)")]
    public float highlightSuresi = 0.2f;
    
    [Header("Debug")]
    public bool debugMode = false;

    private InputDevice controller;
    private bool oncekiTriggerDurumu = false;
    private bool oncekiATusuDurumu = false;
    private RaycastHit sonHit;
    private bool rayCarpiyor = false;
    private LineRenderer lineRenderer;
    private bool modAktif = false;
    
    // Window Element hareket değişkenleri
    private bool windowElementTutuluyor = false;
    private Transform tutulanWindowElement = null;
    private Vector3 tutmaBaslangicOfset;
    private Vector3 oncekiControllerPozisyonu;
    
    // JSON Element sistemi
    private ElementsData elementsData;
    private Dictionary<string, ElementInfo> elementDictionary = new Dictionary<string, ElementInfo>();
    
    // Button mapping (GameObject → ElementTag)
    private Dictionary<GameObject, ElementButton> buttonMapping = new Dictionary<GameObject, ElementButton>();
    
    // Highlight coroutine takibi
    private Dictionary<GameObject, UnityEngine.Coroutine> activeHighlights = new Dictionary<GameObject, UnityEngine.Coroutine>();

    void Start()
    {
        // Eğer başlangıç objesi atanmamışsa, bu objeyi kullan
        if (rayBaslangicObje == null)
        {
            rayBaslangicObje = transform;
        }
        
        // JSON sistemini yükle
        if (jsonSistemiKullan)
        {
            LoadElementsFromJSON();
        }
        
        // Button mapping'leri yükle
        LoadButtonMappings();
        
        // Spawn pozisyonlarını kontrol et
        ValidateSpawnPositions();
        
        // Mod durumunu başlat
        modAktif = baslangictaAktif;
        
        // Controller'ı al
        controller = InputDevices.GetDeviceAtXRNode(controllerNode);
        
        // LineRenderer ekle ve ayarla
        lineRenderer = gameObject.GetComponent<LineRenderer>();
        if (lineRenderer == null)
        {
            lineRenderer = gameObject.AddComponent<LineRenderer>();
        }
        
        // LineRenderer ayarları
        lineRenderer.startWidth = rayKalinligi;
        lineRenderer.endWidth = rayKalinligi;
        lineRenderer.positionCount = 2;
        lineRenderer.useWorldSpace = true;
        
        // Materyal oluştur (basit bir shader kullan)
        lineRenderer.material = new Material(Shader.Find("Sprites/Default"));
        lineRenderer.startColor = rayRengi;
        lineRenderer.endColor = rayRengi;
        
        // Mod kapalıysa LineRenderer'ı kapat
        lineRenderer.enabled = modAktif;
        
        Debug.Log($"Element Selector Modu: {(modAktif ? "Aktif" : "Kapalı")}");
    }
    
    void LoadButtonMappings()
    {
        buttonMapping.Clear();
        
        int validCount = 0;
        foreach (var button in elementButtons)
        {
            if (button.buttonObject != null && !string.IsNullOrEmpty(button.elementTag))
            {
                buttonMapping[button.buttonObject] = button;
                validCount++;
                
                if (debugMode)
                    Debug.Log($"✅ Button eşlendi: {button.buttonObject.name} → Element: {button.elementTag}");
            }
            else
            {
                Debug.LogWarning($"⚠️ Geçersiz button mapping: {(button.buttonObject != null ? button.buttonObject.name : "NULL")}");
            }
        }
        
        if (debugMode)
            Debug.Log($"📋 Toplam {validCount} button yüklendi");
    }
    
    void ValidateSpawnPositions()
    {
        if (spawnPozisyonlari == null || spawnPozisyonlari.Count == 0)
        {
            Debug.LogWarning("⚠️ Spawn pozisyonları atanmamış! Ray çarpma noktası kullanılacak.");
        }
        else
        {
            // Null pozisyonları temizle
            spawnPozisyonlari.RemoveAll(pos => pos == null);
            
            if (debugMode)
                Debug.Log($"📍 {spawnPozisyonlari.Count} spawn pozisyonu hazır");
        }
    }
    
    void LoadElementsFromJSON()
    {
        TextAsset jsonFile = Resources.Load<TextAsset>("Elements");
        
        if (jsonFile != null)
        {
            elementsData = JsonUtility.FromJson<ElementsData>(jsonFile.text);
            
            // Dictionary oluştur (hızlı erişim için)
            foreach (var element in elementsData.elements)
            {
                elementDictionary[element.tag] = element;
            }
            
            if (debugMode)
                Debug.Log($"✅ Elements.json yüklendi: {elementsData.elements.Count} element bulundu");
        }
        else
        {
            Debug.LogError("❌ Elements.json dosyası Resources klasöründe bulunamadı!");
        }
    }

    void Update()
    {
        // Controller bağlantısını kontrol et
        if (!controller.isValid)
        {
            controller = InputDevices.GetDeviceAtXRNode(controllerNode);
        }
        
        // A tuşu kontrolü (mod açma/kapama)
        ATusuKontrol();
        
        // Mod aktifse raycast ve trigger kontrolünü çalıştır
        if (modAktif)
        {
            RayCast();
            TriggerKontrol();
            
            // WindowElement tutuluyorsa hareketi güncelle
            if (windowElementTutuluyor)
            {
                WindowElementHareketEttir();
            }
        }
        else
        {
            // Mod kapalıysa LineRenderer'ı kapat
            if (lineRenderer != null)
            {
                lineRenderer.enabled = false;
            }
            
            // Window element tutuluyorsa bırak
            if (windowElementTutuluyor)
            {
                WindowElementBirak();
            }
        }
    }

    void ATusuKontrol()
    {
        // A tuşunu oku (Primary Button = A tuşu sağ controller'da)
        bool aTusuBasili = false;
        if (controller.TryGetFeatureValue(CommonUsages.primaryButton, out bool aValue))
        {
            aTusuBasili = aValue;
        }
        
        // A tuşuna basıldığı an (edge detection)
        if (aTusuBasili && !oncekiATusuDurumu)
        {
            // Modu toggle et
            modAktif = !modAktif;
            Debug.Log($"Element Selector Modu: {(modAktif ? "AKTİF" : "KAPALI")}");
        }
        
        oncekiATusuDurumu = aTusuBasili;
    }
    
    void RayCast()
    {
        // Başlangıç noktası ve yön hesaplama
        Vector3 baslangicNoktasi = rayBaslangicObje.position;
        Vector3 yon = rayBaslangicObje.TransformDirection(rayYonu.normalized);
        
        // Raycast yapma
        RaycastHit hit;
        if (Physics.Raycast(baslangicNoktasi, yon, out hit, rayUzunlugu))
        {
            // Ray bir şeye çarptı
            rayCarpiyor = true;
            sonHit = hit;
            
            // Ray'i çarpma noktasına kadar göster (mod ve rayGoster aktifse)
            if (modAktif && rayGoster && lineRenderer != null)
            {
                lineRenderer.enabled = true;
                lineRenderer.SetPosition(0, baslangicNoktasi);
                lineRenderer.SetPosition(1, hit.point);
                lineRenderer.startColor = rayRengi;
                lineRenderer.endColor = rayRengi;
            }
        }
        else
        {
            // Ray hiçbir şeye çarpmadı
            rayCarpiyor = false;
            
            // Ray'in tamamını göster (mod ve rayGoster aktifse)
            if (modAktif && rayGoster && lineRenderer != null)
            {
                lineRenderer.enabled = true;
                lineRenderer.SetPosition(0, baslangicNoktasi);
                lineRenderer.SetPosition(1, baslangicNoktasi + yon * rayUzunlugu);
                lineRenderer.startColor = rayRengiCarpmaYok;
                lineRenderer.endColor = rayRengiCarpmaYok;
            }
        }
        
        // Ray gösterilmiyorsa veya mod kapalıysa LineRenderer'ı kapat
        if ((!rayGoster || !modAktif) && lineRenderer != null)
        {
            lineRenderer.enabled = false;
        }
    }
    
    void TriggerKontrol()
    {
        // Trigger değerini oku
        bool triggerBasili = false;
        if (controller.TryGetFeatureValue(CommonUsages.triggerButton, out bool triggerValue))
        {
            triggerBasili = triggerValue;
        }
        
        // Trigger'a basıldığı an (edge detection)
        if (triggerBasili && !oncekiTriggerDurumu)
        {
            OnTriggerPressed();
        }
        
        // Trigger bırakıldığı an
        if (!triggerBasili && oncekiTriggerDurumu)
        {
            OnTriggerReleased();
        }
        
        oncekiTriggerDurumu = triggerBasili;
    }
    
    void OnTriggerPressed()
    {
        // Ray bir şeye çarpıyor mu kontrol et
        if (!rayCarpiyor) return;
        
        GameObject carpilanObje = sonHit.collider.gameObject;
        
        // windowElement tag'i ise objeyi tut
        if (carpilanObje.CompareTag("windowElement"))
        {
            WindowElementTut();
            return;
        }
        
        // Çarpılan obje button mapping'de var mı?
        if (buttonMapping.ContainsKey(carpilanObje))
        {
            ElementButton button = buttonMapping[carpilanObje];
            
            if (debugMode)
                Debug.Log($"🔘 Button tıklandı: {button.buttonObject.name} → Element: {button.elementTag}");
            
            // Button highlight efekti
            HighlightButton(button);
            
            // JSON sistemi aktifse element spawn et
            if (jsonSistemiKullan && elementDictionary.ContainsKey(button.elementTag))
            {
                SpawnCustomElement(button.elementTag);
                return;
            }
            else
            {
                Debug.LogWarning($"⚠️ Element bilgisi bulunamadı: {button.elementTag}");
                return;
            }
        }
        
        // Button değilse, eski tag sistemini dene
        string carpilanTag = carpilanObje.tag;
        
        // JSON sistemi aktifse, tag'e göre kontrol et
        if (jsonSistemiKullan && elementDictionary.ContainsKey(carpilanTag))
        {
            SpawnCustomElement(carpilanTag);
            return;
        }
        
        // JSON'da bulunamazsa veya sistem kapalıysa, eski sistemi kullan
        foreach (TagObjeEslesmesi eslesme in tagObjeListesi)
        {
            if (eslesme.tag == carpilanTag && eslesme.spawnObjesi != null)
            {
                SpawnObje(eslesme);
                if (debugMode)
                    Debug.Log($"Spawn edildi (eski sistem): {eslesme.spawnObjesi.name} - Tag: {carpilanTag}");
                return;
            }
        }
        
        if (debugMode)
            Debug.Log($"⚠️ Eşleşme bulunamadı: {carpilanObje.name}");
    }
    
    void OnTriggerReleased()
    {
        // WindowElement tutuluyorsa bırak
        if (windowElementTutuluyor)
        {
            WindowElementBirak();
        }
    }
    
    void SpawnObje(TagObjeEslesmesi eslesme)
    {
        Vector3 spawnPozisyon;
        Quaternion spawnRotasyon;
        
        // Bu eşleşme için belirlenen konumda spawn et
        if (eslesme.spawnPozisyonu != null)
        {
            spawnPozisyon = eslesme.spawnPozisyonu.position + eslesme.spawnPozisyonOffset;
            spawnRotasyon = eslesme.spawnPozisyonu.rotation * Quaternion.Euler(eslesme.spawnRotasyonOffset);
            if (debugMode)
                Debug.Log($"Spawn yapılıyor - Obje: {eslesme.spawnObjesi.name}, Konum: {eslesme.spawnPozisyonu.name}");
        }
        else
        {
            // Eğer bu eşleşme için spawn konumu atanmamışsa uyarı ver
            Debug.LogError($"HATA: '{eslesme.tag}' tag'i için spawn pozisyonu atanmamış! Lütfen Inspector'dan Tag Obje Listesi'nde her eşleşmeye bir Transform atayın.");
            spawnPozisyon = sonHit.point + eslesme.spawnPozisyonOffset;
            spawnRotasyon = Quaternion.Euler(eslesme.spawnRotasyonOffset);
        }
        
        // Objeyi spawn et
        GameObject spawnedilenObje = Instantiate(eslesme.spawnObjesi, spawnPozisyon, spawnRotasyon);
        
        // Eğer parent belirlenmiş ise, spawn edilen objeyi bu parent'ın altına koy
        if (spawnParent != null)
        {
            spawnedilenObje.transform.SetParent(spawnParent);
            if (debugMode)
                Debug.Log($"Obje '{spawnParent.name}' parent'ının altına yerleştirildi");
        }
    }
    
    void SpawnCustomElement(string elementTag)
    {
        if (customElementPrefab == null)
        {
            Debug.LogError("❌ Custom Element Prefab atanmamış!");
            return;
        }
        
        if (!elementDictionary.ContainsKey(elementTag))
        {
            Debug.LogWarning($"⚠️ Element bilgisi bulunamadı: {elementTag}");
            return;
        }
        
        ElementInfo elementInfo = elementDictionary[elementTag];
        
        if (debugMode)
            Debug.Log($"🧪 Element spawn ediliyor: {elementInfo.name} ({elementInfo.symbol})");
        
        // Rastgele spawn pozisyonu seç
        Vector3 spawnPosition;
        Quaternion spawnRotation;
        
        if (spawnPozisyonlari != null && spawnPozisyonlari.Count > 0)
        {
            // Rastgele bir spawn pozisyonu seç
            int randomIndex = Random.Range(0, spawnPozisyonlari.Count);
            Transform selectedSpawn = spawnPozisyonlari[randomIndex];
            
            spawnPosition = selectedSpawn.position;
            spawnRotation = selectedSpawn.rotation;
            
            if (debugMode)
                Debug.Log($"📍 Spawn pozisyonu seçildi: {selectedSpawn.name} (#{randomIndex})");
        }
        else
        {
            // Liste boşsa ray çarpma noktası + offset kullan
            spawnPosition = sonHit.point + varsayilanSpawnOffset;
            spawnRotation = Quaternion.identity;
            
            if (debugMode)
                Debug.Log($"📍 Varsayılan spawn pozisyonu kullanıldı (ray hit + offset)");
        }
        
        // Custom element'i instantiate et
        GameObject newElement = Instantiate(customElementPrefab, spawnPosition, spawnRotation);
        
        // Parent ayarla
        if (spawnParent != null)
        {
            newElement.transform.SetParent(spawnParent);
        }
        
        // Element rengini al
        Color elementColor = elementInfo.liquidColor.ToColor();
        
        // ElementMaterial child'ını bul ve materyali ayarla
        Transform elementMaterial = FindChildRecursive(newElement.transform, "ElementMaterial");
        if (elementMaterial != null)
        {
            Renderer renderer = elementMaterial.GetComponent<Renderer>();
            if (renderer != null)
            {
                // Materyali klonla
                Material clonedMaterial = new Material(renderer.material);
                clonedMaterial.color = elementColor;
                
                if (clonedMaterial.HasProperty("_Color"))
                {
                    clonedMaterial.SetColor("_Color", elementColor);
                }
                
                // Transparency ayarları
                if (elementColor.a < 1.0f)
                {
                    SetMaterialTransparent(clonedMaterial);
                }
                
                renderer.material = clonedMaterial;
                
                if (debugMode)
                    Debug.Log($"✅ ElementMaterial materyali ayarlandı: {elementColor}");
            }
            else
            {
                Debug.LogWarning("⚠️ ElementMaterial'da Renderer bulunamadı!");
            }
        }
        else
        {
            Debug.LogWarning("⚠️ 'ElementMaterial' child'ı bulunamadı!");
        }
        
        // DroppedElement child'ını bul ve materyali + tag'i ayarla
        Transform droppedElement = FindChildRecursive(newElement.transform, "DroppedElement");
        if (droppedElement != null)
        {
            // Materyali ayarla
            Renderer renderer = droppedElement.GetComponent<Renderer>();
            if (renderer != null)
            {
                // Materyali klonla
                Material clonedMaterial = new Material(renderer.material);
                clonedMaterial.color = elementColor;
                
                if (clonedMaterial.HasProperty("_Color"))
                {
                    clonedMaterial.SetColor("_Color", elementColor);
                }
                
                // Transparency ayarları
                if (elementColor.a < 1.0f)
                {
                    SetMaterialTransparent(clonedMaterial);
                }
                
                renderer.material = clonedMaterial;
                
                if (debugMode)
                    Debug.Log($"✅ DroppedElement materyali ayarlandı: {elementColor}");
            }
            else
            {
                Debug.LogWarning("⚠️ DroppedElement'te Renderer bulunamadı!");
            }
            
            // Tag'i ata
            droppedElement.gameObject.tag = elementTag;
            
            if (debugMode)
                Debug.Log($"✅ DroppedElement tag'i ayarlandı: {elementTag}");
        }
        else
        {
            Debug.LogWarning("⚠️ 'DroppedElement' child'ı bulunamadı!");
        }
        
        // Yeni element objesinin ismini ayarla
        newElement.name = $"Element_{elementInfo.symbol}_{elementInfo.name}";
        
        if (debugMode)
            Debug.Log($"🎉 Element oluşturuldu: {elementInfo.name} ({elementInfo.symbol})");
    }
    
    // Recursive child bulma fonksiyonu
    Transform FindChildRecursive(Transform parent, string childName)
    {
        foreach (Transform child in parent)
        {
            if (child.name == childName)
            {
                return child;
            }
            
            Transform found = FindChildRecursive(child, childName);
            if (found != null)
            {
                return found;
            }
        }
        return null;
    }
    
    // Materyali transparent yap
    void SetMaterialTransparent(Material material)
    {
        // Standard shader için transparency ayarları
        if (material.shader.name.Contains("Standard"))
        {
            material.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
            material.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            material.SetInt("_ZWrite", 0);
            material.DisableKeyword("_ALPHATEST_ON");
            material.EnableKeyword("_ALPHABLEND_ON");
            material.DisableKeyword("_ALPHAPREMULTIPLY_ON");
            material.renderQueue = 3000;
        }
    }
    
    // ===== WINDOW ELEMENT HAREKET ETTİRME FONKSİYONLARI =====
    
    void WindowElementTut()
    {
        if (windowElementTutuluyor) return; // Zaten tutuluyorsa çık
        
        // Çarpılan objeyi al
        GameObject carpilanObje = sonHit.collider.gameObject;
        
        // windowElement tag'ine sahip en üst parent'ı bul
        Transform windowElement = CarpilanObjeyiVeyaParentiniBul(carpilanObje.transform, "windowElement");
        
        if (windowElement != null)
        {
            windowElementTutuluyor = true;
            tutulanWindowElement = windowElement;
            
            // Başlangıç ofsetini hesapla (controller ile obje arasındaki mesafe)
            tutmaBaslangicOfset = tutulanWindowElement.position - rayBaslangicObje.position;
            oncekiControllerPozisyonu = rayBaslangicObje.position;
            
            Debug.Log($"windowElement tutuldu: {tutulanWindowElement.name}");
        }
    }
    
    void WindowElementBirak()
    {
        if (!windowElementTutuluyor) return;
        
        Debug.Log($"windowElement bırakıldı: {tutulanWindowElement.name}");
        
        windowElementTutuluyor = false;
        tutulanWindowElement = null;
    }
    
    void WindowElementHareketEttir()
    {
        if (!windowElementTutuluyor || tutulanWindowElement == null) return;
        
        // Controller'ın mevcut pozisyonu
        Vector3 controllerPozisyonu = rayBaslangicObje.position;
        
        // Controller'ın hareket farkını hesapla
        Vector3 hareketFarki = controllerPozisyonu - oncekiControllerPozisyonu;
        
        // Yeni pozisyonu hesapla
        Vector3 yeniPozisyon = tutulanWindowElement.position + (hareketFarki * windowHareketHizi);
        
        // Maksimum hareket mesafesini kontrol et (isteğe bağlı)
        if (maxHareketMesafesi > 0)
        {
            Vector3 baslangicPozisyonu = oncekiControllerPozisyonu + tutmaBaslangicOfset;
            float mesafe = Vector3.Distance(yeniPozisyon, baslangicPozisyonu);
            
            if (mesafe > maxHareketMesafesi)
            {
                // Mesafe limiti aşıldıysa, limitte tut
                Vector3 yon = (yeniPozisyon - baslangicPozisyonu).normalized;
                yeniPozisyon = baslangicPozisyonu + yon * maxHareketMesafesi;
            }
        }
        
        // Pozisyonu güncelle
        tutulanWindowElement.position = yeniPozisyon;
        
        // Bir sonraki frame için controller pozisyonunu kaydet
        oncekiControllerPozisyonu = controllerPozisyonu;
    }
    
    // Çarpılan objeyi veya windowElement tag'ine sahip parent'ını bul
    Transform CarpilanObjeyiVeyaParentiniBul(Transform obj, string arananTag)
    {
        Transform current = obj;
        
        // Yukarı doğru parent'ları kontrol et
        while (current != null)
        {
            if (current.CompareTag(arananTag))
            {
                return current;
            }
            current = current.parent;
        }
        
        return null;
    }
    
    // ===== BUTTON HIGHLIGHT FONKSİYONLARI =====
    
    void HighlightButton(ElementButton button)
    {
        if (button.buttonObject == null) return;
        
        // Önceki highlight varsa durdur
        if (activeHighlights.ContainsKey(button.buttonObject))
        {
            StopCoroutine(activeHighlights[button.buttonObject]);
            activeHighlights.Remove(button.buttonObject);
        }
        
        // Yeni highlight başlat
        if (button.highlightMaterial != null || button.normalMaterial != null)
        {
            UnityEngine.Coroutine routine = StartCoroutine(HighlightCoroutine(button));
            activeHighlights[button.buttonObject] = routine;
        }
    }
    
    System.Collections.IEnumerator HighlightCoroutine(ElementButton button)
    {
        Renderer renderer = button.buttonObject.GetComponent<Renderer>();
        
        if (renderer == null)
        {
            yield break;
        }
        
        Material originalMaterial = renderer.material;
        
        // Highlight materiali varsa uygula
        if (button.highlightMaterial != null)
        {
            renderer.material = button.highlightMaterial;
            
            if (debugMode)
                Debug.Log($"✨ Button highlight: {button.buttonObject.name}");
        }
        
        // Belirli süre bekle
        yield return new WaitForSeconds(highlightSuresi);
        
        // Normal materiali geri yükle
        if (button.normalMaterial != null)
        {
            renderer.material = button.normalMaterial;
        }
        else
        {
            renderer.material = originalMaterial;
        }
        
        // Dictionary'den kaldır
        if (activeHighlights.ContainsKey(button.buttonObject))
        {
            activeHighlights.Remove(button.buttonObject);
        }
    }
}
