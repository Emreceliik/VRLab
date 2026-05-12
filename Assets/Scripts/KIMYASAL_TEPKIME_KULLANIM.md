# Kimyasal Tepkime Sistemi - Kullanım Kılavuzu

## 📋 Genel Bakış
Bu sistem, VR ortamında kimyasal tepkimeleri simüle etmenizi sağlar. Elementleri bir behere koyup Meta Quest 2'nin sağ kontrolcüsündeki **B tuşuna** basarak tepkimeleri gerçekleştirebilirsiniz.

---

## 🔧 Kurulum Adımları

### 1. Sahne Kurulumu

#### A) Element Checker Oluşturma
1. Beherin içine bir **Trigger Collider** ekleyin
2. Bu objeye `elementCheckerCollider.cs` scriptini ekleyin
3. Bu script, beherin içindeki elementlerin tag'lerini otomatik olarak takip edecek

#### B) Tepkime Kontrolcüsü Kurma
1. Sahneye boş bir GameObject oluşturun (isim: "ChemicalReactionManager")
2. Bu objeye `ChemicalReactionController.cs` scriptini ekleyin
3. Inspector'da şu ayarları yapın:

   **Referanslar:**
   - `Element Checker`: Beherin trigger collider'ına sahip objeyi sürükleyin
   - `Product Object`: Tepkime sonucu aktif olacak ürün objesini sürükleyin
   - `Product Renderer`: Ürün objesinin MeshRenderer componentini sürükleyin

   **Debug:**
   - `Debug Mode`: ✅ (Test aşamasında açık tutun)

#### C) Element Objeleri Hazırlama
1. Her element için bir GameObject oluşturun
2. Her elemente **doğru Tag** atayın:
   - Hidrojen: Tag = "H"
   - Oksijen: Tag = "O"
   - Karbon: Tag = "C"
   - Azot: Tag = "N"
   - vb...
3. Her elemente **Collider** ekleyin (isTrigger = false)
4. Elemente Rigidbody ekleyin (fizik etkileşimi için)

---

## 📝 JSON Tepkime Dosyası

JSON dosyası `Assets/Resources/ChemicalReactions.json` konumundadır.

### Tepkime Formatı:
```json
{
  "name": "Su Oluşumu (H2O)",
  "reactants": [
    { "element": "H", "count": 2 },
    { "element": "O", "count": 1 }
  ],
  "product": {
    "type": "liquid",
    "temperature": "hot",
    "color": {
      "r": 0.5,
      "g": 0.7,
      "b": 1.0,
      "a": 0.6
    }
  }
}
```

### Parametre Açıklamaları:

**Reactants (Girdiler):**
- `element`: Element tag'i (Unity'de objelerin tag'i ile eşleşmeli)
- `count`: Gereken element sayısı

**Product (Ürün):**
- `type`: Madde türü
  - `"solid"` - Katı
  - `"liquid"` - Sıvı
  - `"gas"` - Gaz (yukarı doğru yükselir)

- `temperature`: Sıcaklık değişimi
  - `"normal"` - Sıcaklık değişmez 🌡️
  - `"hot"` - Tepkime ısınma ile gerçekleşir 🔥
  - `"cold"` - Tepkime soğuma ile gerçekleşir ❄️

- `color`: RGBA renk değerleri (0.0 - 1.0 arası)
  - `r`: Kırmızı
  - `g`: Yeşil
  - `b`: Mavi
  - `a`: Şeffaflık (1.0 = opak, 0.0 = tamamen şeffaf)

---

## 🎮 Kullanım

### Adım 1: Elementleri Ekleme
1. VR'da elementleri tutun (grab)
2. Beherin içine bırakın
3. Her element behere girdiğinde trigger çalışır

### Adım 2: Tepkimeyi Başlatma
1. Sağ kontrolcüdeki **B tuşuna** basın
2. Sistem elementleri kontrol eder
3. Tepkime şartları sağlanıyorsa:
   - Ürün objesi aktif olur
   - Materyali klonlanır
   - Rengi JSON'daki değere göre ayarlanır
   - Fiziksel özellikler uygulanır

