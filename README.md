##  🤖 .NetCoreAI Collection

> 🎓 Bu proje, **Murat Yücedağ** hocamızın hazırladığı Udemy'de bulunan 

> **"C# .Net ile Yapay Zeka Entegrasyonları"** eğitim serisi kapsamında geliştirilmiştir.

[📺 Eğitim serisine buradan ulaşabilirsiniz](https://www.udemy.com/course/csharp-net-ile-yapay-zeka-entegrasyonlari/)

---

## 📋 Proje Hakkında
Bu proje, .NET Core 9.0 kullanarak geliştirdiğim ve 17 farklı console uygulamasından oluşuyor. Amacım, yapay zeka teknolojilerini daha yakından tanımak, nasıl çalıştıklarını görmek ve gerçek senaryolar üzerinde pratik yapmaktı.
Projede OpenAI API ile başlayarak GPT-3.5 Turbo, GPT-4, DALL·E, Whisper ve Text-to-Speech gibi servisleri adım adım deneyimledim. Bunun yanında Google Cloud Vision API ve Tesseract OCR ile görüntüden metin okuma, HtmlAgilityPack ve PdfPig ile web scraping ve PDF analizleri, RSS Feed entegrasyonu ile haber özetleme ve sentiment analysis ile duygu analizi gibi günlük hayatta karşılaşılabilecek senaryolar üzerinde çalışmalar yaptım. 

Özellikle 18. projede, RSS Feed entegrasyonu sayesinde farklı haber kaynaklarından içerik çekilmekte ve GPT-4-Turbo modeli kullanılarak bu haberler otomatik olarak özetlenmektedir. Proje, XML parsing ile RSS kaynaklarından en güncel haberleri alır ve her bir haberi AI destekli özetleme ile kullanıcıya sunar. 19. projede, OpenAI’ye girilen parametrelere göre hikaye oluşturma ve bu hikayeye ait görsel üretme işlemleri gerçekleştirilirken, 20. projede ise kullanıcıdan alınan malzemelere göre AI destekli tarif önerisi sunan bir yapı bulunmaktadır. Bu projeler, çalışmam içerisindeki öne çıkanlar arasında yer almaktadır.

Kısacası bu proje, yapay zekayı .NET projelerine nasıl entegre edebileceğimi öğrenmek, ileride daha büyük projelere altyapı oluşturmak için çalıştığım bir eğitim projesidir.

---

### 🤖 AI & ML Servisleri

- **OpenAI API**
  - GPT-3.5-turbo / GPT-4 / GPT-4-turbo (Chat Completions)
  - DALL-E (Image Generation)
  - Whisper (Audio Transcription)
  - Text-to-Speech API

- **Google Cloud Vision API**
  - Image Label Detection
  - Text Recognition (OCR)

---

## 📦 Proje Listesi

### 🤖 OpenAI Entegrasyonları
1. **Project04_OpenAIChat** - ChatGPT ile sohbet uygulaması
2. **Project05_OpenWhisperAudioTranscript** - Ses dosyalarını metne çevirme
3. **Project06_DallEImageGeneration** - AI ile görsel oluşturma
4. **Project09_OpenAITranslate** - Metin çevirisi
5. **Project11_TextToSpeechWithOpenAI** - Metinden sese dönüştürme
6. **Project12_SentimentAIApp** - Duygu analizi
7. **Project13_SentimentWithDegreeAIApp** - Gelişmiş duygu analizi
8. **Project14_ArticleSummarizeAI** - Makale özetleme
9. **Project15_WebScrapingWithOpenAIApi** - Web scraping ve AI analizi
10. **Project16_PdfAnalyzeWithOpenAI** - PDF analizi ve özetleme
11. **Project18_OpenAINewsSummarizeWithRss** - RSS feed'den haber özetleme
12. **Project19_CreateStoryWithAI** - AI ile hikaye oluşturma ve hikayeye göre resim oluşturma
13. **Project20_RecipeSuggestionWithOpenAI** - AI destekli tarif önerisi

### 👁️ Görüntü İşleme
14. **Project07_TesseractOcr** - Tesseract OCR ile metin tanıma
15. **Project08_GoogleCloudVision** - Google Cloud Vision ile OCR
16. **Project17_GoogleCloudVisionImageDetection** - Görsel nesne tespiti

### 🔊 Ses İşleme
17. **Project10_TextToSpeech** - Windows TTS ile metinden sese

---

## 🖼️ Ekran Görüntüleri

<div align="center">
  <img src="ProjectImages/Project-04.png" alt="Project-01" width="800" style="margin: 10px;">
  <img src="ProjectImages/Project-05.png" alt="Project-02" width="800" style="margin: 10px;">
  <img src="ProjectImages/Project-06.png" alt="Project-03" width="800" style="margin: 10px;">
  <img src="ProjectImages/Project-07.png" alt="Project-04" width="800" style="margin: 10px;">
  <img src="ProjectImages/Project-09.png" alt="Project-05" width="800" style="margin: 10px;">
  <img src="ProjectImages/Project-12.png" alt="Project-06" width="800" style="margin: 10px;">
  <img src="ProjectImages/Project-13.png" alt="Project-07" width="800" style="margin: 10px;">
  <img src="ProjectImages/Project-14.png" alt="Project-08" width="800" style="margin: 10px;">
  <img src="ProjectImages/Project-15.png" alt="Project-09" width="800" style="margin: 10px;">
  <img src="ProjectImages/Project-16.png" alt="Project-10" width="800" style="margin: 10px;">
  <img src="ProjectImages/Project-18.png" alt="Project-11" width="800" style="margin: 10px;">
  <img src="ProjectImages/Project-19.png" alt="Project-12" width="800" style="margin: 10px;">
  <img src="ProjectImages/Project-20.png" alt="Project-13" width="800" style="margin: 10px;">
</div>
