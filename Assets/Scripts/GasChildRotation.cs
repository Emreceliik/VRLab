using UnityEngine;

/// <summary>
/// Gaz objelerinin içindeki child mesh'lerin satürn halkası gibi dönmesini sağlar
/// Her child farklı hızda ve yönde dönebilir
/// </summary>
public class GasChildRotation : MonoBehaviour
{
    [Header("Dönme Ayarları")]
    [Tooltip("Ana dönme hızı (derece/saniye)")]
    [SerializeField] private float baseRotationSpeed = 30f;
    
    [Tooltip("Dönme hızı varyasyonu (her child farklı hızda dönebilir)")]
    [SerializeField] private float speedVariation = 10f;
    
    [Tooltip("Dönme ekseni")]
    [SerializeField] private RotationAxis rotationAxis = RotationAxis.Y;
    
    [Tooltip("Rastgele başlangıç rotasyonu")]
    [SerializeField] private bool randomStartRotation = true;
    
    [Tooltip("Her child'ın dönme yönü rastgele olabilir")]
    [SerializeField] private bool randomDirection = true;
    
    [Header("Ekstra Efektler")]
    [Tooltip("İkinci bir eksende yavaş dönme (wobble efekti)")]
    [SerializeField] private bool enableWobble = true;
    
    [Tooltip("Wobble hızı")]
    [SerializeField] private float wobbleSpeed = 10f;
    
    public enum RotationAxis
    {
        X,  // Yatay
        Y,  // Dikey (varsayılan)
        Z,  // Derinlik
        XY, // Çapraz
        Custom // Manuel vektör
    }
    
    [Tooltip("Custom axis için manuel vektör")]
    [SerializeField] private Vector3 customAxis = Vector3.up;
    
    private class ChildRotationData
    {
        public Transform transform;
        public float speed;
        public int direction; // 1 veya -1
        public Vector3 axis;
        public float wobbleOffset;
    }
    
    private ChildRotationData[] childrenData;
    
    void Start()
    {
        InitializeChildren();
    }
    
    void InitializeChildren()
    {
        // Tüm child'ları bul (sadece renderer'ları olanlar)
        Renderer[] renderers = GetComponentsInChildren<Renderer>();
        
        childrenData = new ChildRotationData[renderers.Length];
        
        for (int i = 0; i < renderers.Length; i++)
        {
            ChildRotationData data = new ChildRotationData();
            data.transform = renderers[i].transform;
            
            // Her child için rastgele hız
            float speedMod = Random.Range(-speedVariation, speedVariation);
            data.speed = baseRotationSpeed + speedMod;
            
            // Rastgele yön
            data.direction = randomDirection && Random.value > 0.5f ? -1 : 1;
            
            // Dönme ekseni
            data.axis = GetRotationAxisVector();
            
            // Wobble offset
            data.wobbleOffset = Random.Range(0f, Mathf.PI * 2f);
            
            // Rastgele başlangıç rotasyonu
            if (randomStartRotation)
            {
                data.transform.localRotation = Random.rotation;
            }
            
            childrenData[i] = data;
        }
        
        Debug.Log($"🌀 GasChildRotation: {childrenData.Length} child mesh hazırlandı");
    }
    
    Vector3 GetRotationAxisVector()
    {
        switch (rotationAxis)
        {
            case RotationAxis.X:
                return Vector3.right;
            
            case RotationAxis.Y:
                return Vector3.up;
            
            case RotationAxis.Z:
                return Vector3.forward;
            
            case RotationAxis.XY:
                return (Vector3.right + Vector3.up).normalized;
            
            case RotationAxis.Custom:
                return customAxis.normalized;
            
            default:
                return Vector3.up;
        }
    }
    
    void Update()
    {
        if (childrenData == null) return;
        
        foreach (var data in childrenData)
        {
            if (data.transform == null) continue;
            
            // Ana dönme (satürn halkası gibi)
            float rotationAmount = data.speed * data.direction * Time.deltaTime;
            data.transform.Rotate(data.axis, rotationAmount, Space.World);
            
            // Wobble efekti (hafif sallantı)
            if (enableWobble)
            {
                float wobbleAmount = Mathf.Sin(Time.time * wobbleSpeed + data.wobbleOffset) * 2f;
                Vector3 wobbleAxis = Vector3.Cross(data.axis, Vector3.forward);
                data.transform.Rotate(wobbleAxis, wobbleAmount * Time.deltaTime, Space.World);
            }
        }
    }
    
    // Dönmeyi durdur
    public void StopRotation()
    {
        enabled = false;
    }
    
    // Dönmeyi başlat
    public void StartRotation()
    {
        if (childrenData == null)
        {
            InitializeChildren();
        }
        enabled = true;
    }
    
    // Hızı değiştir
    public void SetRotationSpeed(float newSpeed)
    {
        baseRotationSpeed = newSpeed;
        
        // Tüm child'ların hızını güncelle
        if (childrenData != null)
        {
            for (int i = 0; i < childrenData.Length; i++)
            {
                float speedMod = Random.Range(-speedVariation, speedVariation);
                childrenData[i].speed = baseRotationSpeed + speedMod;
            }
        }
    }
}
