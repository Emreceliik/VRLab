using UnityEngine;
using UnityEngine.XR;
using System.Collections.Generic;
using System.Linq;

[System.Serializable]
public class ChemicalReactionsData
{
    public List<ChemicalReaction> reactions;
}

[System.Serializable]
public class ChemicalReaction
{
    public string name;
    public List<ReactantData> reactants;
    public ProductData product;
}

[System.Serializable]
public class ReactantData
{
    public string element;
    public int count;
}

[System.Serializable]
public class ProductData
{
    public string type; // "solid", "liquid", "gas"
    public string temperature; // "normal", "hot", "cold"
    public ColorData color;
    public bool explosion = false; // Tepkime patlama yapıyor mu?
}

[System.Serializable]
public class ColorData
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

public class ChemicalReactionController : MonoBehaviour
{
    [Header("Referanslar")]
    [Tooltip("elementCheckerCollider scripti olan obje")]
    public elementCheckerCollider elementChecker;
    
    [Header("Ürün Objeleri (Tür Bazlı)")]
    [Tooltip("KATI tepkime ürünü objesi")]
    public GameObject productKatiObject;
    
    [Tooltip("KATI ürün için renk uygulanacak renderer'lar")]
    public List<Renderer> katiRenderers = new List<Renderer>();
    
    [Space(10)]
    [Tooltip("SIVI tepkime ürünü objesi")]
    public GameObject productSiviObject;
    
    [Tooltip("SIVI ürün için renk uygulanacak renderer'lar")]
    public List<Renderer> siviRenderers = new List<Renderer>();
    
    [Space(10)]
    [Tooltip("GAZ tepkime ürünü objesi")]
    public GameObject productGazObject;
    
    [Tooltip("GAZ ürün için renk uygulanacak renderer'lar")]
    public List<Renderer> gazRenderers = new List<Renderer>();
    
    [Tooltip("Beherglass objesi (temizlemek için)")]
    public GameObject beherGlass;
    
    [Header("Patlama Efekti")]
    [Tooltip("Patlama particle sistemi (tepkime patlarsa oynatılır)")]
    public ParticleSystem explosionParticleSystem;
    
    [Tooltip("Patlama ses efekti (opsiyonel)")]
    public AudioSource explosionSound;
    
    [Tooltip("Patlama kamera sarsıntısı süresi")]
    public float explosionCameraShakeDuration = 0.5f;
    
    [Tooltip("Patlama kamera sarsıntısı şiddeti")]
    public float explosionCameraShakeIntensity = 0.2f;
    
    [Header("Custom Element Sistemi")]
    [Tooltip("Custom Element Prefab (yeni element oluşturmak için)")]
    public GameObject customElementPrefab;
    
    [Tooltip("Yeni elementi spawn etme pozisyonu")]
    public Transform spawnPoint;
    
    [Header("VR Ayarları")]
    [Tooltip("Sağ kontrolcü inputları")]
    private InputDevice rightController;
    
    [Tooltip("Sol kontrolcü inputları")]
    private InputDevice leftController;
    
    // Tuş durumları (button down tespiti için)
    private bool previousBButtonState = false;
    private bool previousXButtonState = false;
    private bool previousYButtonState = false;
    
    [Header("JSON Data")]
    private ChemicalReactionsData reactionsData;
    
    [Header("Tepkime Durumu")]
    private ChemicalReaction lastReaction;
    private Color lastProductColor;
    private bool hasActiveReaction = false;
    
    [Header("Debug")]
    public bool debugMode = true;
    
    void Start()
    {
        // JSON dosyasını yükle
        LoadReactionsFromJSON();
        
        // Kontrolcüleri bul
        InitializeControllers();
        
        // Ürün objelerini başlangıçta deaktif et
        DeactivateAllProductObjects();
    }
    
    void DeactivateAllProductObjects()
    {
        if (productKatiObject != null)
            productKatiObject.SetActive(false);
        
        if (productSiviObject != null)
            productSiviObject.SetActive(false);
        
        if (productGazObject != null)
        {
            // Gaz efektlerini durdur
            GasFloatEffect floatEffect = productGazObject.GetComponent<GasFloatEffect>();
            if (floatEffect != null)
                floatEffect.StopEffect();
            
            GasChildRotation childRotation = productGazObject.GetComponent<GasChildRotation>();
            if (childRotation != null)
                childRotation.StopRotation();
            
            productGazObject.SetActive(false);
        }
        
        if (debugMode)
            Debug.Log("🔴 Tüm ürün objeleri deaktif edildi");
    }
    
