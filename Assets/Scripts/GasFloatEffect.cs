using UnityEngine;

/// <summary>
/// Gaz objelerinin yerinde hafif hareket etmesini sağlar
/// Yukarı yükselmez, sadece salınım hareketi yapar
/// </summary>
public class GasFloatEffect : MonoBehaviour
{
    [Header("Hareket Ayarları")]
    [Tooltip("Hareket genliği (ne kadar hareket edecek)")]
    [SerializeField] private float amplitude = 0.01f; // Çok küçük hareket (1cm)
    
    [Tooltip("Hareket hızı")]
    [SerializeField] private float frequency = 1f;
    
    [Tooltip("Maksimum hareket yarıçapı (sınır) - 0 = sınırsız")]
    [SerializeField] private float maxMovementRadius = 0.05f; // 5cm maksimum
    
    [Tooltip("Hangi eksenler hareket edecek")]
    [SerializeField] private bool moveX = true;
    [SerializeField] private bool moveY = true;
    [SerializeField] private bool moveZ = true;
    
    [Header("Dönme (Opsiyonel)")]
    [Tooltip("Yavaş dönme efekti")]
    [SerializeField] private bool enableRotation = false;
    [SerializeField] private float rotationSpeed = 5f;
    
    [Header("Debug")]
    [Tooltip("Hareket sınırını Scene view'da göster")]
    [SerializeField] private bool showGizmos = true;
    
    private Vector3 startPosition;
    private float timeOffset;
    
    void Start()
    {
        // Başlangıç pozisyonunu kaydet
        startPosition = transform.localPosition;
        
        // Her obje için rastgele bir zaman offseti (senkron olmasınlar)
        timeOffset = Random.Range(0f, 2f * Mathf.PI);
    }
    
    void Update()
    {
        // Sinüs dalgası ile hafif hareket
        float time = Time.time * frequency + timeOffset;
        
        Vector3 offset = Vector3.zero;
        
        if (moveX)
            offset.x = Mathf.Sin(time) * amplitude;
        
        if (moveY)
            offset.y = Mathf.Sin(time * 1.3f) * amplitude; // Farklı frekans
        
        if (moveZ)
            offset.z = Mathf.Sin(time * 0.8f) * amplitude; // Farklı frekans
        
        // Maksimum yarıçap sınırlaması uygula
        if (maxMovementRadius > 0)
        {
            float currentDistance = offset.magnitude;
            if (currentDistance > maxMovementRadius)
            {
                // Offset'i maksimum yarıçap sınırına getir
                offset = offset.normalized * maxMovementRadius;
            }
        }
        
        // Yeni pozisyon
        transform.localPosition = startPosition + offset;
        
        // Yavaş dönme (opsiyonel)
        if (enableRotation)
        {
            transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime, Space.World);
        }
    }
    
    // Efekti durdur
    public void StopEffect()
    {
        enabled = false;
        transform.localPosition = startPosition;
    }
    
    // Efekti başlat
    public void StartEffect()
    {
        enabled = true;
    }
    
    // Maksimum hareket yarıçapını ayarla
    public void SetMaxRadius(float radius)
    {
        maxMovementRadius = radius;
    }
    
    // Debug için Gizmos
    void OnDrawGizmos()
    {
        if (!showGizmos || maxMovementRadius <= 0) return;
        
        // Başlangıç pozisyonunu belirle
        Vector3 center = Application.isPlaying ? startPosition : transform.localPosition;
        Vector3 worldCenter = transform.parent != null 
            ? transform.parent.TransformPoint(center) 
            : center;
        
        // Hareket sınırı küresi
        Gizmos.color = new Color(0f, 1f, 0f, 0.3f); // Yeşil, yarı şeffaf
        Gizmos.DrawWireSphere(worldCenter, maxMovementRadius);
        
        // Mevcut pozisyon
        if (Application.isPlaying)
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawSphere(transform.position, 0.005f);
            
            // Başlangıç pozisyonundan mevcut pozisyona çizgi
            Gizmos.color = Color.yellow;
            Gizmos.DrawLine(worldCenter, transform.position);
        }
    }
}
