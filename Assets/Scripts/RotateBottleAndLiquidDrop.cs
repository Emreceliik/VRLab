using UnityEngine;
using UnityEngine.XR;
using System.Collections.Generic;

public class RotateBottleAndLiquidDrop : MonoBehaviour
{
    [Header("Rotation Settings")]
    [Tooltip("Minimum açı değeri (derece) - şişe bu açıdan fazla eğilirse su dökülür")]
    [SerializeField] private float minPouringAngle = 30f;
    
    [Tooltip("Maximum açı değeri (derece)")]
    [SerializeField] private float maxPouringAngle = 120f;
    
    [Tooltip("Hangi eksende kontrol yapılacak (X, Z veya Both)")]
    [SerializeField] private RotationAxis rotationAxisToCheck = RotationAxis.Both;
    
    [Header("Liquid Drop Settings")]
    [Tooltip("Su molekülü Prefab'i")]
    [SerializeField] private GameObject liquidDropPrefab;
    
    [Tooltip("Su moleküllerinin spawn edileceği pozisyon (şişenin ağzı)")]
    [SerializeField] private Transform spawnPoint;
    
    [Tooltip("Saniyede kaç molekül spawn edilecek (maksimum)")]
    [SerializeField] private float maxDropsPerSecond = 10f;
    
    [Tooltip("Minimum spawn hızı")]
    [SerializeField] private float minDropsPerSecond = 1f;
    
    [Header("Physics Settings")]
    [Tooltip("Spawn edilen moleküllere uygulanacak başlangıç kuvveti")]
    [SerializeField] private float initialForce = 2f;
    
    [Tooltip("Kuvvet yönü randomizasyonu")]
    [SerializeField] private float forceRandomness = 0.3f;
    
    [Tooltip("Spawn edilen moleküller kaç saniye sonra yok edilecek")]
    [SerializeField] private float dropLifetime = 5f;
    
    [Header("Advanced Settings")]
    [Tooltip("Particle System varsa bunu kullan (opsiyonel)")]
    [SerializeField] private ParticleSystem liquidParticleSystem;
    
    [Tooltip("Smooth açı değişimi için lerp hızı")]
    [SerializeField] private float angleChangeSmoothing = 5f;
    
    [Header("Undo Settings")]
    [Tooltip("Çift tıklama algılama süresi (saniye)")]
    [SerializeField] private float doubleClickTime = 0.3f;
    
    [Tooltip("En fazla kaç damla geri alınabilir")]
    [SerializeField] private int maxUndoCount = 10;
    
    // Private variables
    private bool isPouring = false;
    private float currentPouringIntensity = 0f; // 0-1 arası değer
    private float timeSinceLastDrop = 0f;
    private float currentDropInterval = 0f;
    private float smoothedAngle = 0f;
    
    // Undo System
    private Stack<GameObject> spawnedDrops = new Stack<GameObject>();
    private float lastRightTriggerClickTime = -1f;
    private bool waitingForSecondClick = false;
    private InputDevice rightController;
    private bool previousRightTriggerState = false;
    
    public enum RotationAxis
    {
        X,
        Z,
        Both
    }
    
    void Start()
    {
        // Spawn point yoksa kendi transform'unu kullan
        if (spawnPoint == null)
        {
            spawnPoint = transform;
            Debug.LogWarning("Spawn point atanmadı, şişenin kendisi kullanılıyor. Lütfen şişenin ağzına bir Empty GameObject ekleyin!");
        }
        
        // Prefab kontrolü
        if (liquidDropPrefab == null && liquidParticleSystem == null)
        {
            Debug.LogError("Liquid Drop Prefab veya Particle System atanmadı!");
        }
        
        // Sağ controller'ı initialize et
        InitializeController();
    }
    
    void InitializeController()
    {
        List<InputDevice> devices = new List<InputDevice>();
        InputDevices.GetDevicesWithCharacteristics(
            InputDeviceCharacteristics.Controller | InputDeviceCharacteristics.Right,
            devices
        );
        
        if (devices.Count > 0)
        {
            rightController = devices[0];
            Debug.Log("Sağ controller bulundu: " + rightController.name);
        }
        else
        {
            Debug.LogWarning("Sağ controller bulunamadı!");
        }
    }
    
