# Element Selector JSON Sistemi - Kullanım Kılavuzu

## 🎯 Genel Bakış

Bu sistem, **ray cast** ile objelere tıklayarak otomatik olarak JSON'dan okunan element bilgilerine göre **custom element** spawn etmenizi sağlar.

### Avantajlar:
- ✅ Tüm element bilgileri tek bir JSON dosyasında
- ✅ Her element için ayrı prefab gerekmez
- ✅ Renk, tag, isim otomatik ayarlanır
- ✅ Kolayca yeni element eklenebilir
- ✅ Eski sistem ile uyumlu çalışır

---

## 📋 Kurulum

### 1. Inspector Ayarları

`elementSelectorWithRay` componentinde:

```
[Ray Ayarları]
├─ Ray Baslangic Obje: Ray'in başlangıç noktası (VR kontrolcü)
├─ Ray Yonu: -Z (varsayılan)
└─ Ray Uzunlugu: 10

[Custom Element Sistemi]
├─ Json Sistemi Kullan: ✅ Aktif
├─ Custom Element Prefab: ⭐ CustomElement prefabı (ElementMaterial ve DroppedElement child'ları ile)
└─ Json Spawn Pozisyonu: Spawn noktası (opsiyonel)

[Spawn Ayarları]
└─ Spawn Parent: Spawn edilen elementlerin parent'ı (düzen için)

[Debug]
└─ Debug Mode: ✅ Test için açık tutun
```

### 2. Custom Element Prefab Yapısı

Prefabınız şu hiyerarşiye sahip olmalı:

```
CustomElement (Root)
│
├─ ElementMaterial (Child) 🎨
│  └─ MeshRenderer/Renderer ✅ ZORUNLU
│
└─ DroppedElement (Child) 💧
   └─ MeshRenderer/Renderer ✅ ZORUNLU
```

**ÖNEMLİ:**
- Child isimleri **tam olarak** "ElementMaterial" ve "DroppedElement" olmalı
- Her ikisinde de **Renderer** component olmalı

---

## 📝 JSON Dosyası: Elements.json

Dosya konumu: `Assets/Resources/Elements.json`

### Format:

```json
{
  "elements": [
    {
      "name": "Hidrojen",
      "symbol": "H",
      "tag": "H",
      "liquidColor": {
        "r": 0.8,
        "g": 0.9,
        "b": 1.0,
        "a": 0.6
      }
    }
  ]
}
```

### Parametreler:

| Parametre | Açıklama | Örnek |
|-----------|----------|-------|
| `name` | Elementin Türkçe ismi | "Hidrojen" |
| `symbol` | Kimyasal sembol | "H" |
| `tag` | Unity tag'i (tıklanan objenin tag'i) | "H" |
| `liquidColor` | Sıvı formdaki RGBA renk (0.0-1.0) | {"r":0.8, "g":0.9, "b":1.0, "a":0.6} |

---

## 🎮 Kullanım

### Adım 1: Sahneyi Hazırla

1. **Tıklanacak Objeler:**
   - Element temsil eden objeler oluştur (küp, küre, vb.)
   - Her birine doğru **tag** ata (H, O, C, N, vb.)
   - Collider ekle (ray cast için gerekli)

2. **Ray Kontrolcüsü:**
   - VR kontrolcüye `elementSelectorWithRay` scripti ekle
   - Inspector'da ayarları yap

### Adım 2: Aktif Et

VR'da:
1. **A Tuşu** ile Element Selector modunu aç/kapat
2. Mod açıkken **kırmızı/gri ray** görünür

### Adım 3: Element Spawn Et

1. Ray ile element objesine nişan al (tag: H, O, C, vb.)
2. **Trigger** çek
3. Otomatik olarak:
   - CustomElement prefab spawn olur
   - ElementMaterial → JSON'daki renk
   - DroppedElement → JSON'daki renk + tag

```
Console:
🧪 Element spawn ediliyor: Hidrojen (H)
✅ ElementMaterial materyali ayarlandı: RGBA(0.8, 0.9, 1.0, 0.6)
✅ DroppedElement materyali ayarlandı: RGBA(0.8, 0.9, 1.0, 0.6)
✅ DroppedElement tag'i ayarlandı: H
🎉 Element oluşturuldu: Hidrojen (H)
```

---

## 🧪 Hazır Elementler

JSON dosyasında **19 element** hazır:

