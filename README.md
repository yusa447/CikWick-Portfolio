# CikWick | Unity 6 Oyun Geliştirme Portföyü

![Unity 6](https://img.shields.io/badge/Unity-6-222222?style=flat-square&logo=unity&logoColor=white)
![C%23](https://img.shields.io/badge/C%23-512BD4?style=flat-square&logo=dotnet&logoColor=white)
![Proje](https://img.shields.io/badge/T%C3%BCr-E%C4%9Fitim%20projesi-2563EB?style=flat-square)

Unity 6 ve C# ile geliştirdiğim 3B platform oyunu eğitim çalışmam. Bu portföyde eğitim sürecinde öğrendiğim oyun mekaniklerini ve eğitimden bağımsız olarak yaptığım kişisel geliştirmeleri sergiliyorum.

## Oynanış

Oyuncu, mutfak ortamında engellerden ve kendisini takip eden kediden kaçınarak beş yumurta toplamaya çalışır. Can, süre ve güçlendirme sistemleri oyun akışını destekler.

![CikWick oynanışından bir kare](media/oynanis.jpg)

**[▶ Oynanış videosunu izle / indir (19 saniye, sessiz)](media/oynanis.mp4)**

## Eğitimden bağımsız kişisel katkılarım

- **Kamera kontrolü:** Fare hareketiyle yatay ve dikey açıları kontrol edebilen üçüncü şahıs kamera sistemini ekledim. Kamera takibi ve dönüşleri yumuşattım; hareket yönünü kameraya göre güncelledim.
- **Hata düzeltmeleri:** Eğitimdeki temel uygulamadan sonra tespit ettiğim iki hatayı düzelttim.
- **Oyunu geliştirme:** Eğitim içeriğiyle edindiğim bilgileri kullanarak oyunu kendi düzenlemelerimle geliştirmeye devam ettim.

Kişisel kamera geliştirmesine ait örnek kaynak dosyaya [buradan](src/ThirdPersonCameraController.cs) ulaşabilirsiniz. Bu dosya orijinal Unity projesinin oyun durumu ve sahne referanslarına bağlıdır; tek başına çalıştırılabilir bir oyun değildir.

## Teknik kazanımlar

| Alan | Kullanılan teknoloji veya yaklaşım |
| --- | --- |
| Oyun motoru | Unity 6000.0.25f1 |
| Programlama | C# |
| Kamera | Üçüncü şahıs takip, fare kontrolleri ve yumuşak geçişler |
| Karakter ve yapay zekâ | Rigidbody, durum makinesi, NavMesh |
| Oyun sistemleri | Can, sayaç, toplanabilir nesneler, animasyon ve menü yönetimi |

## Ana menü

Aşağıdaki görsel, geliştirme ortamında aldığım ana menü ekran kaydıdır.

![CikWick ana menüsü](media/menu.webp)

## Eğitim kaynağı ve teşekkür

Bu proje **SkinnyDev** tarafından yayımlanan Unity eğitimini temel alır.

- [Sıfırdan Unity ile oyun geliştirme eğitimi – YouTube](https://www.youtube.com/watch?v=KZ5V9xIwwcE)

Oyun geliştirme yolculuğumda sağladığı kapsamlı eğitim ve emeği için SkinnyDev'e teşekkür ederim. Eğitimdeki temel oyun tasarımı ve varlıklar bana ait özgün bir oyun olarak sunulmamaktadır; kişisel katkılarımı yukarıda ayrı olarak belirttim.

## Yayın kapsamı ve lisans

Bu depo bir **portföy ve geliştirme örneğidir**, bağımsız çalıştırılabilir tam oyun projesi değildir. Üçüncü taraf ham modeller, dokular, sesler, eklentiler, Unity proje dosyaları ve eğitim kaynaklarının yeniden dağıtımı için gerekli izinler doğrulanmadığından bu herkese açık depoya dahil edilmemiştir. Görseller ve sessiz video, geliştirdiğim örnek oyunun oynanışını göstermek amacıyla alınan kayıtlarımdır. Üçüncü taraf hakları ilgili sahiplerine aittir.