### Debug Çıktıları
Debug Mode açıksa Console'da şunları göreceksiniz:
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
```

---

## 🐛 Sorun Giderme

### Element tag'leri tanınmıyor
✅ **Çözüm**: Unity'de Project Settings > Tags and Layers'a gidin ve tüm elementlerin tag'lerini ekleyin (H, O, C, N, Na, Cl, Fe, vb.)

### Tepkime gerçekleşmiyor
✅ **Kontrol Listesi**:
- [ ] Element sayıları tam olarak JSON'daki ile eşleşiyor mu?
- [ ] Element tag'leri doğru atanmış mı?
- [ ] B tuşu çalışıyor mu? (Debug Mode açık kontrolcü bağlantısını gösterir)
- [ ] `elementChecker` referansı Inspector'da atanmış mı?

### Ürün görünmüyor
✅ **Kontrol Listesi**:
- [ ] Product Object Inspector'da atanmış mı?
- [ ] Product Renderer atanmış mı?
- [ ] Ürün objesi başlangıçta deaktif mi?

### Materyalin rengi değişmiyor
✅ **Çözüm**: Ürün objesinin materyal shader'ının `_Color` özelliğini desteklediğinden emin olun (Standard shader önerilir)

### Obje yok edildiğinde hala trigger içindeymiş gibi görünüyor
✅ **Çözüm**: `elementCheckerCollider.cs` scriptinde `LateUpdate` methodu var, bu otomatik olarak yok edilmiş objeleri temizler

---

## 🎨 Özelleştirme

### Yeni Tepkime Ekleme
1. `ChemicalReactions.json` dosyasını açın
2. `reactions` dizisine yeni tepkime ekleyin:
```json
{
  "name": "Yeni Tepkime",
  "reactants": [
    { "element": "X", "count": 1 },
    { "element": "Y", "count": 2 }
  ],
  "product": {
    "type": "liquid",
    "temperature": "normal",
    "color": { "r": 1.0, "g": 0.0, "b": 0.0, "a": 1.0 }
  }
}
```

### Efekt Ekleme
`ChemicalReactionController.cs` içindeki şu methodları düzenleyin:
- `ApplyTemperatureEffect()` - Sıcaklık efektleri (particle, ses, titreşim)
- `ApplyPhysicalProperties()` - Fiziksel davranışlar (hareket, collider ayarları)

---

## 📊 Hazır Tepkimeler

JSON dosyasında şu tepkimeler hazır:
1. **Su (H₂O)** - 2H + 1O → Mavi sıvı, ısınma
2. **Hidrojen Peroksit (H₂O₂)** - 2H + 2O → Açık mavi sıvı
3. **Tuz (NaCl)** - 1Na + 1Cl → Beyaz sıvı, ısınma
4. **Karbondioksit (CO₂)** - 1C + 2O → Gri gaz, soğuma
5. **Amonyak (NH₃)** - 1N + 3H → Sarı gaz
6. **Demir Oksit (Fe₂O₃)** - 2Fe + 3O → Kırmızı-kahverengi katı, ısınma
7. **Metanol (CH₃OH)** - 1C + 4H + 1O → Açık mavi sıvı

---

## 🔑 Önemli Notlar

1. **Tam Eşleşme Gerekli**: Tepkime için elementlerin tam olarak JSON'daki sayılarda olması gerekir. Fazla veya eksik element varsa tepkime gerçekleşmez.

2. **Parent Tag Kullanımı**: Script, collider'a çarpan objenin **parent**'inin tag'ini kullanır. Bu sayede alt objelerde collider olsa bile ana objenin elementi temsil etmesi sağlanır.

3. **Materyal Klonlama**: Her tepkimede materyal klonlanır, böylece orijinal materyal bozulmaz.

4. **VR Kontrolcü**: Sistem Meta Quest 2 sağ kontrolcüsü için optimize edilmiştir. Farklı VR sistemleri için input kodunu güncellemeniz gerekebilir.

---

## 💡 İpuçları

- Önce basit tepkimelerle test edin (örn: 2H + 1O)
- Debug Mode'u açık tutarak elementlerin doğru tanındığından emin olun
- Renk değerlerini Unity Color Picker'dan alabilirsiniz (Inspector'da bir Color değeri ayarlayıp RGBA değerlerini kopyalayın)
- Gaz ürünleri için gravity'yi kapatmayı unutmayın
- Sıvı ürünleri için shader'ı transparent yapın (alpha < 1)

---

## 📞 Destek

Sorun yaşarsanız:
1. Debug Mode'u açın
2. Console loglarını kontrol edin
3. Element tag'lerini ve sayılarını doğrulayın
4. JSON formatının doğru olduğundan emin olun

İyi eğlenceler! 🧪🔬✨