    void Update()
    {
        // Şişenin rotasyonunu kontrol et
        float currentAngle = GetBottleAngle();
        
        // Smooth angle transition
        smoothedAngle = Mathf.Lerp(smoothedAngle, currentAngle, Time.deltaTime * angleChangeSmoothing);
        
        // Açı aralığında mı kontrol et
        CheckPouringState(smoothedAngle);
        
        // Eğer dökülme durumu aktifse, molekül spawn et
        if (isPouring)
        {
            HandleLiquidDrop();
        }
        
        // Sağ trigger çift tıklama kontrolü (Undo için)
        CheckUndoInput();
    }
    
    /// <summary>
    /// Şişenin eğim açısını hesaplar
    /// </summary>
    private float GetBottleAngle()
    {
        Vector3 eulerAngles = transform.localEulerAngles;
        
        // Euler açılarını -180 ile 180 arasına normalize et
        float xAngle = NormalizeAngle(eulerAngles.x);
        float zAngle = NormalizeAngle(eulerAngles.z);
        
        float angle = 0f;
        
        switch (rotationAxisToCheck)
        {
            case RotationAxis.X:
                angle = Mathf.Abs(xAngle);
                break;
            case RotationAxis.Z:
                angle = Mathf.Abs(zAngle);
                break;
            case RotationAxis.Both:
                // Her iki eksendeki maksimum açıyı al
                angle = Mathf.Max(Mathf.Abs(xAngle), Mathf.Abs(zAngle));
                break;
        }
        
        return angle;
    }
    
    /// <summary>
    /// Açıyı -180 ile 180 arasına normalize eder
    /// </summary>
    private float NormalizeAngle(float angle)
    {
        if (angle > 180f)
            angle -= 360f;
        return angle;
    }
    
    /// <summary>
    /// Dökülme durumunu kontrol eder ve intensity hesaplar
    /// </summary>
    private void CheckPouringState(float angle)
    {
        // Açı threshold içinde mi?
        if (angle >= minPouringAngle && angle <= maxPouringAngle)
        {
            if (!isPouring)
            {
                // Dökülme başladı
                isPouring = true;
                OnStartPouring();
            }
            
            // Intensity hesapla (0-1 arası)
            // minAngle'da 0, maxAngle'da 1 olacak şekilde
            currentPouringIntensity = Mathf.InverseLerp(minPouringAngle, maxPouringAngle, angle);
        }
        else
        {
            if (isPouring)
            {
                // Dökülme durdu
                isPouring = false;
                OnStopPouring();
            }
            
            currentPouringIntensity = 0f;
        }
    }
    
    /// <summary>
    /// Sıvı molekülü spawn işlemini yönetir
    /// </summary>
    private void HandleLiquidDrop()
    {
        // Drop interval'i intensity'e göre hesapla
        float currentDropRate = Mathf.Lerp(minDropsPerSecond, maxDropsPerSecond, currentPouringIntensity);
        currentDropInterval = 1f / currentDropRate;
        
        timeSinceLastDrop += Time.deltaTime;
        
        if (timeSinceLastDrop >= currentDropInterval)
        {
            SpawnLiquidDrop();
            timeSinceLastDrop = 0f;
        }
    }
    
    /// <summary>
    /// Tek bir su molekülü spawn eder
    /// </summary>
    private void SpawnLiquidDrop()
    {
        if (liquidDropPrefab == null) return;
        
        // Molekül oluştur - spawnPoint'in rotation'ını da kullan
        GameObject drop = Instantiate(liquidDropPrefab, spawnPoint.transform.position, spawnPoint.transform.rotation);

        // Stack'e ekle (undo için)
        spawnedDrops.Push(drop);
        drop.SetActive(true);
        // Maksimum undo sayısını aşarsa en eski damlayı stack'ten çıkar
        if (spawnedDrops.Count > maxUndoCount)
        {
            // En eski öğeye ulaşmak için geçici liste kullan
            List<GameObject> tempList = new List<GameObject>(spawnedDrops);
            spawnedDrops.Clear();
            
            // En eski öğeyi atla ve geri kalanları geri ekle
            for (int i = 0; i < tempList.Count - 1; i++)
            {
                spawnedDrops.Push(tempList[tempList.Count - 1 - i]);
            }
        }
        
        // Rigidbody varsa kuvvet uygula
        Rigidbody rb = drop.GetComponent<Rigidbody>();
        if (rb != null)
        {
            // Şişenin ağzının baktığı yöne doğru kuvvet uygula
            Vector3 forceDirection = -spawnPoint.up; // Şişenin aşağı yönü
            
            // Biraz randomness ekle
            forceDirection += new Vector3(
                Random.Range(-forceRandomness, forceRandomness),
                Random.Range(-forceRandomness, forceRandomness),
                Random.Range(-forceRandomness, forceRandomness)
            );
            
            // Intensity'e göre kuvveti ayarla
            float forceMagnitude = initialForce * (0.5f + currentPouringIntensity * 0.5f);
            rb.AddForce(forceDirection.normalized * forceMagnitude, ForceMode.Impulse);
        }
        
        // Belirli süre sonra yok et
        Destroy(drop, dropLifetime);
    }
    
