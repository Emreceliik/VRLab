using UnityEngine;
using System.Collections.Generic;

public class elementCheckerCollider : MonoBehaviour
{
    public List<string> insideTheCollidersObjectsTags = new List<string>();
    private List<GameObject> trackedObjects = new List<GameObject>(); // Obje referanslarını takip et
    
    [Header("Debug")]
    public bool debugMode = false;
    
    void OnTriggerEnter(Collider other)
    {
        // Önce giren objenin kendi tag'ine bak
        string elementTag = other.gameObject.tag;
        GameObject trackingObject = other.gameObject;
        
        // Eğer Untagged ise parent'a bak
        if (elementTag == "Untagged" && other.gameObject.transform.parent != null)
        {
            GameObject parentObj = other.gameObject.transform.parent.gameObject;
            elementTag = parentObj.tag;
            trackingObject = parentObj;
            
            if (debugMode)
                Debug.Log($"🔍 Parent tag kullanıldı: {elementTag} (Parent: {parentObj.name})");
        }
        
        // Objeyi ve tag'ini ekle
        if (!trackedObjects.Contains(trackingObject))
        {
            trackedObjects.Add(trackingObject);
            insideTheCollidersObjectsTags.Add(elementTag);
            
            if (debugMode)
                Debug.Log($"✅ Trigger girdi: {other.gameObject.name} → Tag: {elementTag}");
        }
        else
        {
            if (debugMode)
                Debug.Log($"⚠️ Obje zaten listede: {trackingObject.name}");
        }
    }

    void OnTriggerExit(Collider other)
    {
        // Önce giren objenin kendisini kontrol et
        GameObject trackingObject = other.gameObject;
        
        // Eğer listede yoksa parent'ı dene
        if (!trackedObjects.Contains(trackingObject) && other.gameObject.transform.parent != null)
        {
            trackingObject = other.gameObject.transform.parent.gameObject;
        }
        
        // Objeyi ve tag'ini kaldır
        if (trackedObjects.Contains(trackingObject))
        {
            int index = trackedObjects.IndexOf(trackingObject);
            string removedTag = insideTheCollidersObjectsTags[index];
            
            trackedObjects.RemoveAt(index);
            insideTheCollidersObjectsTags.RemoveAt(index);
            
            if (debugMode)
                Debug.Log($"❌ Trigger çıktı: {other.gameObject.name} → Tag: {removedTag}");
        }
        else
        {
            if (debugMode)
                Debug.Log($"⚠️ Obje listede bulunamadı: {other.gameObject.name}");
        }
    }
    
    void LateUpdate()
    {
        // Yok edilmiş objeleri temizle (null check)
        for (int i = trackedObjects.Count - 1; i >= 0; i--)
        {
            if (trackedObjects[i] == null)
            {
                string removedTag = insideTheCollidersObjectsTags[i];
                trackedObjects.RemoveAt(i);
                insideTheCollidersObjectsTags.RemoveAt(i);
                
                if (debugMode)
                    Debug.Log($"🗑️ Null obje temizlendi → Tag: {removedTag}");
            }
        }
    }
    
    // Trigger içindeki tüm objeleri yok et ve listeleri temizle
    public void ClearAllElements()
    {
        int clearedCount = 0;
        
        // Tüm objeleri yok et
        for (int i = trackedObjects.Count - 1; i >= 0; i--)
        {
            if (trackedObjects[i] != null)
            {
                Destroy(trackedObjects[i]);
                clearedCount++;
            }
        }
        
        // Listeleri temizle
        trackedObjects.Clear();
        insideTheCollidersObjectsTags.Clear();
        
        if (debugMode)
            Debug.Log($"🧹 Tüm elementler temizlendi: {clearedCount} obje yok edildi");
    }
    
    // Debug için - listede ne var görmek için
    public void DebugPrintList()
    {
        Debug.Log("=== Trigger İçindeki Objeler ===");
        for (int i = 0; i < trackedObjects.Count; i++)
        {
            string objName = trackedObjects[i] != null ? trackedObjects[i].name : "NULL";
            string tag = insideTheCollidersObjectsTags[i];
            Debug.Log($"[{i}] {objName} → Tag: {tag}");
        }
        Debug.Log($"Toplam: {trackedObjects.Count} obje");
    }
}