### Temel Elementler:
- **H** (Hidrojen) - Açık mavi
- **O** (Oksijen) - Mavi
- **C** (Karbon) - Koyu gri
- **N** (Azot) - Yeşil-mavi
- **S** (Kükürt) - Sarı
- **P** (Fosfor) - Turuncu

### Metaller:
- **Na** (Sodyum) - Sarı-turuncu
- **Ca** (Kalsiyum) - Beyaz
- **K** (Potasyum) - Mor
- **Mg** (Magnezyum) - Gri
- **Fe** (Demir) - Kahverengi
- **Al** (Alüminyum) - Gümüş gri
- **Cu** (Bakır) - Bakır rengi
- **Zn** (Çinko) - Mavi gri
- **Ag** (Gümüş) - Parlak gümüş
- **Au** (Altın) - Altın sarısı

### Halojenler:
- **Cl** (Klor) - Yeşil
- **Br** (Brom) - Kırmızı-kahve
- **I** (İyot) - Mor

---

## ➕ Yeni Element Ekleme

### 1. JSON'a Ekle:

```json
{
  "name": "Helyum",
  "symbol": "He",
  "tag": "He",
  "liquidColor": {
    "r": 1.0,
    "g": 0.9,
    "b": 0.7,
    "a": 0.3
  }
}
```

### 2. Unity Tag'ini Ekle:

**Otomatik (Önerilen):**
- Tools > Kimya Lab > Tag'leri Yeniden Ekle

**Manuel:**
- Edit > Project Settings > Tags and Layers
- Tags bölümüne "He" ekle

### 3. Sahneye Obje Ekle:

- Küp/küre oluştur
- Tag → "He" seç
- Collider ekle
- ✅ Hazır!

---

## 🎨 Renk Seçimi İpuçları

### Element Karakterlerine Göre Renkler:

**Gazlar** (açık, şeffaf):
```json
"liquidColor": { "r": 0.8, "g": 0.9, "b": 1.0, "a": 0.4 }
```

**Sıvılar** (orta yoğunluk):
```json
"liquidColor": { "r": 0.5, "g": 0.7, "b": 1.0, "a": 0.6 }
```

**Katılar** (koyu, opak):
```json
"liquidColor": { "r": 0.3, "g": 0.3, "b": 0.3, "a": 0.9 }
```

**Metaller** (parlak):
```json
"liquidColor": { "r": 0.8, "g": 0.8, "b": 0.8, "a": 0.8 }
```

### Unity Color Picker'dan RGBA Alma:

1. Unity'de bir materyal seç
2. Color özelliğini ayarla
3. Inspector'da RGBA değerlerini kopyala
4. JSON'a yapıştır (0-255 değerini 255'e böl → 0.0-1.0)

---

## 🔄 Eski Sistem ile Birlikte Kullanım

Hem JSON sistemi hem eski `TagObjeEslesmesi` listesi birlikte çalışabilir:

### Öncelik Sırası:
1. **JSON Sistemi** (`jsonSistemiKullan` = true)
   - Önce JSON'da aranır
2. **Eski Liste Sistemi**
   - JSON'da bulunamazsa listeye bakılır

### Örnek Kullanım:

```
Tag: "H" → JSON'da var → CustomElement spawn
Tag: "windowElement" → JSON'da yok → Eski sistem (hareket ettir)
Tag: "specialObject" → JSON'da yok → Eski sistem (özel prefab)
```

---

## 🐛 Sorun Giderme

### 1. "Elements.json dosyası bulunamadı!"

**Çözüm:**
- Dosya `Assets/Resources/` klasöründe mi?
- İsim tam olarak `Elements.json` mi?
- Unity'de import edildi mi?

### 2. "Custom Element Prefab atanmamış!"

**Çözüm:**
- Inspector'da `Custom Element Prefab` alanına prefab sürükle
- Prefab içinde ElementMaterial ve DroppedElement var mı kontrol et

### 3. "'ElementMaterial' child'ı bulunamadı!"

**Çözüm:**
- Prefab hiyerarşisini kontrol et
- Child ismi **tam olarak** "ElementMaterial" olmalı (case-sensitive)
- Alt child'larda da aranır (recursive)

### 4. "Renderer bulunamadı!"

**Çözüm:**
- ElementMaterial ve DroppedElement objelerine `MeshRenderer` veya `SkinnedMeshRenderer` ekle

### 5. Tag Uyarısı

```
⚠️ Element bilgisi bulunamadı: X
```