    void Update()
    {
        // Kontrolcü bağlantılarını kontrol et
        if (!rightController.isValid || !leftController.isValid)
        {
            InitializeControllers();
        }
        
        // SAĞ KONTROLCÜ - B tuşu: Tepkime başlat (ButtonDown - sadece bir kere)
        bool bButtonPressed;
        rightController.TryGetFeatureValue(CommonUsages.secondaryButton, out bButtonPressed);
        
        if (bButtonPressed && !previousBButtonState) // Yeni basıldı
        {
            CheckAndPerformReaction();
        }
        previousBButtonState = bButtonPressed;
        
        // SOL KONTROLCÜ - X tuşu: Beher'i temizle (ButtonDown - sadece bir kere)
        bool xButtonPressed;
        leftController.TryGetFeatureValue(CommonUsages.primaryButton, out xButtonPressed);
        
        if (xButtonPressed && !previousXButtonState) // Yeni basıldı
        {
            ClearBeherGlass();
        }
        previousXButtonState = xButtonPressed;
        
        // SOL KONTROLCÜ - Y tuşu: Yeni custom element oluştur (ButtonDown - sadece bir kere)
        bool yButtonPressed;
        leftController.TryGetFeatureValue(CommonUsages.secondaryButton, out yButtonPressed);
        
        if (yButtonPressed && !previousYButtonState) // Yeni basıldı
        {
            CreateCustomElement();
        }
        previousYButtonState = yButtonPressed;
    }
    
    void InitializeControllers()
    {
        // Sağ kontrolcü
        var rightHandDevices = new List<InputDevice>();
        InputDevices.GetDevicesAtXRNode(XRNode.RightHand, rightHandDevices);
        
        if (rightHandDevices.Count > 0)
        {
            rightController = rightHandDevices[0];
            if (debugMode)
                Debug.Log("Sağ kontrolcü bulundu: " + rightController.name);
        }
        
        // Sol kontrolcü
        var leftHandDevices = new List<InputDevice>();
        InputDevices.GetDevicesAtXRNode(XRNode.LeftHand, leftHandDevices);
        
        if (leftHandDevices.Count > 0)
        {
            leftController = leftHandDevices[0];
            if (debugMode)
                Debug.Log("Sol kontrolcü bulundu: " + leftController.name);
        }
    }
    
    void LoadReactionsFromJSON()
    {
        TextAsset jsonFile = Resources.Load<TextAsset>("ChemicalReactions");
        
        if (jsonFile != null)
        {
            reactionsData = JsonUtility.FromJson<ChemicalReactionsData>(jsonFile.text);
            
            if (debugMode)
                Debug.Log($"JSON yüklendi: {reactionsData.reactions.Count} tepkime bulundu");
        }
        else
        {
            Debug.LogError("ChemicalReactions.json dosyası Resources klasöründe bulunamadı!");
        }
    }
    
    void CheckAndPerformReaction()
    {
        if (elementChecker == null)
        {
            Debug.LogWarning("elementChecker referansı atanmamış!");
            return;
        }
        
        if (reactionsData == null || reactionsData.reactions == null)
        {
            Debug.LogWarning("Tepkime verisi yüklenmemiş!");
            return;
        }
        
        // Trigger içindeki element tag'lerini say
        Dictionary<string, int> elementCounts = CountElements(elementChecker.insideTheCollidersObjectsTags);
        
        if (debugMode)
        {
            Debug.Log("=== Trigger İçindeki Elementler ===");
            foreach (var kvp in elementCounts)
            {
                Debug.Log($"{kvp.Key}: {kvp.Value} adet");
            }
        }
        
        // Her tepkimeyi kontrol et
        foreach (var reaction in reactionsData.reactions)
        {
            if (CheckReactionMatch(elementCounts, reaction.reactants))
            {
                PerformReaction(reaction);
                return;
            }
        }
        
        if (debugMode)
            Debug.Log("Hiçbir tepkime şartı karşılanmadı!");
    }
    
