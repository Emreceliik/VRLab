using UnityEngine;
using UnityEditor;
using System.Collections.Generic;

[InitializeOnLoad]
public class AutoAddChemicalTags
{
    static AutoAddChemicalTags()
    {
        // Unity editör açıldığında otomatik çalışır
        EditorApplication.delayCall += AddChemicalTags;
    }

    static void AddChemicalTags()
    {
        // Eklenecek tüm element tag'leri
        List<string> chemicalTags = new List<string>
        {
            // Temel elementler
            "H", "O", "C", "N", "Na", "Cl", "Fe", "S", "Ca", "K", "Mg",
            "P", "Al", "Cu", "Zn", "Ag", "Au", "Pb", "Hg", "Br", "I",
            
            // Yaygın bileşikler (JSON'daki tepkimeler)
            "H2O",      // Su
            "H2O2",     // Hidrojen Peroksit
            "NaCl",     // Tuz
            "CO2",      // Karbondioksit
            "NH3",      // Amonyak
            "Fe2O3",    // Demir Oksit (Pas)
            "CH3OH",    // Metanol
            
            // Diğer yaygın bileşikler
            "HCl",      // Hidroklorik Asit
            "H2SO4",    // Sülfürik Asit
            "NaOH",     // Sodyum Hidroksit
            "CaCO3",    // Kalsiyum Karbonat
            "CH4",      // Metan
            "C2H5OH",   // Etanol
            "O2",       // Oksijen Gazı
            "N2",       // Azot Gazı
            "Cl2",      // Klor Gazı
        };

        SerializedObject tagManager = new SerializedObject(
            AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
        
        SerializedProperty tagsProp = tagManager.FindProperty("tags");

        bool anyTagAdded = false;

        foreach (string tag in chemicalTags)
        {
            // Tag zaten var mı kontrol et
            bool found = false;
            for (int i = 0; i < tagsProp.arraySize; i++)
            {
                SerializedProperty t = tagsProp.GetArrayElementAtIndex(i);
                if (t.stringValue.Equals(tag))
                {
                    found = true;
                    break;
                }
            }

            // Tag yoksa ekle
            if (!found)
            {
                tagsProp.InsertArrayElementAtIndex(0);
                SerializedProperty newTag = tagsProp.GetArrayElementAtIndex(0);
                newTag.stringValue = tag;
                anyTagAdded = true;
                Debug.Log($"✅ Kimyasal tag eklendi: {tag}");
            }
        }

        if (anyTagAdded)
        {
            tagManager.ApplyModifiedProperties();
            Debug.Log("🧪 Tüm kimyasal tag'ler Unity'e eklendi!");
        }
    }

    [MenuItem("Tools/Kimya Lab/Tag'leri Yeniden Ekle")]
    static void ForceAddTags()
    {
        AddChemicalTags();
        Debug.Log("Tag kontrol tamamlandı!");
    }
}
