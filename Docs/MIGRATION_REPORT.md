# گزارش مهاجرت RASK از Unreal Engine 5 به Unity 6

**وضعیت کلی:** پروژه‌ی Unity ساخته شده، اما در Unity Editor باز یا کامپایل نشده است. هیچ APK ساخته نشده است. همه‌ی ادعاها باید پس از تست تأیید شوند.

## ۱. چه چیزهایی منتقل شدند؟
- **ساختار پروژه:** پوشه‌های Assets، Scenes، Scripts، Models، Materials، Textures، Audio، Animations، Prefabs، UI، Resources و StreamingAssets.
- **فایل‌های نسخه:** `ProjectVersion.txt` و `ProjectSettings/ProjectVersion.txt` با نسخه‌ی `6000.0.30f1` (این نسخه را با نسخه‌ی واقعی نصب‌شده در Unity Hub تطبیق دهید).
- **Packages/manifest.json:** glTFast، URP، uGUI.
- **مدل‌ها (glTF):** `oil_rig`، `boat`، `ship`، `pine_tree`، `character`، `walk` در `Assets/StreamingAssets/Models`.
- **تکسچر زمین:** `grass_ground.png` در `Assets/Resources` (به‌صورت PNG واقعی).
- **ارتفاع جهان:** همان تابع ارتفاع Godot (گودی دریاچه، صاف بودن بقیه‌ی زمین) در `RaskWorld.cs`.

## ۲. چه چیزهایی بازسازی شدند؟
- **Terrain واقعی Unity** با ۵۱۳×۵۱۳ نمونه‌ی ارتفاع و TerrainLayer چمن (`TerrainBuilder.cs`).
- **آب دریاچه:** صفحه‌ی موج‌دار با CPU و متریال URP شفاف (`WaterSurface.cs`). شفافیت URP نیاز به بررسی در ویرایشگر دارد.
- **کنترل اول‌شخص لمسی:** جوی‌استیک نیمه‌ی چپ، چرخش با کشیدن نیمه‌ی راست، پرش، گرانش (`FirstPersonController.cs`، `TouchInput.cs`).
- **سوار شدن و رانندگی:** دکمه‌ی BOARD، نمای اول‌شخص داخل قایق، DRIVE با نمای سوم‌شخص، گاز و فرمان جداگانه، دنده‌ی عقب محدود، EXIT (`PlayerInteraction.cs`، `BoatController.cs`).
- **بالا رفتن از سکوی نفتی:** پیدا کردن سطح سکو با Raycast و انتقال تدریجی بازیکن (`OilRigInfo.cs`).
- **HUD موبایل:** جوی‌استیک، نوارهای HP/غذا/آب، FPS، دکمه‌های ACTION/DRIVE/EXIT/BRAKE (`RaskHUD.cs`).
- **مینی‌مپ:** زمین، دریاچه، سکو، قایق‌ها و نشانگر بازیکن، با به‌روزرسانی هر نیم ثانیه (`MiniMap.cs`).
- **نورپردازی و محیط:** خورشید، مه‌ی نمایی، نور محیطی ثابت و تنظیمات کیفیت برای موبایل (`QualityConfig.cs`، `RaskBootstrap.cs`).
- **صحنه‌ی اصلی:** `Main.unity` با یک شیء RaskBootstrap که کل جهان را در Start می‌سازد.
- **ساخت APK:** `BuildScript.cs` و GitHub Actions (`.github/workflows/android-build.yml`) با game-ci.

## ۳. چه چیزهایی منتقل نشدند؟
- **انیمیشن راه رفتن:** `walk.gltf` کپی شده، اما پخش آن روی شخصیت پیاده نشده است. دلیل: بدن بازیکن در نمای اول‌شخص مخفی است و آنیمیشن glTF در glTFast نیاز به تنظیم دارد.
- **سیستم‌های بقا:** جمع‌آوری منابع، ابزارها، حیوانات و AI، اسپاون، ذخیره‌سازی موقعیت و آیتم‌ها، ساخت‌وساز، کوله‌پشتی، منوی تنظیمات. هیچ‌کدام پیاده نشده‌اند.
- **جاده‌ها:** در پروژه‌ی Godot و UE5 جاده‌ای وجود نداشت، پس چیزی منتقل نشد.
- **صداها:** در پروژه‌ی اصلی فایل صوتی وجود نداشت.
- **آسمان و ابر:** از Skybox پیش‌فرض Unity استفاده شده؛ Sky Atmosphere معادل مستقیم ندارد.
- **Nanite و Lumen:** استفاده نشده‌اند (مناسب موبایل).
- **درخت‌ها و پوشش گیاهی:** فقط یک درخت پیش‌فرض ساخته می‌شود.
- **یکپارچگی تکسچرهای مدل‌ها:** تکسچرها داخل فایل‌های glTF هستند؛ قبل از تست بررسی نشده‌اند.

## ۴. آیا پروژه بدون خطای کامپایل است؟
**نامعلوم.** کدها در این محیط کامپایل نشده‌اند (Unity در دسترس نبود). احتمال خطای نحوی یا نام API وجود دارد. مهم‌ترین نقاط بررسی:
- نام متد `InstantiateMainSceneAsync` در نسخه‌ی glTFast.
- نام‌های URP در `WaterSurface.cs` (`_Surface`، `_ZWrite`).
- نسخه‌های پکیج‌ها در `Packages/manifest.json`.

## ۵. آیا آماده‌ی ساخت APK است؟
**خیر، هنوز.** پیش‌نیازها:
1. باز کردن پروژه در Unity 6 و رفع خطاهای کامپایل.
2. تنظیم **Active Input Handling** روی **Both** (چون `Input.touches` و `Input.GetAxis` از API قدیمی استفاده می‌کنند).
3. تأیید شفافیت متریال آب در URP.
4. تست صحنه‌ی Main در Editor.
5. برای CI: تنظیم secrets شامل `UNITY_LICENSE`، `UNITY_EMAIL` و `UNITY_PASSWORD` در GitHub.

## نکات
- موتور Unreal از پروژه حذف شده است.
- فایل‌های Godot در این پروژه نیستند.
- فایل‌های `.meta` برای اسکریپت‌ها ساخته شده‌اند؛ `Main.unity` با GUID اسکریپت Bootstrap هماهنگ است.