    Dictionary<string, int> CountElements(List<string> tags)
    {
        Dictionary<string, int> counts = new Dictionary<string, int>();
        
        foreach (string tag in tags)
        {
            if (counts.ContainsKey(tag))
            {
                counts[tag]++;
            }
            else
            {
                counts[tag] = 1;
            }
        }
        
        return counts;
    }
    
    bool CheckReactionMatch(Dictionary<string, int> available, List<ReactantData> required)
    {
        // Gerekli elementleri dictionary'e dönüştür
        Dictionary<string, int> requiredDict = new Dictionary<string, int>();
        foreach (var reactant in required)
        {
            requiredDict[reactant.element] = reactant.count;
        }
        
        // Gerekli tüm elementler mevcut mu ve yeterli miktarda mı kontrol et
        foreach (var kvp in requiredDict)
        {
            if (!available.ContainsKey(kvp.Key) || available[kvp.Key] != kvp.Value)
            {
                return false;
            }
        }
        
        // Fazladan element var mı kontrol et (tam eşleşme)
        if (available.Count != requiredDict.Count)
        {
            return false;
        }
        
        return true;
    }
    
    void PerformReaction(ChemicalReaction reaction)
    {
        if (debugMode)
            Debug.Log($"=== TEPKİME GERÇEKLEŞTİ: {reaction.name} ===");
        
        // Son tepkime bilgisini kaydet
        lastReaction = reaction;
        lastProductColor = reaction.product.color.ToColor();
        hasActiveReaction = true;
        
        // Önce tüm ürün objelerini deaktif et
        DeactivateAllProductObjects();
        
        // Ürün türüne göre doğru objeyi ve renderer listesini seç
        GameObject activeProductObject = null;
        List<Renderer> targetRenderers = null;
        
        switch (reaction.product.type.ToLower())
        {
            case "solid":
            case "katı":
                activeProductObject = productKatiObject;
                targetRenderers = katiRenderers;
                if (debugMode) Debug.Log("🧊 KATI ürün objesi aktif ediliyor");
                break;
            
            case "liquid":
            case "sıvı":
                activeProductObject = productSiviObject;
                targetRenderers = siviRenderers;
                if (debugMode) Debug.Log("💧 SIVI ürün objesi aktif ediliyor");
                break;
            
            case "gas":
            case "gaz":
                activeProductObject = productGazObject;
                targetRenderers = gazRenderers;
                if (debugMode) Debug.Log("💨 GAZ ürün objesi aktif ediliyor");
                break;
            
            default:
                Debug.LogWarning($"⚠️ Bilinmeyen ürün türü: {reaction.product.type}");
                activeProductObject = productSiviObject;
                targetRenderers = siviRenderers;
                break;
        }
        
        // Seçilen objeyi aktif et
        if (activeProductObject != null)
        {
            activeProductObject.SetActive(true);
            
            // Public listeden renderer'ları kullan
            if (targetRenderers != null && targetRenderers.Count > 0)
            {
                Color newColor = reaction.product.color.ToColor();
                
                if (debugMode)
                    Debug.Log($"🎨 {targetRenderers.Count} renderer'a renk uygulanıyor...");
                
                foreach (Renderer renderer in targetRenderers)
                {
                    if (renderer == null)
                    {
                        Debug.LogWarning("⚠️ Listede null renderer bulundu, atlanıyor...");
                        continue;
                    }
                    
                    // Her renderer için materyali klonla
                    Material clonedMaterial = new Material(renderer.material);
                    clonedMaterial.color = newColor;
                    
                    // Eğer shader _Color özelliğini destekliyorsa
                    if (clonedMaterial.HasProperty("_Color"))
                    {
                        clonedMaterial.SetColor("_Color", newColor);
                    }
                    
                    // Transparency ayarları (eğer alpha < 1 ise)
                    if (newColor.a < 1.0f)
                    {
                        SetMaterialTransparent(clonedMaterial);
                    }
                    
                    // Klonlanmış materyali ata
                    renderer.material = clonedMaterial;
                    
                    if (debugMode)
                        Debug.Log($"  ✅ Renderer: {renderer.gameObject.name} → Renk uygulandı");
                }
                
                if (debugMode)
                {
                    Debug.Log($"📊 Materyal rengi: R:{newColor.r} G:{newColor.g} B:{newColor.b} A:{newColor.a}");
                    Debug.Log($"📦 Ürün tipi: {reaction.product.type}");
                    Debug.Log($"🌡️ Sıcaklık değişimi: {reaction.product.temperature}");
                }
            }
            else
            {
                Debug.LogWarning($"⚠️ {reaction.product.type} türü için renderer listesi boş! Inspector'dan renderer'ları atayın.");
            }
            
            // Sıcaklık efektleri (opsiyonel - particle efektleri vs. eklenebilir)
            ApplyTemperatureEffect(reaction.product.temperature);
            
            // Fizik özellikleri (opsiyonel - gaz, sıvı, katı için farklı davranışlar)
            ApplyPhysicalProperties(reaction.product.type, activeProductObject);
            
            // Patlama kontrolü
            if (reaction.product.explosion)
            {
                TriggerExplosion();
            }
        }
        else
        {
            Debug.LogWarning($"⚠️ {reaction.product.type} türü için ürün objesi atanmamış!");
        }
        
        // Tepkime tamamlandı - trigger içindeki objeleri sil ve listeleri temizle
        if (elementChecker != null)
        {
            elementChecker.ClearAllElements();
            
            if (debugMode)
                Debug.Log("✅ Reaktanlar tüketildi ve trigger temizlendi!");
        }
    }
    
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
    
