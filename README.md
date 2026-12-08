## Hafta 3: Mimari Değerlendirme ve SOLID Prensipleri

### 1. `CihazYoneticisi` neden oluşturuldu?
`Program` sınıfının yalnızca kullanıcı arayüzü (menü ve konsol girdileri) ile ilgilenmesini sağlamak ve cihaz ekleme, arama, listeleme, açma/kapatma, ayarlama gibi iş mantığını (business logic) tek bir merkezde toplamak amacıyla oluşturulmuştur. Bu sayede kodun okunabilirliği, bakımı ve test edilebilirliği artırılmıştır.

### 2. `CihazYoneticisi` neden doğrudan `KonsolBildirimServisi`'ne bağlı değildir?
Sistemi belirli bir bildirim yöntemine sıkı sıkıya bağımlı (tightly coupled) hale getirmemek için doğrudan somut bir sınıf yerine `IBildirimServisi` arayüzüne bağımlı kılınmıştır. İleride konsol yerine SMS, e-posta veya mobil bildirim gibi yeni yöntemler eklendiğinde `CihazYoneticisi` sınıfında hiçbir değişiklik yapmaya gerek kalmaz.

### 3. Bildirim servisi neden constructor üzerinden verilmektedir?
**Dependency Injection (Bağımlılık Enjeksiyonu)** uygulanarak `CihazYoneticisi` sınıfının kendi bağımlılığını (`new KonsolBildirimServisi()`) içeride üretmesinin önüne geçilmiştir. Hangi bildirim servisinin kullanılacağına dışarıdan (uygulamanın başlatıldığı yerden) karar verilmesi sağlanarak esneklik ve gevşek bağlılık (loose coupling) elde edilmiştir.

### 4. Kullanılan SOLID Prensipleri ve Kullanım Amaçları
* **Single Responsibility Principle (Tek Sorumluluk Prensibi):** Her sınıfın yalnızca tek bir sorumluluğu vardır. `Program` sınıfı menü akışını, `CihazYoneticisi` iş mantığını, `KonsolBildirimServisi` bildirim çıktısını ve cihaz sınıfları (`Lamba`, `Klima`, `GuvenlikSistemi`) yalnızca kendi durumlarını yönetir.
* **Open/Closed Principle (Açık/Kapalı Prensibi):** Sistem gelişime açık, değişime kapalıdır. Yeni bir cihaz türü veya yeni bir bildirim servisi (`SmsBildirimServisi` gibi) eklendiğinde mevcut `CihazYoneticisi` kodunu değiştirmek gerekmez.
* **Liskov Substitution Principle (Liskov Yerine Geçme Prensibi):** `Lamba`, `Klima` ve `GuvenlikSistemi` sınıfları, türedikleri `Cihaz` sınıfının yerine sorunsuzca geçebilir ve `List<Cihaz>` koleksiyonu içerisinde polimorfik olarak yönetilebilir.
* **Interface Segregation Principle (Arayüz Ayrımı Prensibi):** Ayarlanabilirlik özelliği `Cihaz` taban sınıfına zorunlu olarak eklenmek yerine `IAyarlanabilir` arayüzü ile ayrılmıştır. Böylece ayar özelliği olmayan `GuvenlikSistemi` sınıfı gereksiz metotları implemente etmek zorunda kalmamıştır.
* **Dependency Inversion Principle (Bağımlılıkların Tersine Çevrilmesi Prensibi):** Üst seviye iş mantığı sınıfı olan `CihazYoneticisi`, alt seviye somut `KonsolBildirimServisi` sınıfına değil, her ikisinin de bağlı olduğu soyut `IBildirimServisi` arayüzüne bağımlıdır.
