# Custom Element Oluşturma Sistemi - Detaylı Kılavuz

## 🎮 Kontrolcü Tuşları

### SAĞ KONTROLCÜ (Meta Quest 2)
- **B Tuşu** 🅱️: Beherdeki elementlerle tepkime başlat

### SOL KONTROLCÜ (Meta Quest 2)
- **X Tuşu** ❌: Beherglass'ı temizle (elementleri ve ürünü sil)
- **Y Tuşu** ✨: Aktif tepkimeden yeni custom element oluştur

---

## 📋 Kurulum Adımları

### 1. Inspector Ayarları

`ChemicalReactionController` componentinde şu referansları atayın:

```
[Referanslar]
├─ Element Checker: Beher trigger objesi
├─ Product Object: Tepkime ürünü objesi
├─ Product Renderer: Ürün MeshRenderer'ı
├─ Beher Glass: Beherglass objesi (temizleme için)
├─ Custom Element Prefab: ⭐ YENİ! CustomElement prefabı
└─ Spawn Point: Yeni elementin spawn olacağı nokta (opsiyonel)
```

### 2. Custom Element Prefab Yapısı

Prefabınız şu hiyerarşiye sahip olmalı:

```
CustomElement (Root)
├─ ElementMaterial (Child) 🎨
│  └─ [MeshRenderer/Renderer component gerekli]
│
└─ DroppedElement (Child) 💧
   └─ [MeshRenderer/Renderer component gerekli]
```

**ÖNEMLİ:** 
- Her iki child objesinin de **Renderer** componenti olmalı!
- İsimler **tam olarak** "ElementMaterial" ve "DroppedElement" olmalı (case-sensitive)

### 3. Otomatik Tag Sistemi

Editor scripti (`AutoAddChemicalTags.cs`) otomatik olarak şu tag'leri ekler:

**Temel Elementler:**
- H, O, C, N, Na, Cl, Fe, S, Ca, K, Mg, P, Al, Cu, Zn, vb.