**Çözüm:**
- JSON'da bu tag için entry var mı?
- Tag isimleri birebir eşleşiyor mu? (case-sensitive)
- Tools > Kimya Lab > Tag'leri Yeniden Ekle

### 6. Spawn Pozisyonu Hatalı

**Çözüm:**
- `Json Spawn Pozisyonu` alanına bir Transform ata
- Veya boş bırak → Ray'in çarptığı yerde spawn olur

---

## 💡 Gelişmiş Özellikler

### 1. Debug Modu

Debug Mode açıkken:
```
🧪 Element spawn ediliyor: Hidrojen (H)
✅ ElementMaterial materyali ayarlandı
✅ DroppedElement materyali ayarlandı
✅ DroppedElement tag'i ayarlandı
🎉 Element oluşturuldu: Hidrojen (H)
```

### 2. Dinamik Element Yükleme

Runtime'da JSON değiştirilebilir (gelecek özellik):
```csharp
// Web'den veya dosyadan yeni element listesi yükle
LoadElementsFromJSON();
```

### 3. Parent Organizasyonu

Spawn Parent kullanarak tüm elementleri organize edin:
```
ElementContainer
├─ Element_H_Hidrojen
├─ Element_O_Oksijen
├─ Element_C_Karbon
└─ ...
```

### 4. İstatistikler

Kaç element spawn edildiğini takip edebilirsiniz:
```csharp
Dictionary<string, int> spawnCounts = new Dictionary<string, int>();
```

---

## 📊 Karşılaştırma: JSON vs Eski Sistem

| Özellik | JSON Sistemi ✅ | Eski Sistem |
|---------|----------------|-------------|
| Element sayısı | Sınırsız (JSON'da) | Inspector'da sınırlı |
| Renk yönetimi | JSON'dan otomatik | Her prefab'da manuel |
| Tag yönetimi | JSON'dan otomatik | Her prefab'da manuel |
| Yeni element ekleme | JSON'a 5 satır | Yeni prefab + Inspector |
| Prefab sayısı | 1 (CustomElement) | Her element için 1 |
| Bakım | Kolay (tek JSON) | Zor (çok prefab) |

---

## 🎓 Örnek Senaryo

### Hedef: Su molekülü yapmak için H ve O spawn etmek

1. **Sahneye Button Ekle:**
   - "H Button" objesi → Tag: "H"
   - "O Button" objesi → Tag: "O"
   - Collider ekle

2. **VR'da Kullan:**
   - A tuşu → Mod aktif
   - H Button'a trigger → Hidrojen spawn
   - H Button'a trigger → Hidrojen spawn (2 adet)
   - O Button'a trigger → Oksijen spawn

3. **Beherde Birleştir:**
   - Spawn edilen 2H + 1O'yu beherin içine at
   - B tuşu → Su oluşur!
   - Y tuşu → H2O custom element spawn

4. **Yeni Tepkime:**
   - H2O elementi artık kullanılabilir
   - Yeni tepkimelerde H2O tag'ini kullan

---

## 🔑 Hızlı Referans

### Dosya Konumları:
```
Assets/
├─ Resources/
│  ├─ Elements.json ✅ Element bilgileri
│  └─ ChemicalReactions.json ✅ Tepkimeler
└─ Scripts/
   ├─ elementSelectorWithRay.cs ✅ Ana script
   └─ Editor/
      └─ AutoAddChemicalTags.cs ✅ Tag otomasyonu
```

### Kontroller:
- **A Tuşu**: Mod aç/kapat
- **Trigger**: Element spawn et
- **Ray**: Kırmızı = çarpıyor, Gri = boş

### JSON Formatı:
```json
{"name":"...", "symbol":"...", "tag":"...", "liquidColor":{...}}
```

### Gereksinimler:
- ✅ CustomElement prefab (ElementMaterial + DroppedElement)
- ✅ Elements.json (Resources klasöründe)
- ✅ Tag'lerin Unity'de tanımlı olması
- ✅ Tıklanacak objelerde Collider

---

## 📞 Yardım

Sorun mu yaşıyorsunuz?

1. **Debug Mode'u aç** → Console'u kontrol et
2. **JSON'u doğrula** → [jsonlint.com](https://jsonlint.com)
3. **Prefab'ı kontrol et** → ElementMaterial + DroppedElement var mı?
4. **Tag'leri kontrol et** → Tools > Kimya Lab > Tag'leri Yeniden Ekle

---

Başarılar! 🧪✨🔬

JSON sistemi ile elementlerinizi kolayca yönetin!