    /// <summary>
    /// Dökülme başladığında çağrılır
    /// </summary>
    private void OnStartPouring()
    {
        Debug.Log("Sıvı dökülmeye başladı!");
        
        // Particle system varsa aktif et
        if (liquidParticleSystem != null)
        {
            liquidParticleSystem.Play();
        }
    }
    
    /// <summary>
    /// Dökülme durduğunda çağrılır
    /// </summary>
    private void OnStopPouring()
    {
        Debug.Log("Sıvı dökülmesi durdu!");
        
        // Particle system varsa durdur
        if (liquidParticleSystem != null)
        {
            liquidParticleSystem.Stop();
        }
    }
    
    /// <summary>
    /// Sağ trigger çift tıklama kontrolü yapar
    /// </summary>
    private void CheckUndoInput()
    {
        // Controller valid mi kontrol et
        if (!rightController.isValid)
        {
            InitializeController(); // Yeniden bağlanmayı dene
            return;
        }
        
        // Sağ trigger durumunu oku
        bool currentTriggerState = false;
        if (rightController.TryGetFeatureValue(CommonUsages.triggerButton, out bool triggerValue))
        {
            currentTriggerState = triggerValue;
        }
        
        // Trigger'a basıldığı anı yakala (edge detection)
        bool triggerPressed = currentTriggerState && !previousRightTriggerState;
        
        if (triggerPressed)
        {
            float currentTime = Time.time;
            
            // Çift tıklama için ikinci tıklama bekleniyor mu?
            if (waitingForSecondClick && (currentTime - lastRightTriggerClickTime) <= doubleClickTime)
            {
                // Çift tıklama algılandı!
                UndoLastDrop();
                waitingForSecondClick = false;
                lastRightTriggerClickTime = -1f;
            }
            else
            {
                // İlk tıklama
                lastRightTriggerClickTime = currentTime;
                waitingForSecondClick = true;
            }
        }
        
        // Timeout kontrolü - belirli süre içinde ikinci tıklama gelmezse iptal et
        if (waitingForSecondClick && (Time.time - lastRightTriggerClickTime) > doubleClickTime)
        {
            waitingForSecondClick = false;
        }
        
        // Önceki durumu güncelle
        previousRightTriggerState = currentTriggerState;
    }
    
    /// <summary>
    /// Son spawn edilen damlayı geri alır (undo)
    /// </summary>
    private void UndoLastDrop()
    {
        if (spawnedDrops.Count == 0)
        {
            Debug.Log("Geri alınacak damla yok!");
            return;
        }
        
        // Stack'ten son damlayı al
        GameObject lastDrop = spawnedDrops.Pop();
        
        // Eğer damla hala var ise (henüz Destroy edilmemişse)
        if (lastDrop != null)
        {
            Destroy(lastDrop);
            Debug.Log("Son damla geri alındı! Kalan damla sayısı: " + spawnedDrops.Count);
        }
        else
        {
            Debug.Log("Son damla zaten yok edilmiş!");
            // Bir sonraki damlayı dene (recursive)
            if (spawnedDrops.Count > 0)
            {
                UndoLastDrop();
            }
        }
    }
    
    // Debug için Gizmos
    private void OnDrawGizmos()
    {
        if (spawnPoint != null)
        {
            // Spawn noktasını göster
            Gizmos.color = isPouring ? Color.cyan : Color.yellow;
            Gizmos.DrawWireSphere(spawnPoint.position, 0.02f);
            
            // Dökülme yönünü göster
            Gizmos.color = Color.red;
            Gizmos.DrawRay(spawnPoint.position, -spawnPoint.up * 0.1f);
        }
    }
    
    // Public getter methods
    public bool IsPouring() => isPouring;
    public float GetPouringIntensity() => currentPouringIntensity;
    public float GetCurrentAngle() => smoothedAngle;
}