    void ApplyTemperatureEffect(string temperature)
    {
        // Burada sıcaklık efektleri eklenebilir
        // Örneğin: particle sistemleri, ses efektleri, titreşim vs.
        
        switch (temperature)
        {
            case "hot":
                if (debugMode) Debug.Log("🔥 Tepkime ISINMA ile gerçekleşti!");
                // Burada ısınma efektleri eklenebilir
                break;
            case "cold":
                if (debugMode) Debug.Log("❄️ Tepkime SOĞUMA ile gerçekleşti!");
                // Burada soğuma efektleri eklenebilir
                break;
            case "normal":
                if (debugMode) Debug.Log("🌡️ Sıcaklık DEĞİŞMEDİ");
                break;
        }
    }
    
    void ApplyPhysicalProperties(string type, GameObject productObject)
    {
        if (productObject == null) return;
        
        // Burada fiziksel özellikler eklenebilir
        
        switch (type.ToLower())
        {
            case "solid":
            case "katı":
                if (debugMode) Debug.Log("🧊 Fiziksel özellik: KATI");
                // Rigidbody, collider ayarları
                // Katı objeler genelde sabittir
                break;
            
            case "liquid":
            case "sıvı":
                if (debugMode) Debug.Log("💧 Fiziksel özellik: SIVI");
                // Sıvı simülasyonu, shader efektleri
                // Akışkan davranış eklenebilir
                break;
            
            case "gas":
            case "gaz":
                if (debugMode) Debug.Log("💨 Fiziksel özellik: GAZ (yerinde hafif hareket)");
                // Gaz bulunduğu yerde kalır, hafif hareket edebilir
                // Rigidbody varsa gravity'yi kapat (yükselmesin)
                Rigidbody rb = productObject.GetComponent<Rigidbody>();
                if (rb != null)
                {
                    rb.useGravity = false;
                    rb.isKinematic = true; // Fizik etkileşimi olmasın, yerinde kalsın
                }
                
                // Hafif float efekti ekle (yerinde salınım hareketi)
                GasFloatEffect floatEffect = productObject.GetComponent<GasFloatEffect>();
                if (floatEffect == null)
                {
                    floatEffect = productObject.AddComponent<GasFloatEffect>();
                    if (debugMode) Debug.Log("  💨 GasFloatEffect component eklendi");
                }
                else
                {
                    floatEffect.StartEffect();
                    if (debugMode) Debug.Log("  💨 GasFloatEffect aktif edildi");
                }
                
                // Child mesh'leri döndür (satürn halkası efekti)
                GasChildRotation childRotation = productObject.GetComponent<GasChildRotation>();
                if (childRotation == null)
                {
                    childRotation = productObject.AddComponent<GasChildRotation>();
                    if (debugMode) Debug.Log("  🌀 GasChildRotation component eklendi");
                }
                else
                {
                    childRotation.StartRotation();
                    if (debugMode) Debug.Log("  🌀 GasChildRotation aktif edildi");
                }
                break;
        }
    }
    