**Bileşikler (JSON'dan):**
- H2O (Su)
- H2O2 (Hidrojen Peroksit)
- NaCl (Tuz)
- CO2 (Karbondioksit)
- NH3 (Amonyak)
- Fe2O3 (Demir Oksit)
- CH3OH (Metanol)

**Tag'leri Manuel Kontrol:**
- Tools > Kimya Lab > Tag'leri Yeniden Ekle

---

## 🎯 Kullanım Akışı

### Adım 1: Tepkime Oluştur

1. Elementleri beherglass'a ekle (örn: 2H + 1O)
2. **Sağ Kontrolcü B Tuşu** 🅱️ ile tepkime başlat
3. Ürün oluşur (örn: H2O - mavi sıvı)

```
Console:
=== TEPKİME GERÇEKLEŞTİ: Su Oluşumu (H2O) ===
💧 Ürün: SIVI
🔥 Tepkime ISINMA ile gerçekleşti!
✅ Reaktanlar tüketildi ve trigger temizlendi!
```

### Adım 2: Custom Element Oluştur

1. Tepkime aktifken **Sol Kontrolcü Y Tuşu** ✨ ile custom element oluştur
2. Sistem otomatik olarak:
   - ✅ CustomElement prefabını spawn eder
   - ✅ ElementMaterial'in rengini karışımın rengine ayarlar
   - ✅ DroppedElement'in rengini ayarlar
   - ✅ DroppedElement'e doğru tag'i atar (örn: "H2O")

```
Console:
🧪 Y Tuşu: Su Oluşumu (H2O) için custom element oluşturuluyor...
✅ ElementMaterial materyali ayarlandı: RGBA(0.5, 0.7, 1.0, 0.6)
✅ DroppedElement materyali ayarlandı: RGBA(0.5, 0.7, 1.0, 0.6)
✅ DroppedElement tag'i ayarlandı: H2O
🎉 Custom element oluşturuldu: H2O
```

### Adım 3: Temizle (İsteğe Bağlı)

**Sol Kontrolcü X Tuşu** ❌ ile beherglass'ı tamamen temizle:
- Tüm elementler silinir
- Ürün objesi deaktif olur
- Tepkime durumu sıfırlanır

```
Console:
🧹 X Tuşu: Beherglass temizleniyor...
✅ Beherglass tamamen temizlendi!
```

---

## 🔧 Teknik Detaylar

### Element Tag Oluşturma

Tag, tepkime ismindeki parantez içinden otomatik alınır:

```csharp
"Su Oluşumu (H2O)" → Tag: "H2O"
"Tuz Çözeltisi (NaCl)" → Tag: "NaCl"
"Karbondioksit (CO2)" → Tag: "CO2"
```

Eğer parantez yoksa, reactant'lardan oluşturulur:
```csharp
Reactants: H(2), O(1) → Tag: "H2O"
```

### Materyal Ayarları

Her iki child için:
1. Mevcut materyal **klonlanır** (orijinal bozulmaz)
2. Renk ayarlanır (`color` ve `_Color` property'si)
3. Alpha < 1 ise **transparent** shader ayarları yapılır

### Spawn Pozisyonu

- **Spawn Point varsa**: Onun pozisyonu ve rotasyonu kullanılır
- **Spawn Point yoksa**: ChemicalReactionController'ın 0.5 birim üstü

---

## 🎨 Prefab Örneği

```
CustomElement
├─ Rigidbody (opsiyonel - fizik için)
├─ Collider (opsiyonel - çarpışma için)
│
├─ ElementMaterial
│  ├─ MeshRenderer ✅ ZORUNLU
│  └─ Material (herhangi bir materyal, renk değişecek)
│
└─ DroppedElement
   ├─ MeshRenderer ✅ ZORUNLU
   ├─ Material (herhangi bir materyal, renk değişecek)
   └─ Collider (trigger için kullanılabilir)
```

---

## ⚠️ Sık Karşılaşılan Hatalar

### 1. "Custom Element Prefab atanmamış!"
**Çözüm:** Inspector'da `Custom Element Prefab` alanına prefabı sürükleyin.

### 2. "'ElementMaterial' child'ı bulunamadı!"
**Çözüm:** Prefab içinde **tam olarak** "ElementMaterial" isimli bir child olmalı.

### 3. "ElementMaterial'da Renderer bulunamadı!"
**Çözüm:** ElementMaterial objesine `MeshRenderer` veya `SkinnedMeshRenderer` ekleyin.

### 4. "Henüz aktif bir tepkime yok!"
**Çözüm:** Önce **B tuşu** ile tepkime oluşturun, sonra **Y tuşu** ile element oluşturun.

### 5. Tag Uyarısı
```
⚠️ TAG UYARISI: 'H2O' tag'i Unity'de tanımlı değil!
```

**Çözüm:** Unity menüsünden:
- Tools > Kimya Lab > Tag'leri Yeniden Ekle
VEYA
- Edit > Project Settings > Tags and Layers > Tags > + işareti ile manuel ekle

---

## 💡 İpuçları

### Çoklu Element Oluşturma
Aynı tepkimeyi birden fazla kez Y tuşu ile oluşturabilirsiniz:
1. Tepkime yap (B tuşu)
2. Element oluştur (Y tuşu) - 1. element
3. Yine Y tuşu - 2. element
4. Yine Y tuşu - 3. element
...

### Tag'leri Doğrulama
Console'da oluşturulan her element için tag bilgisi gösterilir:
```
✅ DroppedElement tag'i ayarlandı: H2O
```

### Şeffaflık
JSON'da alpha < 1.0 olan renkler otomatik olarak transparent olur:
```json
"color": {
  "r": 0.5,
  "g": 0.7,
  "b": 1.0,
  "a": 0.6  ← %60 opak (%40 şeffaf)
}
```

### Spawn Noktası Ayarlama
Güzel bir yerden spawn olsun istiyorsanız:
1. Sahneye boş GameObject oluştur
2. İstediğiniz pozisyona koy
3. ChemicalReactionController'da `Spawn Point` alanına sürükle

---

## 🧪 Örnek Senaryo

**Hedef:** Su elementi oluşturup yeni bir tepkimede kullanmak

1. **Hidrojen + Oksijen Tepkimesi:**
   - 2 adet H elementi ekle
   - 1 adet O elementi ekle
   - B tuşu → Su oluşur (mavi sıvı)

2. **Custom Element Oluştur:**
   - Y tuşu → H2O elementi spawn olur
   - DroppedElement'in tag'i: "H2O"

3. **Yeni Tepkime İçin Kullan:**
   - JSON'a H2O kullanan yeni tepkime ekle:
   ```json
   {
     "name": "Hidrojen Peroksit Ayrışması (H2O2 → H2O + O2)",
     "reactants": [
       { "element": "H2O2", "count": 1 }
     ],
     "product": {
       "type": "gas",
       "temperature": "hot",
       "color": { "r": 0.8, "g": 0.9, "b": 1.0, "a": 0.5 }
     }
   }
   ```
   - H2O elementi artık tepkimelerde kullanılabilir!

---

## 🔄 İş Akış Özeti

```
[Elementleri Ekle] 
    ↓
[B Tuşu - Tepkime Başlat] 
    ↓
[Ürün Oluşur]
    ↓
[Y Tuşu - Custom Element Oluştur] ← İstediğin kadar tekrarla
    ↓
[Yeni Element Spawn Olur]
    ↓
[X Tuşu - Temizle (opsiyonel)]
    ↓
[Tekrar başla]
```

---

## 📊 Debug Modu

Debug Mode açıkken tüm işlemler Console'da detaylı gösterilir:

```
=== Trigger İçindeki Elementler ===
H: 2 adet
O: 1 adet

=== TEPKİME GERÇEKLEŞTİ: Su Oluşumu (H2O) ===
Materyal rengi: R:0.5 G:0.7 B:1.0 A:0.6
Ürün tipi: liquid
Sıcaklık değişimi: hot
🔥 Tepkime ISINMA ile gerçekleşti!
💧 Ürün: SIVI
✅ Reaktanlar tüketildi ve trigger temizlendi!

🧪 Y Tuşu: Su Oluşumu (H2O) için custom element oluşturuluyor...
✅ ElementMaterial materyali ayarlandı: RGBA(0.500, 0.700, 1.000, 0.600)
✅ DroppedElement materyali ayarlandı: RGBA(0.500, 0.700, 1.000, 0.600)
✅ DroppedElement tag'i ayarlandı: H2O
🎉 Custom element oluşturuldu: H2O
```

---

## 🎓 Gelişmiş Özellikler

### Kendi Tepkimelerinizi Ekleyin

JSON'a yeni tepkimeler ekleyerek sistemi genişletin:

```json
{
  "name": "Asit-Baz Tepkimesi (HCl + NaOH → NaCl + H2O)",
  "reactants": [
    { "element": "HCl", "count": 1 },
    { "element": "NaOH", "count": 1 }
  ],
  "product": {
    "type": "liquid",
    "temperature": "hot",
    "color": {
      "r": 0.9,
      "g": 0.9,
      "b": 1.0,
      "a": 0.8
    }
  }
}
```

Ardından:
1. Tools > Kimya Lab > Tag'leri Yeniden Ekle
2. HCl, NaOH, NaCl tag'leri otomatik eklenir
3. Bu elementlerle tepkime yapabilirsiniz!

---

## 📞 Hızlı Referans

| Tuş | Kontrolcü | Fonksiyon |
|-----|-----------|-----------|
| B | Sağ | Tepkime başlat |
| X | Sol | Beheri temizle |
| Y | Sol | Custom element oluştur |

**Gereksinimler:**
- ✅ CustomElement prefabı (ElementMaterial + DroppedElement child'ları ile)
- ✅ Her child'da Renderer component
- ✅ Tag'lerin Unity'de tanımlı olması (otomatik veya manuel)

**İpucu:** Debug Mode'u açık tutun! 🐛

---

İyi eğlenceler! 🧪✨🔬