    // Patlama efektini tetikle
    void TriggerExplosion()
    {
        if (debugMode)
            Debug.Log("💥 PATLAMA! Efektler tetikleniyor...");
        
        // Particle sistemi oynat
        if (explosionParticleSystem != null)
        {
            explosionParticleSystem.transform.position = beherGlass != null ? beherGlass.transform.position : transform.position;
            explosionParticleSystem.Play();
            
            if (debugMode)
                Debug.Log("  🎆 Patlama particle sistemi oynatıldı");
        }
        else
        {
            Debug.LogWarning("⚠️ Patlama particle sistemi atanmamış!");
        }
        
        // Ses efekti oynat
        if (explosionSound != null)
        {
            explosionSound.Play();
            
            if (debugMode)
                Debug.Log("  🔊 Patlama sesi oynatıldı");
        }
        
        // Kamera sarsıntısı (VR için)
        if (explosionCameraShakeDuration > 0 && explosionCameraShakeIntensity > 0)
        {
            StartCoroutine(CameraShakeCoroutine());
        }
    }
    
    // Kamera sarsıntısı coroutine
    System.Collections.IEnumerator CameraShakeCoroutine()
    {
        if (debugMode)
            Debug.Log("  📹 Kamera sarsıntısı başladı");
        
        // VR kamerayı bul (genelde MainCamera veya CenterEyeAnchor)
        Camera mainCamera = Camera.main;
        if (mainCamera == null)
        {
            yield break;
        }
        
        Transform cameraTransform = mainCamera.transform;
        Vector3 originalPosition = cameraTransform.localPosition;
        
        float elapsed = 0f;
        
        while (elapsed < explosionCameraShakeDuration)
        {
            float x = Random.Range(-1f, 1f) * explosionCameraShakeIntensity;
            float y = Random.Range(-1f, 1f) * explosionCameraShakeIntensity;
            float z = Random.Range(-1f, 1f) * explosionCameraShakeIntensity;
            
            cameraTransform.localPosition = originalPosition + new Vector3(x, y, z);
            
            elapsed += Time.deltaTime;
            yield return null;
        }
        
        // Kamerayı orijinal pozisyona geri getir
        cameraTransform.localPosition = originalPosition;
        
        if (debugMode)
            Debug.Log("  📹 Kamera sarsıntısı bitti");
    }
    
    // X Tuşu: Beherglass'ı temizle
    void ClearBeherGlass()
    {
        if (debugMode)
            Debug.Log("🧹 X Tuşu: Beherglass temizleniyor...");
        
        // Element checker'ı temizle
        if (elementChecker != null)
        {
            elementChecker.ClearAllElements();
        }
        
        // Tüm product object'leri deaktif et
        DeactivateAllProductObjects();
        
        // Beherglass'ı temizle (eğer içinde biriken bir şey varsa)
        if (beherGlass != null)
        {
            // Beherglass içindeki tüm child objeleri temizle
            foreach (Transform child in beherGlass.transform)
            {
                if (child.gameObject != beherGlass)
                {
                    Destroy(child.gameObject);
                }
            }
        }
        
        // Tepkime durumunu sıfırla
        hasActiveReaction = false;
        lastReaction = null;
        
        if (debugMode)
            Debug.Log("✅ Beherglass tamamen temizlendi!");
    }
    
    // Y Tuşu: Custom Element Oluştur
    void CreateCustomElement()
    {
        if (!hasActiveReaction)
        {
            if (debugMode)
                Debug.LogWarning("⚠️ Y Tuşu: Henüz aktif bir tepkime yok! Önce B tuşuna basarak tepkime oluşturun.");
            return;
        }
        
        if (customElementPrefab == null)
        {
            Debug.LogError("❌ Custom Element Prefab atanmamış!");
            return;
        }
        
        if (debugMode)
            Debug.Log($"🧪 Y Tuşu: {lastReaction.name} için custom element oluşturuluyor...");
        
        // Spawn pozisyonunu belirle
        Vector3 spawnPosition = spawnPoint != null ? spawnPoint.position : transform.position + Vector3.up * 0.5f;
        Quaternion spawnRotation = spawnPoint != null ? spawnPoint.rotation : Quaternion.identity;
        
        // Custom element'i instantiate et
        GameObject newElement = Instantiate(customElementPrefab, spawnPosition, spawnRotation);
        
        // Element tag'ini oluştur (örn: "H2O", "NaCl", "CO2")
        string elementTag = GetElementTagFromReaction(lastReaction);
        
        // Unity Tag sistemi için tag'i oluştur ve ata
        AddTagIfNotExists(elementTag);
        
        // ElementMaterial child'ını bul ve materyali ayarla
        Transform elementMaterial = FindChildRecursive(newElement.transform, "ElementMaterial");
        if (elementMaterial != null)
        {
            Renderer renderer = elementMaterial.GetComponent<Renderer>();
            if (renderer != null)
            {
                // Materyali klonla
                Material clonedMaterial = new Material(renderer.material);
                clonedMaterial.color = lastProductColor;
                
                if (clonedMaterial.HasProperty("_Color"))
                {
                    clonedMaterial.SetColor("_Color", lastProductColor);
                }
                
                // Transparency ayarları
                if (lastProductColor.a < 1.0f)
                {
                    SetMaterialTransparent(clonedMaterial);
                }
                
                renderer.material = clonedMaterial;
                
                if (debugMode)
                    Debug.Log($"✅ ElementMaterial materyali ayarlandı: {lastProductColor}");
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
                // Materyali klonla (ElementMaterial ile aynı)
                Material clonedMaterial = new Material(renderer.material);
                clonedMaterial.color = lastProductColor;
                
                if (clonedMaterial.HasProperty("_Color"))
                {
                    clonedMaterial.SetColor("_Color", lastProductColor);
                }
                
                // Transparency ayarları
                if (lastProductColor.a < 1.0f)
                {
                    SetMaterialTransparent(clonedMaterial);
                }
                
                renderer.material = clonedMaterial;
                
                if (debugMode)
                    Debug.Log($"✅ DroppedElement materyali ayarlandı: {lastProductColor}");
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
        newElement.name = $"CustomElement_{elementTag}";
        
        if (debugMode)
            Debug.Log($"🎉 Custom element oluşturuldu: {elementTag}");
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
    
    // Tepkimeden element tag'i oluştur
    string GetElementTagFromReaction(ChemicalReaction reaction)
    {
        // Tepkime isminden parantez içindeki formülü al
        // Örn: "Su Oluşumu (H2O)" -> "H2O"
        int startIndex = reaction.name.IndexOf('(');
        int endIndex = reaction.name.IndexOf(')');
        
        if (startIndex != -1 && endIndex != -1 && endIndex > startIndex)
        {
            string formula = reaction.name.Substring(startIndex + 1, endIndex - startIndex - 1);
            return formula.Trim();
        }
        
        // Eğer parantez yoksa, reactant'lardan oluştur
        string tag = "";
        foreach (var reactant in reaction.reactants)
        {
            tag += reactant.element;
            if (reactant.count > 1)
            {
                tag += reactant.count;
            }
        }
        
        return tag;
    }
    
    // Unity tag sistemi için tag ekle (Inspector'da manuel eklenmeli)
    void AddTagIfNotExists(string tag)
    {
        // NOT: Unity runtime'da tag ekleyemez!
        // Bu yüzden kullanıcıya console'da bilgi veriyoruz
        
        // Tag mevcut mu kontrol et
        try
        {
            GameObject.FindGameObjectWithTag(tag);
            // Tag var, hata yok
        }
        catch
        {
            // Tag yok
            Debug.LogWarning($"⚠️ TAG UYARISI: '{tag}' tag'i Unity'de tanımlı değil!\n" +
                           $"Lütfen Edit > Project Settings > Tags and Layers menüsünden '{tag}' tag'ini ekleyin.\n" +
                           $"Tag eklenene kadar 'Untagged' kullanılacak.");
        }
    }
}
