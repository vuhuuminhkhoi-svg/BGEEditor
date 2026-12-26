# BGEEditor · Rise of Darkness 1.7.2

Editor WinForms và bản mod cho Brigandine Grand Edition Việt hóa (PS1). Based on the idea of the mod Rise of the Darkness for Brigandine GE, this repo is 100% vibe code with Codex.

**Bản thử nghiệm.** Cần giả lập có RAM 8 MB. Chưa chơi trọn chiến dịch.

## Mod có gì

| Phần | Nội dung |
|---|---|
| Class | 34 class mới (ID 112–145): 16 cho tướng, 18 cho quái, mở bằng cách lên cấp. 112 class gốc giữ nguyên |
| Hình ảnh | 8 tư thế cho mỗi class mới, to bằng hình gốc, 8 kiểu hiệu ứng kỹ năng |
| Skill class | 34 nội tại, 34 đòn sát thương, 12 phép hỗ trợ |
| Unique Skill | 114 kỹ năng, mỗi Rune Knight một kỹ năng, không đổi khi chuyển class |
| Rune Gauge và Ultimate | 114 Ultimate của tướng và 33 của quái cấp cuối, cần đầy 100% gauge |
| Class Mastery | XP riêng cho từng class, 5 bậc, 16 nội tại kế thừa và 7 nội tại ẩn |
| AI | Địch biết dùng skill mới, Unique và Ultimate, có cân nhắc mục tiêu và MP. Di chuyển theo logic gốc |
| Công cụ | Skill Editor, Unique / Ultimate Editor và Passive Manager trên Windows |

**[Xem chi tiết và hình của từng class và skill](#class-và-skill-mới)**

## Bắt đầu

1. Cài .NET Desktop Runtime 9. Tự chuẩn bị hai BIN VH gốc đúng phiên bản trong Disc.cs. Kho mã không kèm đĩa trò chơi, BIOS hay thẻ nhớ.
2. Build theo [mục bên dưới](#build), mở BGEEditor.exe → **Skill Editor** → xuất hai đĩa. Cần trống ít nhất 1,6 GB. Các nút xuất khác tạo bản cũ, không có đủ tính năng.
3. Thư mục xuất có hai cặp BIN/CUE, hai tệp JSON và thẻ Rise-Mastery.mcd trống.
4. Cài giả lập theo hướng dẫn dưới rồi khởi động từ CUE đĩa 1. Không dùng save state của bản cũ.

### Cài đặt giả lập

**[Hướng dẫn từng bước cho PC (DuckStation) và ArkOS (SwanStation)](SETUP.md)**

| | DuckStation | RetroArch, core SwanStation |
|---|---|---|
| RAM 8 MB | Chép hai tệp trong [duckstation](duckstation) vào gamesettings | Core Options → Advanced Settings → Enable 8MB RAM (Dev Console) |
| Khe 1, save chiến dịch | BGE-Campaign.mcd | Memory Card 1 Type → Libretro |
| Khe 2, Mastery | Rise-Mastery.mcd | Memory Card 2 Type → Shared Between All Games |

Hai đĩa phải dùng chung một thẻ Mastery. PCSX-ReARMed không có tùy chọn RAM 8 MB.

Với RAM 2 MB, game chạy chế độ dự phòng và không có hệ thống kỹ năng mới.

## Trong trận

- Mở lệnh tấn công, dùng ↑ ↓ để chọn đòn thường, skill class, Unique hoặc Ultimate. Nhấn → để vào MASTERY.
- Skill class và Unique dùng MP. Ultimate dùng toàn bộ Rune Gauge. Gauge về 0 mỗi lần triển khai.
- Sáu vị vua dùng Ultimate từ đầu, tướng khác cần cấp 10.
- **Mỗi lần mở lại game, chọn Load A hoặc Load B trong MASTERY trước khi đánh.** Chọn Save trước khi tắt nếu trận kết thúc bằng rút lui hoặc sự kiện. Save chiến dịch và Mastery độc lập với nhau.

Chi tiết: [Unique, gauge, Ultimate và AI](ULTIMATE17.md) · [Class Mastery và Passive Manager](MASTERY11.md) · [Chọn mục tiêu](TACTICS09.md) · [Danh sách class](RISE34.md) · [Skill class](Skills.txt) · [Unique và Ultimate](Arts.txt)

## Thay đổi qua các bản

| Bản | Thay đổi chính |
|---|---|
| 0.1 – 0.2 | Chỉnh chỉ số, nhánh tiến hóa và biến thể class trên ID có sẵn |
| 0.3 | Tối đa 5 class mới, bắt đầu từ ID 112, không thay class gốc |
| 0.4 | Đủ 34 class mới với hoạt ảnh tấn công |
| 0.5 | Hoạt ảnh 32×32 tám tư thế, dùng RAM 8 MB |
| 0.6 | 80 skill class và Skill Editor |
| 0.7 | Menu chọn active skill trong trận |
| 0.8 – 0.9 | AI dùng skill, chọn mục tiêu buff/debuff, xem trước vùng tác dụng |
| 1.0 | Class Mastery, nội tại kế thừa, lưu tiến trình vào thẻ khe 2 |
| 1.1 | Nội tại ẩn và Passive Manager. Sau đó sửa màn hình đen khi khởi động và menu Mastery của class gốc |
| 1.2 | Unique Skill cho 114 Rune Knight |
| 1.3 | Rune Gauge và Ultimate của sáu vị vua |
| 1.4 | Ultimate của mọi Rune Knight |
| 1.5 | Ultimate của 33 quái cấp cuối |
| 1.6 | Hoạt ảnh Unique, Ultimate và AI chọn đòn tốt hơn |
| 1.7 | Kiểm tra cân bằng, trận AI tự đánh, tương thích thẻ cũ |
| 1.7.1 | Sửa lỗi tướng class mới bị biến thành quái, phóng to hình class mới, thêm save thử class |
| 1.7.2 | Quái lớn to bằng quái gốc, nhân vật không còn bị thu nhỏ khi ra đòn |

Thẻ Mastery của bản 1.0 và 1.1 cùng Rise-80.skills.json của bản 1.1 dùng tiếp được.

Tài liệu cũ, chỉ để tham khảo: [0.2](EDITOR02.md) · [0.3](NEW-CLASSES.md) · [0.4](RISE34.md) · [0.5](BATTLE32.md) · [0.6](SKILLS06.md) · [0.7](MENU07.md) · [0.9](TACTICS09.md) · [1.1](MASTERY11.md)

## Đã kiểm thử và giới hạn

- **Đã thử trên cả hai đĩa:** mô phỏng R3000 toàn bộ kỹ năng. Trên DuckStation: khởi động CUE tới bước khởi tạo đồ họa, dùng từng Unique và Ultimate, lưu và nạp thẻ, 19 trận mẫu do AI tự đánh.
- **Chưa thử:** chơi trọn chiến dịch, nạp save chiến dịch thật, máy PS1 thật.
- Cân bằng dựa trên ngân sách điểm và trận mẫu, chưa có dữ liệu từ người chơi.
- Điểm Mastery khi chiếm thành dựa vào vị trí tướng cuối bị hạ.

## Build

Cần Windows và .NET SDK 9.0.300. Chỉ cần Zig 0.13.0 khi sửa mã MIPS và Node.js khi chạy kiểm thử.

```powershell
$env:BGE_DIR = 'D:\BGE VH'                    # thư mục chứa hai BIN gốc
./build-skills.ps1 -z C:\zig\zig.exe          # chỉ khi sửa mã MIPS
dotnet publish -c Release -o bin/Rise17
dotnet bin/Rise17/BGEEditor.dll --ui-test
dotnet bin/Rise17/BGEEditor.dll --skills obj  # xuất hai đĩa vào obj/BGE-Mod-...
```

Phần class và skill của README cùng hình trong docs/img được tạo bằng `dotnet bin/Rise17/BGEEditor.dll --docs .`. Chạy lại sau khi sửa Skills.txt, Arts.txt hoặc ảnh class.

Kiểm thử đĩa đã xuất: xem [ULTIMATE17.md](ULTIMATE17.md#build-và-kiểm-thử).

skills.mips chỉ chứa mã mở rộng do dự án biên dịch. Thiết kế class dựa trên sơ đồ Rise of Darkness do người dùng cung cấp.

<!-- catalog:start -->
<!-- Tự tạo bằng BGEEditor.dll --docs. Sửa dữ liệu nguồn rồi chạy lại, không sửa tay phần này. -->

## Class và skill mới

Số liệu là giá trị mặc định, có thể đổi trong Skill Editor. Hình được dựng từ đúng khung hình trong mod.

- **Đòn vật lý** ghi % so với đòn đánh thường. **Phép** gây sát thương gốc bằng sức mạnh + INT người dùng − nửa INT mục tiêu, tầm ít nhất 3 ô.
- **Nội tại** tự kích hoạt. **Active** và **Support** chọn trong lệnh tấn công, tốn MP. Đòn lan của skill class gây đủ sát thương lên mọi mục tiêu.
- Chỉ số class lấy theo class mẫu, riêng DEF cộng 10. Di chuyển là giá trị lưu trong dữ liệu game. Class mới cũng giữ kỹ năng gốc của class mẫu.
- **Kế thừa**: đạt 300 XP với class đó thì mang nội tại này sang class khác. Mở ô ở cấp 10 và 20.

### Class tướng

16 class. Đây là class của Rune Knight nên có thêm Unique, Ultimate và Class Mastery của tướng.

| | Class | Lên từ | Cấp |
|---|---|---|---|
| <img src="docs/img/class-112.png" alt="Royal Knight" width="48"> | [Royal Knight](#royal-knight) | Paladin | 30 |
| <img src="docs/img/class-113.png" alt="Dark Knight" width="48"> | [Dark Knight](#dark-knight) | Black Knight | 30 |
| <img src="docs/img/class-114.png" alt="Daimyo" width="48"> | [Daimyo](#daimyo) | Shogun | 30 |
| <img src="docs/img/class-115.png" alt="Brigand" width="48"> | [Brigand](#brigand) | Berserker | 10 |
| <img src="docs/img/class-116.png" alt="Griff Rider" width="48"> | [Griff Rider](#griff-rider) | Brigand | 30 |
| <img src="docs/img/class-117.png" alt="Sword Master" width="48"> | [Sword Master](#sword-master) | Champion | 30 |
| <img src="docs/img/class-118.png" alt="Assassin" width="48"> | [Assassin](#assassin) | Shadow Master | 30 |
| <img src="docs/img/class-119.png" alt="Lycanthrope" width="48"> | [Lycanthrope](#lycanthrope) | Guardian | 30 |
| <img src="docs/img/class-120.png" alt="Pipe" width="48"> | [Pipe](#pipe) | Cardinal | 30 |
| <img src="docs/img/class-121.png" alt="Gunner" width="48"> | [Gunner](#gunner) | Artemis | 30 |
| <img src="docs/img/class-122.png" alt="Pegasus Knight" width="48"> | [Pegasus Knight](#pegasus-knight) | Valkyrie | 30 |
| <img src="docs/img/class-123.png" alt="Summoner" width="48"> | [Summoner](#summoner) | Cleric | 10 |
| <img src="docs/img/class-124.png" alt="High Summoner" width="48"> | [High Summoner](#high-summoner) | Summoner | 20 |
| <img src="docs/img/class-125.png" alt="Arch Summoner" width="48"> | [Arch Summoner](#arch-summoner) | High Summoner | 30 |
| <img src="docs/img/class-126.png" alt="Rogue" width="48"> | [Rogue](#rogue) | Ranger | 10 |
| <img src="docs/img/class-127.png" alt="Shooting Star" width="48"> | [Shooting Star](#shooting-star) | Archer | 20 |

#### Royal Knight

<img src="docs/img/class-112.png" alt="Royal Knight" width="96"> <img src="docs/img/class-112-poses.png" alt="Royal Knight: lấy đà, ra đòn, bước, trúng đòn, gục" width="560">

ID 112 · lên từ **Paladin** ở cấp **30** · class cuối  
Di chuyển 12 · DEF 145 · HP +140 · MP +50 · mẫu Paladin  
Kế thừa: Đồng minh trong 2 ô giảm 8% sát thương

| Hiệu&nbsp;ứng&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; | Skill | Loại | MP | Tác dụng |
|---|---|---|---|---|
| <img src="docs/img/skill-112-0.png" alt="Royal Guard" width="168"> | **Royal Guard** | Nội tại | – | Bản thân và đồng minh trong 2 ô nhận ít hơn 15% sát thương |
| <img src="docs/img/skill-112-1.png" alt="Holy Judgment" width="168"> | **Holy Judgment** | Active, vật lý | 45 | 160% sát thương hệ Trắng, 30% gây choáng 1 lượt |

#### Dark Knight

<img src="docs/img/class-113.png" alt="Dark Knight" width="96"> <img src="docs/img/class-113-poses.png" alt="Dark Knight: lấy đà, ra đòn, bước, trúng đòn, gục" width="560">

ID 113 · lên từ **Black Knight** ở cấp **30** · class cuối  
Di chuyển 12 · DEF 140 · HP +160 · MP +40 · mẫu Black Knight  
Kế thừa: Hút 12% sát thương vật lý

| Hiệu&nbsp;ứng&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; | Skill | Loại | MP | Tác dụng |
|---|---|---|---|---|
| <img src="docs/img/skill-113-0.png" alt="Soul Reaver" width="168"> | **Soul Reaver** | Nội tại | – | Đòn vật lý hút 25% sát thương gây ra thành HP |
| <img src="docs/img/skill-113-1.png" alt="Death Strike" width="168"> | **Death Strike** | Active, vật lý | 35 | 180% sát thương hệ Đen, tự mất 10% HP hiện tại |

#### Daimyo

<img src="docs/img/class-114.png" alt="Daimyo" width="96"> <img src="docs/img/class-114-poses.png" alt="Daimyo: lấy đà, ra đòn, bước, trúng đòn, gục" width="560">

ID 114 · lên từ **Shogun** ở cấp **30** · class cuối  
Di chuyển 12 · DEF 140 · HP +150 · MP +0 · mẫu Shogun  
Kế thừa: Chí mạng +10%

| Hiệu&nbsp;ứng&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; | Skill | Loại | MP | Tác dụng |
|---|---|---|---|---|
| <img src="docs/img/skill-114-0.png" alt="Bushido" width="168"> | **Bushido** | Nội tại | – | 20% cơ hội chí mạng (+50% sát thương), +10 chính xác |
| <img src="docs/img/skill-114-1.png" alt="Sakura Storm" width="168"> | **Sakura Storm** | Active, vật lý | 60 | 130% sát thương lên mọi địch trong 1 ô quanh mình |

#### Brigand

<img src="docs/img/class-115.png" alt="Brigand" width="96"> <img src="docs/img/class-115-poses.png" alt="Brigand: lấy đà, ra đòn, bước, trúng đòn, gục" width="560">

ID 115 · lên từ **Berserker** ở cấp **10** · lên tiếp Griff Rider (cấp 30)  
Di chuyển 12 · DEF 125 · HP +140 · MP +20 · mẫu Berserker  
Kế thừa: Hạ địch hồi 8% HP

| Hiệu&nbsp;ứng&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; | Skill | Loại | MP | Tác dụng |
|---|---|---|---|---|
| <img src="docs/img/skill-115-0.png" alt="Plunder" width="168"> | **Plunder** | Nội tại | – | Hạ địch hồi 15% HP và 10% MP |
| <img src="docs/img/skill-115-1.png" alt="Armor Break" width="168"> | **Armor Break** | Active, vật lý | 30 | 140% sát thương, mục tiêu nhận thêm 25% sát thương trong 2 lượt |

#### Griff Rider

<img src="docs/img/class-116.png" alt="Griff Rider" width="96"> <img src="docs/img/class-116-poses.png" alt="Griff Rider: lấy đà, ra đòn, bước, trúng đòn, gục" width="560">

ID 116 · lên từ **Brigand** ở cấp **30** · class cuối  
Di chuyển 12 · DEF 125 · HP +140 · MP +20 · mẫu Berserker  
Kế thừa: Tăng 12% sát thương lên mục tiêu mặt đất

| Hiệu&nbsp;ứng&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; | Skill | Loại | MP | Tác dụng |
|---|---|---|---|---|
| <img src="docs/img/skill-116-0.png" alt="Sky Hunter" width="168"> | **Sky Hunter** | Nội tại | – | +25% sát thương lên địch không bay |
| <img src="docs/img/skill-116-1.png" alt="Dive Bomb" width="168"> | **Dive Bomb** | Active, vật lý | 50 | 170% sát thương, tầm 3 ô |

#### Sword Master

<img src="docs/img/class-117.png" alt="Sword Master" width="96"> <img src="docs/img/class-117-poses.png" alt="Sword Master: lấy đà, ra đòn, bước, trúng đòn, gục" width="560">

ID 117 · lên từ **Champion** ở cấp **30** · class cuối  
Di chuyển 15 · DEF 135 · HP +160 · MP +20 · mẫu Champion  
Kế thừa: Né vật lý 12%

| Hiệu&nbsp;ứng&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; | Skill | Loại | MP | Tác dụng |
|---|---|---|---|---|
| <img src="docs/img/skill-117-0.png" alt="Sword Instinct" width="168"> | **Sword Instinct** | Nội tại | – | 25% cơ hội né đòn vật lý, trừ Ultimate |
| <img src="docs/img/skill-117-1.png" alt="Triple Slash" width="168"> | **Triple Slash** | Active, vật lý | 55 | 3 nhát, mỗi nhát 65%, gộp thành một lần sát thương |

#### Assassin

<img src="docs/img/class-118.png" alt="Assassin" width="96"> <img src="docs/img/class-118-poses.png" alt="Assassin: lấy đà, ra đòn, bước, trúng đòn, gục" width="560">

ID 118 · lên từ **Shadow Master** ở cấp **30** · class cuối  
Di chuyển 16 · DEF 130 · HP +150 · MP +30 · mẫu Shadow Master  
Kế thừa: Thêm 25% sát thương khi địch dưới 30% HP

| Hiệu&nbsp;ứng&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; | Skill | Loại | MP | Tác dụng |
|---|---|---|---|---|
| <img src="docs/img/skill-118-0.png" alt="Executioner" width="168"> | **Executioner** | Nội tại | – | +50% sát thương khi địch dưới 30% HP |
| <img src="docs/img/skill-118-1.png" alt="Shadow Kill" width="168"> | **Shadow Kill** | Active, vật lý | 60 | 165% sát thương hệ Đen, bỏ qua 50% DEF, không bị phản công |

#### Lycanthrope

<img src="docs/img/class-119.png" alt="Lycanthrope" width="96"> <img src="docs/img/class-119-poses.png" alt="Lycanthrope: lấy đà, ra đòn, bước, trúng đòn, gục" width="560">

ID 119 · lên từ **Guardian** ở cấp **30** · class cuối  
Di chuyển 15 · DEF 135 · HP +120 · MP +80 · mẫu Guardian  
Kế thừa: Thêm 2% công mỗi 10% HP mất

| Hiệu&nbsp;ứng&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; | Skill | Loại | MP | Tác dụng |
|---|---|---|---|---|
| <img src="docs/img/skill-119-0.png" alt="Blood Rage" width="168"> | **Blood Rage** | Nội tại | – | +4% sát thương cho mỗi 10% HP đã mất |
| <img src="docs/img/skill-119-1.png" alt="Savage Claw" width="168"> | **Savage Claw** | Active, vật lý | 40 | 2 đòn, mỗi đòn 85%, 30% gây độc 3 lượt |

#### Pipe

<img src="docs/img/class-120.png" alt="Pipe" width="96"> <img src="docs/img/class-120-poses.png" alt="Pipe: lấy đà, ra đòn, bước, trúng đòn, gục" width="560">

ID 120 · lên từ **Cardinal** ở cấp **30** · class cuối  
Di chuyển 12 · DEF 135 · HP +90 · MP +100 · mẫu Cardinal  
Kế thừa: Đồng minh trong 2 ô giảm 8% sát thương phép

| Hiệu&nbsp;ứng&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; | Skill | Loại | MP | Tác dụng |
|---|---|---|---|---|
| <img src="docs/img/skill-120-0.png" alt="Divine Presence" width="168"> | **Divine Presence** | Nội tại | – | Bản thân và đồng minh trong 2 ô nhận ít hơn 15% sát thương phép |
| <img src="docs/img/skill-120-1.png" alt="Heaven's Wrath" width="168"> | **Heaven's Wrath** | Active, phép | 110 | Phép sức mạnh 200 hệ Trắng, lan 1 ô quanh mục tiêu |
| <img src="docs/img/skill-120-2.png" alt="Sacred Blessing" width="168"> | **Sacred Blessing** | Support | 130 | Chọn đồng minh trong 2 ô, tác dụng 2 ô quanh đó: hồi 20% HP, giải độc và choáng, giảm 20% sát thương nhận trong 2 lượt |

#### Gunner

<img src="docs/img/class-121.png" alt="Gunner" width="96"> <img src="docs/img/class-121-poses.png" alt="Gunner: lấy đà, ra đòn, bước, trúng đòn, gục" width="560">

ID 121 · lên từ **Artemis** ở cấp **30** · class cuối  
Di chuyển 12 · DEF 135 · HP +130 · MP +40 · mẫu Artemis  
Kế thừa: Đứng yên tăng 10 điểm chính xác

| Hiệu&nbsp;ứng&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; | Skill | Loại | MP | Tác dụng |
|---|---|---|---|---|
| <img src="docs/img/skill-121-0.png" alt="Sharpshooter" width="168"> | **Sharpshooter** | Nội tại | – | Nếu chưa di chuyển: +20 chính xác, 15% chí mạng (+50% sát thương) |
| <img src="docs/img/skill-121-1.png" alt="Piercing Shot" width="168"> | **Piercing Shot** | Active, vật lý | 45 | 140% sát thương, xuyên đường thẳng 4 ô |

#### Pegasus Knight

<img src="docs/img/class-122.png" alt="Pegasus Knight" width="96"> <img src="docs/img/class-122-poses.png" alt="Pegasus Knight: lấy đà, ra đòn, bước, trúng đòn, gục" width="560">

ID 122 · lên từ **Valkyrie** ở cấp **30** · class cuối  
Di chuyển 12 · DEF 140 · HP +140 · MP +40 · mẫu Valkyrie  
Kế thừa: Thêm 3% sát thương mỗi ô, tối đa 18%

| Hiệu&nbsp;ứng&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; | Skill | Loại | MP | Tác dụng |
|---|---|---|---|---|
| <img src="docs/img/skill-122-0.png" alt="Divine Momentum" width="168"> | **Divine Momentum** | Nội tại | – | +5% sát thương cho mỗi ô đã đi, tối đa +30% |
| <img src="docs/img/skill-122-1.png" alt="Heaven Spear" width="168"> | **Heaven Spear** | Active, vật lý | 50 | 160% sát thương hệ Trắng, thêm 30% lên địch hệ Đen |

#### Summoner

<img src="docs/img/class-123.png" alt="Summoner" width="96"> <img src="docs/img/class-123-poses.png" alt="Summoner: lấy đà, ra đòn, bước, trúng đòn, gục" width="560">

ID 123 · lên từ **Cleric** ở cấp **10** · lên tiếp High Summoner (cấp 20)  
Di chuyển 12 · DEF 115 · HP +50 · MP +60 · mẫu Cleric  
Kế thừa: Quái dưới quyền tăng 5% công

| Hiệu&nbsp;ứng&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; | Skill | Loại | MP | Tác dụng |
|---|---|---|---|---|
| <img src="docs/img/skill-123-0.png" alt="Spirit Link" width="168"> | **Spirit Link** | Nội tại | – | Quái dưới quyền +10% công |
| <img src="docs/img/skill-123-1.png" alt="Komodo Breath" width="168"> | **Komodo Breath** | Active, phép | 65 | Phép sức mạnh 150 hệ Lửa lên một mục tiêu |
| <img src="docs/img/skill-123-2.png" alt="Beast Empower" width="168"> | **Beast Empower** | Support | 55 | Một quái đồng minh trong 3 ô: +25% công, giảm 15% sát thương nhận trong 3 lượt |

#### High Summoner

<img src="docs/img/class-124.png" alt="High Summoner" width="96"> <img src="docs/img/class-124-poses.png" alt="High Summoner: lấy đà, ra đòn, bước, trúng đòn, gục" width="560">

ID 124 · lên từ **Summoner** ở cấp **20** · lên tiếp Arch Summoner (cấp 30)  
Di chuyển 12 · DEF 125 · HP +70 · MP +80 · mẫu Lector  
Kế thừa: Quái dưới quyền hồi 3% HP mỗi lượt

| Hiệu&nbsp;ứng&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; | Skill | Loại | MP | Tác dụng |
|---|---|---|---|---|
| <img src="docs/img/skill-124-0.png" alt="Advanced Contract" width="168"> | **Advanced Contract** | Nội tại | – | Quái dưới quyền hồi 5% HP mỗi lượt |
| <img src="docs/img/skill-124-1.png" alt="Minotaur Rampage" width="168"> | **Minotaur Rampage** | Active, phép | 95 | Phép sức mạnh 190, lan 1 ô quanh mục tiêu, 30% gây choáng 1 lượt |
| <img src="docs/img/skill-124-2.png" alt="War Beast Pact" width="168"> | **War Beast Pact** | Support | 100 | Chọn quái đồng minh trong 2 ô, tác dụng lên quái trong 2 ô quanh đó: +25% công, giảm 20% sát thương nhận trong 2 lượt |

#### Arch Summoner

<img src="docs/img/class-125.png" alt="Arch Summoner" width="96"> <img src="docs/img/class-125-poses.png" alt="Arch Summoner: lấy đà, ra đòn, bước, trúng đòn, gục" width="560">

ID 125 · lên từ **High Summoner** ở cấp **30** · class cuối  
Di chuyển 12 · DEF 135 · HP +90 · MP +100 · mẫu Saint  
Kế thừa: Quái dưới quyền tăng 8% công và thủ

| Hiệu&nbsp;ứng&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; | Skill | Loại | MP | Tác dụng |
|---|---|---|---|---|
| <img src="docs/img/skill-125-0.png" alt="Eternal Contract" width="168"> | **Eternal Contract** | Nội tại | – | Quái dưới quyền +15% công, giảm 15% sát thương nhận, hồi 5% HP mỗi lượt |
| <img src="docs/img/skill-125-1.png" alt="Tiamat Apocalypse" width="168"> | **Tiamat Apocalypse** | Active, phép | 180 | Phép sức mạnh 260 hệ Đen và Nước, lan 2 ô quanh mục tiêu |
| <img src="docs/img/skill-125-2.png" alt="Astral Dominion" width="168"> | **Astral Dominion** | Support | 150 | Chọn quái đồng minh trong 3 ô, tác dụng lên quái trong 3 ô quanh đó: +30% công, giảm 30% sát thương nhận, +1 MOVE trong 2 lượt |

#### Rogue

<img src="docs/img/class-126.png" alt="Rogue" width="96"> <img src="docs/img/class-126-poses.png" alt="Rogue: lấy đà, ra đòn, bước, trúng đòn, gục" width="560">

ID 126 · lên từ **Ranger** ở cấp **10** · class cuối  
Di chuyển 15 · DEF 120 · HP +130 · MP +20 · mẫu Shadow  
Kế thừa: Thêm 15% sát thương lên địch bị debuff

| Hiệu&nbsp;ứng&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; | Skill | Loại | MP | Tác dụng |
|---|---|---|---|---|
| <img src="docs/img/skill-126-0.png" alt="Opportunist" width="168"> | **Opportunist** | Nội tại | – | +30% sát thương lên địch có trạng thái xấu hoặc đang bị suy yếu |
| <img src="docs/img/skill-126-1.png" alt="Venom Blade" width="168"> | **Venom Blade** | Active, vật lý | 30 | 135% sát thương, 70% gây độc 3 lượt |

#### Shooting Star

<img src="docs/img/class-127.png" alt="Shooting Star" width="96"> <img src="docs/img/class-127-poses.png" alt="Shooting Star: lấy đà, ra đòn, bước, trúng đòn, gục" width="560">

ID 127 · lên từ **Archer** ở cấp **20** · class cuối  
Di chuyển 12 · DEF 135 · HP +130 · MP +40 · mẫu Artemis  
Kế thừa: Sau khi đánh tăng 1 MOVE tạm thời

| Hiệu&nbsp;ứng&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; | Skill | Loại | MP | Tác dụng |
|---|---|---|---|---|
| <img src="docs/img/skill-127-0.png" alt="Star Step" width="168"> | **Star Step** | Nội tại | – | Sau khi đánh trúng +2 MOVE đến lượt kế tiếp |
| <img src="docs/img/skill-127-1.png" alt="Meteor Lance" width="168"> | **Meteor Lance** | Active, vật lý | 55 | 175% sát thương hệ Trắng, tầm 3 ô |

### Class quái

18 class. Quái ở class cuối của nhánh có Ultimate riêng, không có Unique.

| | Class | Lên từ | Cấp |
|---|---|---|---|
| <img src="docs/img/class-128.png" alt="Komodo" width="48"> | [Komodo](#komodo) | Lizard Man | 10 |
| <img src="docs/img/class-129.png" alt="Minotaur" width="48"> | [Minotaur](#minotaur) | Giant | 10 |
| <img src="docs/img/class-130.png" alt="Doppelganger" width="48"> | [Doppelganger](#doppelganger) | Vampire | 20 |
| <img src="docs/img/class-131.png" alt="Champion Centaur" width="48"> | [Champion Centaur](#champion-centaur) | High Centaur | 20 |
| <img src="docs/img/class-132.png" alt="Centaur Warchief" width="48"> | [Centaur Warchief](#centaur-warchief) | High Centaur | 20 |
| <img src="docs/img/class-133.png" alt="Twin Head Wyvern" width="48"> | [Twin Head Wyvern](#twin-head-wyvern) | Couatl | 20 |
| <img src="docs/img/class-134.png" alt="Holy Pegasus" width="48"> | [Holy Pegasus](#holy-pegasus) | Pegasus | 20 |
| <img src="docs/img/class-135.png" alt="Darkness" width="48"> | [Darkness](#darkness) | Nightmare | 20 |
| <img src="docs/img/class-136.png" alt="Ceberus" width="48"> | [Ceberus](#ceberus) | Fenrir | 20 |
| <img src="docs/img/class-137.png" alt="King Scorpion" width="48"> | [King Scorpion](#king-scorpion) | Death Needle | 20 |
| <img src="docs/img/class-138.png" alt="Carnivore" width="48"> | [Carnivore](#carnivore) | Maneater | 20 |
| <img src="docs/img/class-139.png" alt="Queenbird" width="48"> | [Queenbird](#queenbird) | Phoenix | 20 |
| <img src="docs/img/class-140.png" alt="Master Jinn" width="48"> | [Master Jinn](#master-jinn) | Djinni, Efreet, Marid, Dao, Shaitan | 20 |
| <img src="docs/img/class-141.png" alt="Orochi" width="48"> | [Orochi](#orochi) | Tiamat | 20 |
| <img src="docs/img/class-142.png" alt="Dryst" width="48"> | [Dryst](#dryst) | Fairy | 20 |
| <img src="docs/img/class-143.png" alt="Godgriff" width="48"> | [Godgriff](#godgriff) | Holy Griffin | 20 |
| <img src="docs/img/class-144.png" alt="Darkgriff" width="48"> | [Darkgriff](#darkgriff) | Griffin | 10 |
| <img src="docs/img/class-145.png" alt="Devilgriff" width="48"> | [Devilgriff](#devilgriff) | Darkgriff | 20 |

#### Komodo

<img src="docs/img/class-128.png" alt="Komodo" width="96"> <img src="docs/img/class-128-poses.png" alt="Komodo: lấy đà, ra đòn, bước, trúng đòn, gục" width="560">

ID 128 · lên từ **Lizard Man** ở cấp **10** · class cuối  
Di chuyển 12 · DEF 125 · HP +0 · MP +0 · mẫu Lizard Man

| Hiệu&nbsp;ứng&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; | Skill | Loại | MP | Tác dụng |
|---|---|---|---|---|
| <img src="docs/img/skill-128-0.png" alt="Thick Scales" width="168"> | **Thick Scales** | Nội tại | – | Giảm 20% sát thương vật lý nhận vào |
| <img src="docs/img/skill-128-1.png" alt="Venom Bite" width="168"> | **Venom Bite** | Active, vật lý | 30 | 145% sát thương, 60% gây độc 3 lượt |
| <img src="docs/img/ultimate-thunder.png" alt="Komodo Hellmaw" width="144"> | **Komodo Hellmaw** | Ultimate | 100% gauge | 325% sát thương vật lý hệ Lục; tầm 2; 80% độc; hút 25% máu; 3 lượt |

#### Minotaur

<img src="docs/img/class-129.png" alt="Minotaur" width="96"> <img src="docs/img/class-129-poses.png" alt="Minotaur: lấy đà, ra đòn, bước, trúng đòn, gục" width="560">

ID 129 · lên từ **Giant** ở cấp **10** · class cuối  
Di chuyển 14 · DEF 125 · HP +20 · MP +0 · mẫu Titan

| Hiệu&nbsp;ứng&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; | Skill | Loại | MP | Tác dụng |
|---|---|---|---|---|
| <img src="docs/img/skill-129-0.png" alt="Berserk" width="168"> | **Berserk** | Nội tại | – | +35% sát thương khi dưới 50% HP |
| <img src="docs/img/skill-129-1.png" alt="Earth Shatter" width="168"> | **Earth Shatter** | Active, vật lý | 50 | 140% sát thương lên mọi địch trong 1 ô quanh mình, 25% gây choáng 1 lượt |
| <img src="docs/img/ultimate-blade.png" alt="Labyrinth Collapse" width="144"> | **Labyrinth Collapse** | Ultimate | 100% gauge | 200% sát thương vật lý; tầm 1, lan 2 ô quanh người dùng; 30% choáng; 1 lượt |

#### Doppelganger

<img src="docs/img/class-130.png" alt="Doppelganger" width="96"> <img src="docs/img/class-130-poses.png" alt="Doppelganger: lấy đà, ra đòn, bước, trúng đòn, gục" width="560">

ID 130 · lên từ **Vampire** ở cấp **20** · class cuối  
Di chuyển 12 · DEF 115 · HP +20 · MP +10 · mẫu Vampire

| Hiệu&nbsp;ứng&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; | Skill | Loại | MP | Tác dụng |
|---|---|---|---|---|
| <img src="docs/img/skill-130-0.png" alt="Mirror Body" width="168"> | **Mirror Body** | Nội tại | – | Phản lại 20% sát thương phép, không hạ gục kẻ đánh |
| <img src="docs/img/skill-130-1.png" alt="Shadow Clone" width="168"> | **Shadow Clone** | Active, phép | 80 | Phép sức mạnh 175 hệ Đen lên một mục tiêu |
| <img src="docs/img/skill-130-2.png" alt="Identity Theft" width="168"> | **Identity Theft** | Support | 70 | Một địch trong 3 ô giảm 25% công, bản thân +15% công trong 2 lượt |
| <img src="docs/img/ultimate-dark.png" alt="Thousand Faces" width="144"> | **Thousand Faces** | Ultimate | 100% gauge | 330% sát thương vật lý hệ Đen; tầm 2; giảm 30% công địch; chí mạng +25%; xóa buff; 2 lượt |

#### Champion Centaur

<img src="docs/img/class-131.png" alt="Champion Centaur" width="96"> <img src="docs/img/class-131-poses.png" alt="Champion Centaur: lấy đà, ra đòn, bước, trúng đòn, gục" width="560">

ID 131 · lên từ **High Centaur** ở cấp **20** · class cuối  
Di chuyển 14 · DEF 120 · HP +20 · MP +0 · mẫu High Centaur

| Hiệu&nbsp;ứng&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; | Skill | Loại | MP | Tác dụng |
|---|---|---|---|---|
| <img src="docs/img/skill-131-0.png" alt="Master Archer" width="168"> | **Master Archer** | Nội tại | – | +1 tầm đánh, +15 chính xác |
| <img src="docs/img/skill-131-1.png" alt="Arrow Rain" width="168"> | **Arrow Rain** | Active, vật lý | 55 | 125% sát thương, tầm 4 ô, lan 1 ô quanh mục tiêu |
| <img src="docs/img/ultimate-holy.png" alt="Starfall Volley" width="144"> | **Starfall Volley** | Ultimate | 100% gauge | 225% sát thương vật lý hệ Trắng; tầm 6, lan 1 ô quanh mục tiêu; chí mạng +20% |

#### Centaur Warchief

<img src="docs/img/class-132.png" alt="Centaur Warchief" width="96"> <img src="docs/img/class-132-poses.png" alt="Centaur Warchief: lấy đà, ra đòn, bước, trúng đòn, gục" width="560">

ID 132 · lên từ **High Centaur** ở cấp **20** · class cuối  
Di chuyển 14 · DEF 120 · HP +20 · MP +0 · mẫu High Centaur

| Hiệu&nbsp;ứng&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; | Skill | Loại | MP | Tác dụng |
|---|---|---|---|---|
| <img src="docs/img/skill-132-0.png" alt="War Leader" width="168"> | **War Leader** | Nội tại | – | Bản thân và đồng minh trong 2 ô +15% công |
| <img src="docs/img/skill-132-1.png" alt="Stampede" width="168"> | **Stampede** | Active, vật lý | 45 | 155% sát thương, xuyên đường thẳng 3 ô |
| <img src="docs/img/ultimate-thunder.png" alt="Thunder Herd" width="144"> | **Thunder Herd** | Ultimate | 100% gauge | 260% sát thương vật lý hệ Lục; tầm 3, xuyên thẳng 3 ô; đồng minh trong 2 ô tăng 20% công; 2 lượt |

#### Twin Head Wyvern

<img src="docs/img/class-133.png" alt="Twin Head Wyvern" width="96"> <img src="docs/img/class-133-poses.png" alt="Twin Head Wyvern: lấy đà, ra đòn, bước, trúng đòn, gục" width="560">

ID 133 · lên từ **Couatl** ở cấp **20** · class cuối  
Di chuyển 14 · DEF 125 · HP +20 · MP +10 · mẫu Couatl

| Hiệu&nbsp;ứng&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; | Skill | Loại | MP | Tác dụng |
|---|---|---|---|---|
| <img src="docs/img/skill-133-0.png" alt="Dual Instinct" width="168"> | **Dual Instinct** | Nội tại | – | Đòn vật lý có 30% cơ hội gây thêm 50% sát thương |
| <img src="docs/img/skill-133-1.png" alt="Twin Breath" width="168"> | **Twin Breath** | Active, vật lý | 65 | 2 luồng, mỗi luồng 85%, 100% gây độc 3 lượt |
| <img src="docs/img/ultimate-thunder.png" alt="Twin Tempest Fang" width="144"> | **Twin Tempest Fang** | Ultimate | 100% gauge | 235% sát thương vật lý hệ Lục; tầm 2, lan 1 ô quanh mục tiêu; 50% độc; 3 lượt |

#### Holy Pegasus

<img src="docs/img/class-134.png" alt="Holy Pegasus" width="96"> <img src="docs/img/class-134-poses.png" alt="Holy Pegasus: lấy đà, ra đòn, bước, trúng đòn, gục" width="560">

ID 134 · lên từ **Pegasus** ở cấp **20** · class cuối  
Di chuyển 12 · DEF 120 · HP +10 · MP +20 · mẫu Pegasus

| Hiệu&nbsp;ứng&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; | Skill | Loại | MP | Tác dụng |
|---|---|---|---|---|
| <img src="docs/img/skill-134-0.png" alt="Healing Aura" width="168"> | **Healing Aura** | Nội tại | – | Bản thân và đồng minh trong 2 ô hồi 5% HP mỗi lượt |
| <img src="docs/img/skill-134-1.png" alt="Holy Beam" width="168"> | **Holy Beam** | Active, phép | 75 | Phép sức mạnh 170 hệ Trắng lên một mục tiêu |
| <img src="docs/img/skill-134-2.png" alt="Angel Feather" width="168"> | **Angel Feather** | Support | 70 | Chọn đồng minh trong 2 ô, tác dụng 2 ô quanh đó: giải độc và choáng, giảm 25% sát thương phép trong 3 lượt |
| <img src="docs/img/ultimate-holy.png" alt="Heaven's Gallop" width="144"> | **Heaven's Gallop** | Ultimate | 100% gauge | Phép sức mạnh 215 hệ Trắng; tầm 4, xuyên thẳng 4 ô; đồng minh trong 2 ô hồi 30% HP; đồng minh trong 2 ô giải độc, choáng và suy yếu |

#### Darkness

<img src="docs/img/class-135.png" alt="Darkness" width="96"> <img src="docs/img/class-135-poses.png" alt="Darkness: lấy đà, ra đòn, bước, trúng đòn, gục" width="560">

ID 135 · lên từ **Nightmare** ở cấp **20** · class cuối  
Di chuyển 14 · DEF 120 · HP +20 · MP +10 · mẫu Nightmare

| Hiệu&nbsp;ứng&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; | Skill | Loại | MP | Tác dụng |
|---|---|---|---|---|
| <img src="docs/img/skill-135-0.png" alt="Fear Aura" width="168"> | **Fear Aura** | Nội tại | – | Địch trong 2 ô giảm 10% công |
| <img src="docs/img/skill-135-1.png" alt="Nightmare Pulse" width="168"> | **Nightmare Pulse** | Active, phép | 85 | Phép sức mạnh 185 hệ Đen lên một mục tiêu |
| <img src="docs/img/skill-135-2.png" alt="Eternal Fear" width="168"> | **Eternal Fear** | Support | 80 | Một địch trong 3 ô giảm 25% công và nhận thêm 25% sát thương trong 2 lượt |
| <img src="docs/img/ultimate-dark.png" alt="Endless Midnight" width="144"> | **Endless Midnight** | Ultimate | 100% gauge | Phép sức mạnh 195 hệ Đen; tầm 3, lan 2 ô quanh người dùng; giảm 25% công địch; giảm 15 chính xác; 2 lượt |

#### Ceberus

<img src="docs/img/class-136.png" alt="Ceberus" width="96"> <img src="docs/img/class-136-poses.png" alt="Ceberus: lấy đà, ra đòn, bước, trúng đòn, gục" width="560">

ID 136 · lên từ **Fenrir** ở cấp **20** · class cuối  
Di chuyển 16 · DEF 125 · HP +20 · MP +10 · mẫu Fenrir

| Hiệu&nbsp;ứng&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; | Skill | Loại | MP | Tác dụng |
|---|---|---|---|---|
| <img src="docs/img/skill-136-0.png" alt="Hell Predator" width="168"> | **Hell Predator** | Nội tại | – | +30% sát thương lên địch trúng độc hoặc choáng |
| <img src="docs/img/skill-136-1.png" alt="Triple Fang" width="168"> | **Triple Fang** | Active, vật lý | 55 | 3 lần cắn, mỗi lần 65%, hệ Lửa và Đen |
| <img src="docs/img/ultimate-flame.png" alt="Gate of Hades" width="144"> | **Gate of Hades** | Ultimate | 100% gauge | 240% sát thương vật lý hệ Lửa; tầm 2, lan 1 ô quanh mục tiêu; +30% lên địch dưới 30% HP |

#### King Scorpion

<img src="docs/img/class-137.png" alt="King Scorpion" width="96"> <img src="docs/img/class-137-poses.png" alt="King Scorpion: lấy đà, ra đòn, bước, trúng đòn, gục" width="560">

ID 137 · lên từ **Death Needle** ở cấp **20** · class cuối  
Di chuyển 12 · DEF 145 · HP +20 · MP +0 · mẫu Death Needle

| Hiệu&nbsp;ứng&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; | Skill | Loại | MP | Tác dụng |
|---|---|---|---|---|
| <img src="docs/img/skill-137-0.png" alt="Poison Armor" width="168"> | **Poison Armor** | Nội tại | – | Kẻ đánh kề bên có 35% bị độc 3 lượt |
| <img src="docs/img/skill-137-1.png" alt="Death Sting" width="168"> | **Death Sting** | Active, vật lý | 40 | 160% sát thương, 80% gây độc 3 lượt, độc này trừ thêm 10% HP tối đa mỗi lượt |
| <img src="docs/img/ultimate-thunder.png" alt="Emperor's Sting" width="144"> | **Emperor's Sting** | Ultimate | 100% gauge | 325% sát thương vật lý hệ Lục; tầm 2; 90% độc; +35% lên địch dưới 30% HP; 3 lượt |

#### Carnivore

<img src="docs/img/class-138.png" alt="Carnivore" width="96"> <img src="docs/img/class-138-poses.png" alt="Carnivore: lấy đà, ra đòn, bước, trúng đòn, gục" width="560">

ID 138 · lên từ **Maneater** ở cấp **20** · class cuối  
Di chuyển 14 · DEF 120 · HP +20 · MP +0 · mẫu Maneater

| Hiệu&nbsp;ứng&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; | Skill | Loại | MP | Tác dụng |
|---|---|---|---|---|
| <img src="docs/img/skill-138-0.png" alt="Root Regeneration" width="168"> | **Root Regeneration** | Nội tại | – | Không di chuyển thì hồi 12% HP mỗi lượt |
| <img src="docs/img/skill-138-1.png" alt="Devour" width="168"> | **Devour** | Active, vật lý | 50 | 150% sát thương, hút 50% thành HP |
| <img src="docs/img/ultimate-thunder.png" alt="Devouring Garden" width="144"> | **Devouring Garden** | Ultimate | 100% gauge | 250% sát thương vật lý hệ Lục; tầm 2, lan 1 ô quanh người dùng; 30% độc; hút 40% máu; 2 lượt |

#### Queenbird

<img src="docs/img/class-139.png" alt="Queenbird" width="96"> <img src="docs/img/class-139-poses.png" alt="Queenbird: lấy đà, ra đòn, bước, trúng đòn, gục" width="560">

ID 139 · lên từ **Phoenix** ở cấp **20** · class cuối  
Di chuyển 12 · DEF 125 · HP +20 · MP +20 · mẫu Phoenix

| Hiệu&nbsp;ứng&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; | Skill | Loại | MP | Tác dụng |
|---|---|---|---|---|
| <img src="docs/img/skill-139-0.png" alt="Rebirth" width="168"> | **Rebirth** | Nội tại | – | Hồi sinh với 30% HP, một lần mỗi trận |
| <img src="docs/img/skill-139-1.png" alt="Solar Flare" width="168"> | **Solar Flare** | Active, phép | 110 | Phép sức mạnh 210 hệ Lửa, lan 1 ô quanh mục tiêu |
| <img src="docs/img/skill-139-2.png" alt="Phoenix Blessing" width="168"> | **Phoenix Blessing** | Support | 100 | Chọn đồng minh trong 2 ô, tác dụng 2 ô quanh đó: hồi 20% HP, +20% công trong 2 lượt |
| <img src="docs/img/ultimate-flame.png" alt="Phoenix Nova" width="144"> | **Phoenix Nova** | Ultimate | 100% gauge | Phép sức mạnh 170 hệ Lửa; tầm 4, lan 2 ô quanh mục tiêu; đồng minh trong 2 ô hồi 25% HP |

#### Master Jinn

<img src="docs/img/class-140.png" alt="Master Jinn" width="96"> <img src="docs/img/class-140-poses.png" alt="Master Jinn: lấy đà, ra đòn, bước, trúng đòn, gục" width="560">

ID 140 · lên từ **Djinni, Efreet, Marid, Dao, Shaitan** ở cấp **20** · class cuối  
Di chuyển 12 · DEF 120 · HP +20 · MP +20 · mẫu Djinni

| Hiệu&nbsp;ứng&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; | Skill | Loại | MP | Tác dụng |
|---|---|---|---|---|
| <img src="docs/img/skill-140-0.png" alt="Elemental Mastery" width="168"> | **Elemental Mastery** | Nội tại | – | Giảm 20% MP của skill class |
| <img src="docs/img/skill-140-1.png" alt="Elemental Storm" width="168"> | **Elemental Storm** | Active, phép | 120 | Phép sức mạnh 220, tự chọn hệ có lợi nhất với mục tiêu |
| <img src="docs/img/skill-140-2.png" alt="Elemental Barrier" width="168"> | **Elemental Barrier** | Support | 90 | Chọn đồng minh trong 2 ô, tác dụng 2 ô quanh đó: giảm 30% sát thương phép trong 2 lượt |
| <img src="docs/img/ultimate-star.png" alt="Five Wishes" width="144"> | **Five Wishes** | Ultimate | 100% gauge | Phép sức mạnh 220; tầm 4, lan 1 ô quanh mục tiêu; đốt 30% MP; đồng minh trong 2 ô hồi 10% MP |

#### Orochi

<img src="docs/img/class-141.png" alt="Orochi" width="96"> <img src="docs/img/class-141-poses.png" alt="Orochi: lấy đà, ra đòn, bước, trúng đòn, gục" width="560">

ID 141 · lên từ **Tiamat** ở cấp **20** · class cuối  
Di chuyển 14 · DEF 130 · HP +20 · MP +10 · mẫu Tiamat

| Hiệu&nbsp;ứng&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; | Skill | Loại | MP | Tác dụng |
|---|---|---|---|---|
| <img src="docs/img/skill-141-0.png" alt="Immortal Heads" width="168"> | **Immortal Heads** | Nội tại | – | Hồi 12% HP mỗi lượt |
| <img src="docs/img/skill-141-1.png" alt="Eight Head Assault" width="168"> | **Eight Head Assault** | Active, vật lý | 85 | 135% sát thương lên tối đa 4 địch: mục tiêu chính và địch trong 2 ô quanh mình |
| <img src="docs/img/ultimate-frost.png" alt="Eight Seas Wrath" width="144"> | **Eight Seas Wrath** | Ultimate | 100% gauge | Phép sức mạnh 205 hệ Nước; tầm 3, lan 2 ô quanh người dùng; 30% độc; 2 lượt |

#### Dryst

<img src="docs/img/class-142.png" alt="Dryst" width="96"> <img src="docs/img/class-142-poses.png" alt="Dryst: lấy đà, ra đòn, bước, trúng đòn, gục" width="560">

ID 142 · lên từ **Fairy** ở cấp **20** · class cuối  
Di chuyển 12 · DEF 105 · HP +20 · MP +20 · mẫu Fairy

| Hiệu&nbsp;ứng&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; | Skill | Loại | MP | Tác dụng |
|---|---|---|---|---|
| <img src="docs/img/skill-142-0.png" alt="Fairy Dust" width="168"> | **Fairy Dust** | Nội tại | – | Hồi 8% MP mỗi lượt |
| <img src="docs/img/skill-142-1.png" alt="Nature Explosion" width="168"> | **Nature Explosion** | Active, phép | 80 | Phép sức mạnh 165 hệ Lục, lan 1 ô quanh mục tiêu |
| <img src="docs/img/skill-142-2.png" alt="Fairy Dance" width="168"> | **Fairy Dance** | Support | 75 | Chọn đồng minh trong 2 ô, tác dụng 2 ô quanh đó: +25% AGI, +1 MOVE trong 3 lượt |
| <img src="docs/img/ultimate-thunder.png" alt="Midsummer Night" width="144"> | **Midsummer Night** | Ultimate | 100% gauge | Phép sức mạnh 210 hệ Lục; tầm 4, lan 1 ô quanh mục tiêu; 25% choáng; đồng minh trong 2 ô hồi 20% HP; 1 lượt |

#### Godgriff

<img src="docs/img/class-143.png" alt="Godgriff" width="96"> <img src="docs/img/class-143-poses.png" alt="Godgriff: lấy đà, ra đòn, bước, trúng đòn, gục" width="560">

ID 143 · lên từ **Holy Griffin** ở cấp **20** · class cuối  
Di chuyển 12 · DEF 125 · HP +20 · MP +0 · mẫu Holy Griffin

| Hiệu&nbsp;ứng&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; | Skill | Loại | MP | Tác dụng |
|---|---|---|---|---|
| <img src="docs/img/skill-143-0.png" alt="Divine Protection" width="168"> | **Divine Protection** | Nội tại | – | Giảm 20% mọi sát thương nhận vào |
| <img src="docs/img/skill-143-1.png" alt="Divine Thunder" width="168"> | **Divine Thunder** | Active, phép | 125 | Phép sức mạnh 230 hệ Trắng và Lục lên một mục tiêu |
| <img src="docs/img/skill-143-2.png" alt="Guardian Wings" width="168"> | **Guardian Wings** | Support | 110 | Chọn đồng minh trong 2 ô, tác dụng 2 ô quanh đó: giảm 30% sát thương nhận trong 2 lượt |
| <img src="docs/img/ultimate-holy.png" alt="Divine Tempest" width="144"> | **Divine Tempest** | Ultimate | 100% gauge | Phép sức mạnh 220 hệ Trắng; tầm 4, lan 1 ô quanh mục tiêu; đồng minh trong 2 ô giảm 20% sát thương nhận; đồng minh trong 2 ô giảm 25% sát thương phép nhận; 2 lượt |

#### Darkgriff

<img src="docs/img/class-144.png" alt="Darkgriff" width="96"> <img src="docs/img/class-144-poses.png" alt="Darkgriff: lấy đà, ra đòn, bước, trúng đòn, gục" width="560">

ID 144 · lên từ **Griffin** ở cấp **10** · lên tiếp Devilgriff (cấp 20)  
Di chuyển 12 · DEF 115 · HP +0 · MP +0 · mẫu Griffin

| Hiệu&nbsp;ứng&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; | Skill | Loại | MP | Tác dụng |
|---|---|---|---|---|
| <img src="docs/img/skill-144-0.png" alt="Night Hunter" width="168"> | **Night Hunter** | Nội tại | – | Địch đánh vào mình giảm 20 chính xác, 15% chí mạng (+50% sát thương) |
| <img src="docs/img/skill-144-1.png" alt="Shadow Dive" width="168"> | **Shadow Dive** | Active, vật lý | 45 | 155% sát thương hệ Đen, 40% làm địch giảm 25 chính xác trong 2 lượt |

#### Devilgriff

<img src="docs/img/class-145.png" alt="Devilgriff" width="96"> <img src="docs/img/class-145-poses.png" alt="Devilgriff: lấy đà, ra đòn, bước, trúng đòn, gục" width="560">

ID 145 · lên từ **Darkgriff** ở cấp **20** · class cuối  
Di chuyển 12 · DEF 125 · HP +20 · MP +0 · mẫu Holy Griffin

| Hiệu&nbsp;ứng&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; | Skill | Loại | MP | Tác dụng |
|---|---|---|---|---|
| <img src="docs/img/skill-145-0.png" alt="Demonic Soul" width="168"> | **Demonic Soul** | Nội tại | – | Hạ địch hồi 20% HP và 20% MP |
| <img src="docs/img/skill-145-1.png" alt="Abyss Storm" width="168"> | **Abyss Storm** | Active, phép | 125 | Phép sức mạnh 230 hệ Đen, lan 1 ô quanh mục tiêu |
| <img src="docs/img/skill-145-2.png" alt="Doom Curse" width="168"> | **Doom Curse** | Support | 100 | Một địch trong 3 ô nhận thêm 30% sát thương trong 3 lượt |
| <img src="docs/img/ultimate-dark.png" alt="Abyss of the Sky" width="144"> | **Abyss of the Sky** | Ultimate | 100% gauge | Phép sức mạnh 185 hệ Đen; tầm 4, lan 2 ô quanh mục tiêu; giảm 20% công địch; 2 lượt |

### Nội tại ẩn

Đạt 300 XP ở cả hai class để mở. Mỗi nội tại dùng một ô kế thừa.

| Nội tại | Cặp class | Tác dụng |
|---|---|---|
| **Twilight Soul** | Royal Knight + Dark Knight | Giảm 20% sát thương Trắng và Đen |
| **Blade Saint** | Samurai + Sword Master | 15% cơ hội phản công thêm một lần |
| **Phantom** | Assassin + Rogue | Dưới 50% HP tăng 15% né |
| **Life and Death** | Bishop + Raven | Hồi 10% MP khi đơn vị chết trong 2 ô |
| **Sky Dominator** | Pegasus Knight + Griff Rider | Tăng 1 MOVE khi bay |
| **Arcane Genius** | Rune Caster + Sage | Giảm 15% chi phí MP |
| **Spirit Guardian** | Summoner + Cleric | Quái dưới quyền giảm 10% sát thương |

### Unique và Ultimate của tướng

Mỗi Rune Knight có một Unique (tốn MP) và một Ultimate (tốn 100% Rune Gauge), giữ nguyên khi chuyển class. Sáu vị vua dùng Ultimate từ đầu, tướng khác cần cấp 10. Đòn lan gây 75% sát thương lên mục tiêu phụ. Ultimate không trượt.

261 kỹ năng dùng chung tám kiểu hiệu ứng, nên hình trong bảng là hình của kiểu mà kỹ năng đó dùng.

| Kiểu | Unique | Ultimate |
|---|---|---|
| Holy | <img src="docs/img/unique-holy.png" alt="Holy Unique" width="192"> | <img src="docs/img/ultimate-holy.png" alt="Holy Ultimate" width="384"> |
| Dark | <img src="docs/img/unique-dark.png" alt="Dark Unique" width="192"> | <img src="docs/img/ultimate-dark.png" alt="Dark Ultimate" width="384"> |
| Flame | <img src="docs/img/unique-flame.png" alt="Flame Unique" width="192"> | <img src="docs/img/ultimate-flame.png" alt="Flame Ultimate" width="384"> |
| Frost | <img src="docs/img/unique-frost.png" alt="Frost Unique" width="192"> | <img src="docs/img/ultimate-frost.png" alt="Frost Ultimate" width="384"> |
| Thunder | <img src="docs/img/unique-thunder.png" alt="Thunder Unique" width="192"> | <img src="docs/img/ultimate-thunder.png" alt="Thunder Ultimate" width="384"> |
| Blade | <img src="docs/img/unique-blade.png" alt="Blade Unique" width="192"> | <img src="docs/img/ultimate-blade.png" alt="Blade Ultimate" width="384"> |
| Star | <img src="docs/img/unique-star.png" alt="Star Unique" width="192"> | <img src="docs/img/ultimate-star.png" alt="Star Ultimate" width="384"> |
| Life | <img src="docs/img/unique-life.png" alt="Life Unique" width="192"> | <img src="docs/img/ultimate-life.png" alt="Life Ultimate" width="384"> |

<details>
<summary><b>Sáu vị vua</b></summary>

| Tướng | Hiệu&nbsp;ứng | Kỹ năng | MP | Tác dụng |
|---|---|---|---|---|
| **Lance** | <img src="docs/img/unique-holy-icon.png" alt="Holy" width="64"> | Unique: **Royal Vow** | 40 | 150% sát thương vật lý hệ Trắng; tầm 2; đồng minh trong 2 ô giảm 10% sát thương nhận; 2 lượt |
|  | <img src="docs/img/ultimate-holy-icon.png" alt="Holy" width="64"> | Ultimate: **Excalibur Dawn** | – | 250% sát thương vật lý hệ Trắng; tầm 3, lan 1 ô quanh mục tiêu; đồng minh trong 2 ô tăng 15% công; đồng minh trong 2 ô hồi 20% HP; 2 lượt |
| **Lyonesse** | <img src="docs/img/unique-life-icon.png" alt="Life" width="64"> | Unique: **Queen's Grace** | 75 | Hỗ trợ đồng minh; tầm 3, lan 2 ô quanh mục tiêu; giảm 15% sát thương phép nhận; hồi 25% HP; giải độc, choáng và suy yếu; 2 lượt |
|  | <img src="docs/img/ultimate-holy-icon.png" alt="Holy" width="64"> | Ultimate: **Leonia Benediction** | – | Phép sức mạnh 190 hệ Trắng; tầm 4, lan 2 ô quanh mục tiêu; đồng minh trong 2 ô hồi 30% HP; đồng minh trong 2 ô giải độc, choáng và suy yếu |
| **Vaynard** | <img src="docs/img/unique-frost-icon.png" alt="Frost" width="64"> | Unique: **White Wolf Fang** | 45 | 155% sát thương vật lý hệ Nước; tầm 2; chí mạng +20% |
|  | <img src="docs/img/ultimate-frost-icon.png" alt="Frost" width="64"> | Ultimate: **Fenrir Blizzard** | – | 255% sát thương vật lý hệ Nước; tầm 3, lan 1 ô quanh mục tiêu; 25% choáng; địch nhận thêm 20% sát thương; 2 lượt |
| **Cai** | <img src="docs/img/unique-frost-icon.png" alt="Frost" width="64"> | Unique: **Rune Cascade** | 95 | Phép sức mạnh 165 hệ Nước; tầm 3, lan 1 ô quanh mục tiêu |
|  | <img src="docs/img/ultimate-frost-icon.png" alt="Frost" width="64"> | Ultimate: **Grand Rune Tempest** | – | Phép sức mạnh 210 hệ Nước; tầm 5, lan 2 ô quanh mục tiêu; đốt 20% MP |
| **Zemeckis** | <img src="docs/img/unique-dark-icon.png" alt="Dark" width="64"> | Unique: **Imperial Edict** | 45 | 150% sát thương vật lý hệ Đen; tầm 2; giảm 20% công địch; 2 lượt |
|  | <img src="docs/img/ultimate-dark-icon.png" alt="Dark" width="64"> | Ultimate: **Emperor's Judgment** | – | 260% sát thương vật lý hệ Đen; tầm 3, lan 1 ô quanh mục tiêu; giảm 25% công địch; chí mạng +25%; 3 lượt |
| **Dryst** | <img src="docs/img/unique-flame-icon.png" alt="Flame" width="64"> | Unique: **Jester's Gambit** | 45 | 145% sát thương vật lý hệ Lửa; tầm 2; chí mạng +35% |
|  | <img src="docs/img/ultimate-flame-icon.png" alt="Flame" width="64"> | Ultimate: **Carnival of Madness** | – | 225% sát thương vật lý hệ Lửa; tầm 2, lan 2 ô quanh người dùng; 45% độc; giảm 20 chính xác; 2 lượt |

</details>

<details>
<summary><b>Tướng 6–23: Cador đến Paradoll</b></summary>

| Tướng | Hiệu&nbsp;ứng | Kỹ năng | MP | Tác dụng |
|---|---|---|---|---|
| **Cador** | <img src="docs/img/unique-dark-icon.png" alt="Dark" width="64"> | Unique: **Black Knight's Oath** | 50 | 160% sát thương vật lý hệ Đen; tầm 2; hút 20% máu |
|  | <img src="docs/img/ultimate-dark-icon.png" alt="Dark" width="64"> | Ultimate: **Requiem of Almekia** | – | 320% sát thương vật lý hệ Đen; tầm 3; hút 40% máu; +30% lên địch dưới 30% HP |
| **Bulnoil** | <img src="docs/img/unique-dark-icon.png" alt="Dark" width="64"> | Unique: **Chaos Whisper** | 55 | Phép sức mạnh 170 hệ Đen; tầm 3; đốt 20% MP |
|  | <img src="docs/img/ultimate-dark-icon.png" alt="Dark" width="64"> | Ultimate: **Genesis of Chaos** | – | Phép sức mạnh 175 hệ Đen; tầm 4, lan 2 ô quanh mục tiêu; đốt 30% MP |
| **Merriot** | <img src="docs/img/unique-thunder-icon.png" alt="Thunder" width="64"> | Unique: **Wind Arrow** | 40 | 135% sát thương vật lý hệ Lục; tầm 4; giảm 15 chính xác; 2 lượt |
|  | <img src="docs/img/ultimate-thunder-icon.png" alt="Thunder" width="64"> | Ultimate: **Gale of Freedom** | – | 215% sát thương vật lý hệ Lục; tầm 5, lan 1 ô quanh mục tiêu; đồng minh trong 2 ô tăng 15% AGI; đồng minh trong 2 ô +1 MOVE; 2 lượt |
| **Iria** | <img src="docs/img/unique-blade-icon.png" alt="Blade" width="64"> | Unique: **Clockwork Lance** | 45 | 150% sát thương vật lý; tầm 2; xuyên 40% DEF |
|  | <img src="docs/img/ultimate-blade-icon.png" alt="Blade" width="64"> | Ultimate: **Overdrive Protocol** | – | 245% sát thương vật lý; tầm 3, xuyên thẳng 3 ô; xuyên 60% DEF; không bị phản công |
| **Gereint** | <img src="docs/img/unique-blade-icon.png" alt="Blade" width="64"> | Unique: **Mountain Cleaver** | 45 | 160% sát thương vật lý; tầm 1; địch nhận thêm 20% sát thương; 2 lượt |
|  | <img src="docs/img/ultimate-frost-icon.png" alt="Frost" width="64"> | Ultimate: **Avalanche Blade** | – | 245% sát thương vật lý hệ Nước; tầm 2, lan 1 ô quanh người dùng; 20% choáng; địch nhận thêm 25% sát thương; 2 lượt |
| **Meleagant** | <img src="docs/img/unique-dark-icon.png" alt="Dark" width="64"> | Unique: **Traitor's Edge** | 40 | 155% sát thương vật lý hệ Đen; tầm 1; +25% lên địch dưới 30% HP |
|  | <img src="docs/img/ultimate-dark-icon.png" alt="Dark" width="64"> | Ultimate: **Night of Betrayal** | – | 330% sát thương vật lý hệ Đen; tầm 2; +45% lên địch dưới 30% HP; không bị phản công |
| **Kiloph** | <img src="docs/img/unique-blade-icon.png" alt="Blade" width="64"> | Unique: **Reckless Charge** | 50 | 165% sát thương vật lý; tầm 2; chí mạng +15% |
|  | <img src="docs/img/ultimate-blade-icon.png" alt="Blade" width="64"> | Ultimate: **Unbroken Rampage** | – | 260% sát thương vật lý; tầm 2, lan 1 ô quanh người dùng; chí mạng +30% |
| **Guinglain** | <img src="docs/img/unique-life-icon.png" alt="Life" width="64"> | Unique: **Shield of Almekia** | 30 | Hỗ trợ đồng minh; tầm 2, lan 1 ô quanh mục tiêu; giảm 25% sát thương nhận; giảm 10% sát thương phép nhận; 2 lượt |
|  | <img src="docs/img/ultimate-holy-icon.png" alt="Holy" width="64"> | Ultimate: **Aegis Breaker** | – | 325% sát thương vật lý hệ Trắng; tầm 2; địch nhận thêm 30% sát thương; đồng minh trong 2 ô giảm 20% sát thương nhận; 3 lượt |
| **Dinadan** | <img src="docs/img/unique-blade-icon.png" alt="Blade" width="64"> | Unique: **Swallow Reversal** | 40 | 140% sát thương vật lý; tầm 1; chí mạng +30%; không bị phản công |
|  | <img src="docs/img/ultimate-blade-icon.png" alt="Blade" width="64"> | Ultimate: **Hundred Blade Moon** | – | 330% sát thương vật lý; tầm 2; chí mạng +45%; không bị phản công |
| **Esmeree** | <img src="docs/img/unique-life-icon.png" alt="Life" width="64"> | Unique: **Hymn of Dawn** | 60 | Hỗ trợ đồng minh; tầm 3, lan 1 ô quanh mục tiêu; hồi 30% HP; hồi 8% MP |
|  | <img src="docs/img/ultimate-life-icon.png" alt="Life" width="64"> | Ultimate: **Celestial Choir** | – | Hỗ trợ đồng minh; tầm 4, lan 3 ô quanh mục tiêu; giảm 20% sát thương phép nhận; hồi 45% HP; hồi 15% MP; giải độc, choáng và suy yếu; 3 lượt |
| **Millet** | <img src="docs/img/unique-dark-icon.png" alt="Dark" width="64"> | Unique: **Vixen's Lure** | 30 | Làm suy yếu địch; tầm 3; giảm 20% công địch; giảm 20 chính xác; 2 lượt |
|  | <img src="docs/img/ultimate-flame-icon.png" alt="Flame" width="64"> | Ultimate: **Crimson Masquerade** | – | Phép sức mạnh 220 hệ Lửa; tầm 4, lan 1 ô quanh mục tiêu; giảm 25% công địch; giảm 20 chính xác; 2 lượt |
| **Layoneil** | <img src="docs/img/unique-blade-icon.png" alt="Blade" width="64"> | Unique: **Silent Iai** | 40 | 150% sát thương vật lý; tầm 1; chí mạng +25% |
|  | <img src="docs/img/ultimate-blade-icon.png" alt="Blade" width="64"> | Ultimate: **Nameless Draw** | – | 330% sát thương vật lý; tầm 2; chí mạng +40%; xuyên 40% DEF |
| **Millia** | <img src="docs/img/unique-dark-icon.png" alt="Dark" width="64"> | Unique: **Petal Charm** | 15 | Làm suy yếu địch; tầm 3, lan 1 ô quanh mục tiêu; giảm 15% công địch; 2 lượt |
|  | <img src="docs/img/ultimate-thunder-icon.png" alt="Thunder" width="64"> | Ultimate: **Garden of Dreams** | – | Phép sức mạnh 215 hệ Lục; tầm 4, lan 1 ô quanh mục tiêu; 35% choáng; 1 lượt |
| **Halley** | <img src="docs/img/unique-holy-icon.png" alt="Holy" width="64"> | Unique: **Skylance Dive** | 40 | 150% sát thương vật lý hệ Trắng; tầm 3 |
|  | <img src="docs/img/ultimate-holy-icon.png" alt="Holy" width="64"> | Ultimate: **Valkyrie's Descent** | – | 225% sát thương vật lý hệ Trắng; tầm 4, lan 1 ô quanh mục tiêu; đồng minh trong 2 ô tăng 15% công; 2 lượt |
| **Coel** | <img src="docs/img/unique-holy-icon.png" alt="Holy" width="64"> | Unique: **Severe Sermon** | 50 | Phép sức mạnh 160 hệ Trắng; tầm 3; giảm 15% công địch; 2 lượt |
|  | <img src="docs/img/ultimate-holy-icon.png" alt="Holy" width="64"> | Ultimate: **Verdict of Heaven** | – | Phép sức mạnh 215 hệ Trắng; tầm 4, lan 1 ô quanh mục tiêu; 30% choáng; 1 lượt |
| **Yvain** | <img src="docs/img/unique-blade-icon.png" alt="Blade" width="64"> | Unique: **Lion's Courage** | 35 | 145% sát thương vật lý; tầm 1; đồng minh trong 2 ô tăng 10% công; 2 lượt |
|  | <img src="docs/img/ultimate-flame-icon.png" alt="Flame" width="64"> | Ultimate: **Knight of the Lion** | – | 230% sát thương vật lý hệ Lửa; tầm 2, lan 1 ô quanh mục tiêu; đồng minh trong 2 ô tăng 20% công; 3 lượt |
| **Roecod** | <img src="docs/img/unique-blade-icon.png" alt="Blade" width="64"> | Unique: **Shield Bash** | 40 | 135% sát thương vật lý; tầm 1; 30% choáng; 1 lượt |
|  | <img src="docs/img/ultimate-blade-icon.png" alt="Blade" width="64"> | Ultimate: **Fortress Crash** | – | 235% sát thương vật lý; tầm 1, lan 1 ô quanh người dùng; 40% choáng; đồng minh trong 2 ô giảm 15% sát thương nhận; 2 lượt |
| **Paradoll** | <img src="docs/img/unique-life-icon.png" alt="Life" width="64"> | Unique: **Quiet Prayer** | 40 | Hỗ trợ đồng minh; tầm 3; hồi 35% HP; giải độc, choáng và suy yếu |
|  | <img src="docs/img/ultimate-life-icon.png" alt="Life" width="64"> | Ultimate: **Sanctuary Bell** | – | Hỗ trợ đồng minh; tầm 3, lan 2 ô quanh mục tiêu; giảm 20% sát thương nhận; hồi 50% HP; giải độc, choáng và suy yếu; 2 lượt |

</details>

<details>
<summary><b>Tướng 24–41: Mira đến Janfadar</b></summary>

| Tướng | Hiệu&nbsp;ứng | Kỹ năng | MP | Tác dụng |
|---|---|---|---|---|
| **Mira** | <img src="docs/img/unique-blade-icon.png" alt="Blade" width="64"> | Unique: **Swift Thrust** | 35 | 140% sát thương vật lý; tầm 2; không bị phản công |
|  | <img src="docs/img/ultimate-thunder-icon.png" alt="Thunder" width="64"> | Ultimate: **Falcon Spiral** | – | 260% sát thương vật lý hệ Lục; tầm 3, xuyên thẳng 3 ô; đồng minh trong 2 ô tăng 20% AGI; 2 lượt |
| **Asmit** | <img src="docs/img/unique-life-icon.png" alt="Life" width="64"> | Unique: **Blessed Armor** | 30 | Hỗ trợ đồng minh; tầm 3; giảm 30% sát thương nhận; giảm 20% sát thương phép nhận; 3 lượt |
|  | <img src="docs/img/ultimate-holy-icon.png" alt="Holy" width="64"> | Ultimate: **Pillar of Faith** | – | Phép sức mạnh 210 hệ Trắng; tầm 3, lan 1 ô quanh mục tiêu; đồng minh trong 2 ô giảm 25% sát thương nhận; đồng minh trong 2 ô giảm 25% sát thương phép nhận; 2 lượt |
| **Isfas** | <img src="docs/img/unique-holy-icon.png" alt="Holy" width="64"> | Unique: **Iron Meditation** | 40 | 145% sát thương vật lý hệ Trắng; tầm 1; đồng minh trong 2 ô giảm 15% sát thương nhận; 2 lượt |
|  | <img src="docs/img/ultimate-holy-icon.png" alt="Holy" width="64"> | Ultimate: **Diamond Mandala** | – | 240% sát thương vật lý hệ Trắng; tầm 2, lan 1 ô quanh người dùng; đồng minh trong 2 ô giảm 25% sát thương nhận; đồng minh trong 2 ô giảm 20% sát thương phép nhận; 2 lượt |
| **Raizen** | <img src="docs/img/unique-blade-icon.png" alt="Blade" width="64"> | Unique: **Tiger Palm** | 45 | 150% sát thương vật lý; tầm 1; 20% choáng; 1 lượt |
|  | <img src="docs/img/ultimate-flame-icon.png" alt="Flame" width="64"> | Ultimate: **Raging Tiger Dance** | – | 250% sát thương vật lý hệ Lửa; tầm 2, lan 1 ô quanh người dùng; 30% choáng; 1 lượt |
| **Liguel** | <img src="docs/img/unique-blade-icon.png" alt="Blade" width="64"> | Unique: **Pathfinder Shot** | 35 | 130% sát thương vật lý; tầm 4; địch nhận thêm 15% sát thương; 2 lượt |
|  | <img src="docs/img/ultimate-blade-icon.png" alt="Blade" width="64"> | Ultimate: **Eagle Eye Volley** | – | 225% sát thương vật lý; tầm 5, lan 1 ô quanh mục tiêu; địch nhận thêm 20% sát thương; 2 lượt |
| **Esclados** | <img src="docs/img/unique-blade-icon.png" alt="Blade" width="64"> | Unique: **Shogun's Resolve** | 45 | 160% sát thương vật lý; tầm 1; +20% lên địch dưới 30% HP |
|  | <img src="docs/img/ultimate-flame-icon.png" alt="Flame" width="64"> | Ultimate: **Thousand Autumns** | – | 260% sát thương vật lý hệ Lửa; tầm 2, lan 1 ô quanh người dùng; +30% lên địch dưới 30% HP |
| **Langueborg** | <img src="docs/img/unique-blade-icon.png" alt="Blade" width="64"> | Unique: **Line Breaker** | 55 | 145% sát thương vật lý; tầm 2, xuyên thẳng 2 ô |
|  | <img src="docs/img/ultimate-thunder-icon.png" alt="Thunder" width="64"> | Ultimate: **Cavalry Thunder** | – | 250% sát thương vật lý hệ Lục; tầm 3, xuyên thẳng 3 ô; 25% choáng; 1 lượt |
| **Castor** | <img src="docs/img/unique-blade-icon.png" alt="Blade" width="64"> | Unique: **Stubborn Strike** | 40 | 155% sát thương vật lý; tầm 1; hút 15% máu |
|  | <img src="docs/img/ultimate-blade-icon.png" alt="Blade" width="64"> | Ultimate: **Never Yield** | – | 330% sát thương vật lý; tầm 2; hút 35% máu; đồng minh trong 2 ô giảm 15% sát thương nhận; 2 lượt |
| **Miguel** | <img src="docs/img/unique-blade-icon.png" alt="Blade" width="64"> | Unique: **Guardian's Cut** | 35 | 140% sát thương vật lý; tầm 1; đồng minh trong 2 ô giảm 15% sát thương nhận; 2 lượt |
|  | <img src="docs/img/ultimate-holy-icon.png" alt="Holy" width="64"> | Ultimate: **Oath of the Wall** | – | 325% sát thương vật lý hệ Trắng; tầm 2; đồng minh trong 2 ô giảm 30% sát thương nhận; đồng minh trong 2 ô giảm 15% sát thương phép nhận; 3 lượt |
| **Dogal** | <img src="docs/img/unique-blade-icon.png" alt="Blade" width="64"> | Unique: **Boulder Toss** | 35 | 145% sát thương vật lý; tầm 3 |
|  | <img src="docs/img/ultimate-thunder-icon.png" alt="Thunder" width="64"> | Ultimate: **Earthquake Fist** | – | 200% sát thương vật lý hệ Lục; tầm 2, lan 2 ô quanh người dùng; 20% choáng; 1 lượt |
| **Victoria** | <img src="docs/img/unique-dark-icon.png" alt="Dark" width="64"> | Unique: **Mirage Kiss** | 20 | Làm suy yếu địch; tầm 3; giảm 30 chính xác; 2 lượt |
|  | <img src="docs/img/ultimate-dark-icon.png" alt="Dark" width="64"> | Ultimate: **Mirage Labyrinth** | – | Phép sức mạnh 225 hệ Đen; tầm 4, lan 1 ô quanh mục tiêu; giảm 30 chính xác; 3 lượt |
| **Glauze** | <img src="docs/img/unique-blade-icon.png" alt="Blade" width="64"> | Unique: **Loyal Blade** | 35 | 145% sát thương vật lý; tầm 1; đồng minh trong 2 ô giảm 20% sát thương phép nhận; 2 lượt |
|  | <img src="docs/img/ultimate-holy-icon.png" alt="Holy" width="64"> | Ultimate: **Silver Crest Charge** | – | 260% sát thương vật lý hệ Trắng; tầm 3, xuyên thẳng 3 ô; chí mạng +20% |
| **Loufal** | <img src="docs/img/unique-blade-icon.png" alt="Blade" width="64"> | Unique: **Youthful Spirit** | 35 | 140% sát thương vật lý; tầm 1; đồng minh trong 2 ô tăng 12% công; 2 lượt |
|  | <img src="docs/img/ultimate-holy-icon.png" alt="Holy" width="64"> | Ultimate: **Rising Star Slash** | – | 330% sát thương vật lý hệ Trắng; tầm 2; chí mạng +20%; đồng minh trong 2 ô tăng 25% công; 2 lượt |
| **Schutleis** | <img src="docs/img/unique-blade-icon.png" alt="Blade" width="64"> | Unique: **Watchman's Lance** | 35 | 140% sát thương vật lý; tầm 2; giảm 15% công địch; 2 lượt |
|  | <img src="docs/img/ultimate-blade-icon.png" alt="Blade" width="64"> | Ultimate: **Gatekeeper's Wrath** | – | 230% sát thương vật lý; tầm 3, lan 1 ô quanh mục tiêu; giảm 25% công địch; 2 lượt |
| **Carlota** | <img src="docs/img/unique-life-icon.png" alt="Life" width="64"> | Unique: **Butterfly Waltz** | 20 | Hỗ trợ đồng minh; tầm 3, lan 1 ô quanh mục tiêu; tăng 15% AGI; +1 MOVE; 2 lượt |
|  | <img src="docs/img/ultimate-thunder-icon.png" alt="Thunder" width="64"> | Ultimate: **Papillon Storm** | – | Phép sức mạnh 225 hệ Lục; tầm 4, lan 1 ô quanh mục tiêu; giảm 25 chính xác; 2 lượt |
| **Luintail** | <img src="docs/img/unique-blade-icon.png" alt="Blade" width="64"> | Unique: **Blood Axe** | 45 | 165% sát thương vật lý; tầm 1; hút 15% máu |
|  | <img src="docs/img/ultimate-flame-icon.png" alt="Flame" width="64"> | Ultimate: **Crimson Harvest** | – | 260% sát thương vật lý hệ Lửa; tầm 2, lan 1 ô quanh người dùng; hút 25% máu |
| **Lecarra** | <img src="docs/img/unique-star-icon.png" alt="Star" width="64"> | Unique: **Star Reading** | 50 | Phép sức mạnh 160; tầm 3; giảm 15 chính xác; 2 lượt |
|  | <img src="docs/img/ultimate-star-icon.png" alt="Star" width="64"> | Ultimate: **Astral Convergence** | – | Phép sức mạnh 215; tầm 5, lan 1 ô quanh mục tiêu; đồng minh trong 2 ô hồi 15% MP |
| **Janfadar** | <img src="docs/img/unique-dark-icon.png" alt="Dark" width="64"> | Unique: **Ancient Curse** | 30 | Làm suy yếu địch; tầm 3; giảm 20% công địch; địch nhận thêm 20% sát thương; 2 lượt |
|  | <img src="docs/img/ultimate-thunder-icon.png" alt="Thunder" width="64"> | Ultimate: **Rite of the Old Wood** | – | Phép sức mạnh 225 hệ Lục; tầm 4, lan 1 ô quanh mục tiêu; địch nhận thêm 30% sát thương; 3 lượt |

</details>

<details>
<summary><b>Tướng 42–59: Batercus đến Palomides</b></summary>

| Tướng | Hiệu&nbsp;ứng | Kỹ năng | MP | Tác dụng |
|---|---|---|---|---|
| **Batercus** | <img src="docs/img/unique-blade-icon.png" alt="Blade" width="64"> | Unique: **Grapple Slam** | 45 | 145% sát thương vật lý; tầm 1; 25% choáng; 1 lượt |
|  | <img src="docs/img/ultimate-blade-icon.png" alt="Blade" width="64"> | Ultimate: **Meteor Suplex** | – | 305% sát thương vật lý; tầm 1; 60% choáng; xuyên 40% DEF; 1 lượt |
| **Soleil** | <img src="docs/img/unique-life-icon.png" alt="Life" width="64"> | Unique: **Sun's Mercy** | 55 | Hỗ trợ đồng minh; tầm 3, lan 1 ô quanh mục tiêu; tăng 10% công; hồi 30% HP; 2 lượt |
|  | <img src="docs/img/ultimate-flame-icon.png" alt="Flame" width="64"> | Ultimate: **Solar Crown** | – | Phép sức mạnh 205 hệ Lửa; tầm 4, lan 1 ô quanh mục tiêu; đồng minh trong 2 ô hồi 30% HP |
| **Ranguinus** | <img src="docs/img/unique-star-icon.png" alt="Star" width="64"> | Unique: **Prism Bolt** | 50 | Phép sức mạnh 165; tầm 3; đốt 15% MP |
|  | <img src="docs/img/ultimate-star-icon.png" alt="Star" width="64"> | Ultimate: **Spectrum Collapse** | – | Phép sức mạnh 225; tầm 4, lan 1 ô quanh mục tiêu; đốt 35% MP |
| **Daffy** | <img src="docs/img/unique-blade-icon.png" alt="Blade" width="64"> | Unique: **Flash Cut** | 35 | 150% sát thương vật lý; tầm 1; đồng minh trong 2 ô tăng 15% AGI; 2 lượt |
|  | <img src="docs/img/ultimate-thunder-icon.png" alt="Thunder" width="64"> | Ultimate: **Lightning Iai** | – | 330% sát thương vật lý hệ Lục; tầm 3; chí mạng +35%; không bị phản công |
| **Klauques** | <img src="docs/img/unique-life-icon.png" alt="Life" width="64"> | Unique: **Humble Offering** | 35 | Hỗ trợ đồng minh; tầm 3; hồi 30% HP; hồi 5% MP |
|  | <img src="docs/img/ultimate-life-icon.png" alt="Life" width="64"> | Ultimate: **Miracle of Patience** | – | Hỗ trợ đồng minh; tầm 3, lan 2 ô quanh mục tiêu; hồi 55% HP; hồi 10% MP; giải độc, choáng và suy yếu |
| **Cathleen** | <img src="docs/img/unique-life-icon.png" alt="Life" width="64"> | Unique: **Song of Rest** | 45 | Hỗ trợ đồng minh; tầm 3, lan 1 ô quanh mục tiêu; hồi 25% HP; giải độc, choáng và suy yếu |
|  | <img src="docs/img/ultimate-holy-icon.png" alt="Holy" width="64"> | Ultimate: **Lullaby of Stars** | – | Phép sức mạnh 215 hệ Trắng; tầm 4, lan 1 ô quanh mục tiêu; 35% choáng; 1 lượt |
| **Charlene** | <img src="docs/img/unique-blade-icon.png" alt="Blade" width="64"> | Unique: **Rose Lance** | 40 | 145% sát thương vật lý; tầm 2; chí mạng +20% |
|  | <img src="docs/img/ultimate-flame-icon.png" alt="Flame" width="64"> | Ultimate: **Rose Tempest** | – | 230% sát thương vật lý hệ Lửa; tầm 3, lan 1 ô quanh mục tiêu; chí mạng +25% |
| **Noie** | <img src="docs/img/unique-life-icon.png" alt="Life" width="64"> | Unique: **Gentle Light** | 40 | Hỗ trợ đồng minh; tầm 3; hồi 40% HP |
|  | <img src="docs/img/ultimate-life-icon.png" alt="Life" width="64"> | Ultimate: **Angel's Embrace** | – | Hỗ trợ đồng minh; tầm 3, lan 2 ô quanh mục tiêu; giảm 25% sát thương phép nhận; hồi 60% HP; giải độc, choáng và suy yếu; 2 lượt |
| **Bilcock** | <img src="docs/img/unique-life-icon.png" alt="Life" width="64"> | Unique: **Wandering Psalm** | 15 | Hỗ trợ đồng minh; tầm 3, lan 1 ô quanh mục tiêu; giảm 25% sát thương phép nhận; 2 lượt |
|  | <img src="docs/img/ultimate-holy-icon.png" alt="Holy" width="64"> | Ultimate: **Pilgrim's Revelation** | – | Phép sức mạnh 230 hệ Trắng; tầm 3, lan 1 ô quanh mục tiêu; đốt 25% MP |
| **Fiel** | <img src="docs/img/unique-blade-icon.png" alt="Blade" width="64"> | Unique: **Heavy Rampart** | 45 | 150% sát thương vật lý; tầm 1; đồng minh trong 2 ô giảm 20% sát thương nhận; 2 lượt |
|  | <img src="docs/img/ultimate-blade-icon.png" alt="Blade" width="64"> | Ultimate: **Iron Citadel** | – | 250% sát thương vật lý; tầm 1, lan 1 ô quanh người dùng; đồng minh trong 2 ô giảm 35% sát thương nhận; 3 lượt |
| **Lucia** | <img src="docs/img/unique-blade-icon.png" alt="Blade" width="64"> | Unique: **Twin Arrows** | 45 | 145% sát thương vật lý; tầm 4; chí mạng +15% |
|  | <img src="docs/img/ultimate-holy-icon.png" alt="Holy" width="64"> | Ultimate: **Rain of Silver** | – | 225% sát thương vật lý hệ Trắng; tầm 5, lan 1 ô quanh mục tiêu; chí mạng +20% |
| **Brusom** | <img src="docs/img/unique-blade-icon.png" alt="Blade" width="64"> | Unique: **Wild Katana** | 40 | 155% sát thương vật lý; tầm 1; chí mạng +20% |
|  | <img src="docs/img/ultimate-dark-icon.png" alt="Dark" width="64"> | Ultimate: **Berserk Moonlight** | – | 330% sát thương vật lý hệ Đen; tầm 2; hút 20% máu; chí mạng +40% |
| **Bagdemagus** | <img src="docs/img/unique-blade-icon.png" alt="Blade" width="64"> | Unique: **Skull Crusher** | 45 | 165% sát thương vật lý; tầm 1; địch nhận thêm 15% sát thương; 2 lượt |
|  | <img src="docs/img/ultimate-blade-icon.png" alt="Blade" width="64"> | Ultimate: **Ruin of Giants** | – | 320% sát thương vật lý; tầm 1; 30% choáng; địch nhận thêm 40% sát thương; 2 lượt |
| **Georg** | <img src="docs/img/unique-life-icon.png" alt="Life" width="64"> | Unique: **Village Prayer** | 45 | Hỗ trợ đồng minh; tầm 2, lan 1 ô quanh mục tiêu; giảm 10% sát thương nhận; hồi 25% HP; 2 lượt |
|  | <img src="docs/img/ultimate-life-icon.png" alt="Life" width="64"> | Ultimate: **Harvest Blessing** | – | Hỗ trợ đồng minh; tầm 3, lan 2 ô quanh mục tiêu; tăng 15% công; giảm 15% sát thương nhận; hồi 45% HP; 3 lượt |
| **Yura** | <img src="docs/img/unique-life-icon.png" alt="Life" width="64"> | Unique: **Snow Bell** | 35 | Hỗ trợ đồng minh; tầm 3; giảm 20% sát thương phép nhận; hồi 30% HP; 2 lượt |
|  | <img src="docs/img/ultimate-frost-icon.png" alt="Frost" width="64"> | Ultimate: **Silent Snowfall** | – | Phép sức mạnh 225 hệ Nước; tầm 4, lan 1 ô quanh mục tiêu; giảm 20% công địch; 2 lượt |
| **Morholt** | <img src="docs/img/unique-thunder-icon.png" alt="Thunder" width="64"> | Unique: **Grave Moss** | 55 | Phép sức mạnh 160 hệ Lục; tầm 3; 40% độc; 2 lượt |
|  | <img src="docs/img/ultimate-dark-icon.png" alt="Dark" width="64"> | Ultimate: **Forest of Bones** | – | Phép sức mạnh 220 hệ Đen; tầm 4, lan 1 ô quanh mục tiêu; 60% độc; 3 lượt |
| **Paternus** | <img src="docs/img/unique-holy-icon.png" alt="Holy" width="64"> | Unique: **High Mass** | 55 | Phép sức mạnh 165 hệ Trắng; tầm 3; đồng minh trong 2 ô hồi 10% HP |
|  | <img src="docs/img/ultimate-holy-icon.png" alt="Holy" width="64"> | Ultimate: **Final Absolution** | – | Phép sức mạnh 205 hệ Trắng; tầm 4, lan 1 ô quanh mục tiêu; đồng minh trong 2 ô hồi 25% HP; đồng minh trong 2 ô giải độc, choáng và suy yếu |
| **Palomides** | <img src="docs/img/unique-dark-icon.png" alt="Dark" width="64"> | Unique: **Savage Roar** | 20 | Làm suy yếu địch; tầm 2, lan 1 ô quanh mục tiêu; giảm 20% công địch; 2 lượt |
|  | <img src="docs/img/ultimate-blade-icon.png" alt="Blade" width="64"> | Ultimate: **Beast King's Fury** | – | 250% sát thương vật lý; tầm 2, lan 1 ô quanh người dùng; giảm 25% công địch; chí mạng +20%; 2 lượt |

</details>

<details>
<summary><b>Tướng 60–77: Shast đến Eloute</b></summary>

| Tướng | Hiệu&nbsp;ứng | Kỹ năng | MP | Tác dụng |
|---|---|---|---|---|
| **Shast** | <img src="docs/img/unique-blade-icon.png" alt="Blade" width="64"> | Unique: **Rising Knee** | 35 | 145% sát thương vật lý; tầm 1; không bị phản công |
|  | <img src="docs/img/ultimate-flame-icon.png" alt="Flame" width="64"> | Ultimate: **Dragon Gate Throw** | – | 315% sát thương vật lý hệ Lửa; tầm 1; 45% choáng; chí mạng +25%; 1 lượt |
| **BeauArte** | <img src="docs/img/unique-holy-icon.png" alt="Holy" width="64"> | Unique: **Fair Judgment** | 50 | Phép sức mạnh 155 hệ Trắng; tầm 3; địch nhận thêm 15% sát thương; 2 lượt |
|  | <img src="docs/img/ultimate-holy-icon.png" alt="Holy" width="64"> | Ultimate: **Scales of Truth** | – | Phép sức mạnh 320 hệ Trắng; tầm 4; địch nhận thêm 30% sát thương; xóa buff; 3 lượt |
| **Ulster** | <img src="docs/img/unique-holy-icon.png" alt="Holy" width="64"> | Unique: **Penitent Hammer** | 45 | Phép sức mạnh 150 hệ Trắng; tầm 2; 20% choáng; 1 lượt |
|  | <img src="docs/img/ultimate-holy-icon.png" alt="Holy" width="64"> | Ultimate: **Hammer of Saints** | – | Phép sức mạnh 190 hệ Trắng; tầm 3, lan 2 ô quanh người dùng; 25% choáng; 1 lượt |
| **Camden** | <img src="docs/img/unique-life-icon.png" alt="Life" width="64"> | Unique: **Oak Ward** | 30 | Hỗ trợ đồng minh; tầm 3; giảm 25% sát thương nhận; hồi 15% HP; 2 lượt |
|  | <img src="docs/img/ultimate-life-icon.png" alt="Life" width="64"> | Ultimate: **Heart of the Forest** | – | Hỗ trợ đồng minh; tầm 3, lan 2 ô quanh mục tiêu; giảm 30% sát thương nhận; hồi 40% HP; giải độc, choáng và suy yếu; 3 lượt |
| **Cortina** | <img src="docs/img/unique-life-icon.png" alt="Life" width="64"> | Unique: **Lucky Charm** | 20 | Hỗ trợ đồng minh; tầm 3; tăng 20% AGI; hồi 15% HP; 2 lượt |
|  | <img src="docs/img/ultimate-star-icon.png" alt="Star" width="64"> | Ultimate: **Wheel of Fortune** | – | Phép sức mạnh 220; tầm 4, lan 1 ô quanh mục tiêu; chí mạng +40% |
| **Shiraha** | <img src="docs/img/unique-dark-icon.png" alt="Dark" width="64"> | Unique: **Shadow Stitch** | 45 | 140% sát thương vật lý hệ Đen; tầm 2; 25% choáng; 1 lượt |
|  | <img src="docs/img/ultimate-dark-icon.png" alt="Dark" width="64"> | Ultimate: **Thousand Shadows** | – | 225% sát thương vật lý hệ Đen; tầm 3, lan 1 ô quanh mục tiêu; chí mạng +25%; không bị phản công |
| **Ivan** | <img src="docs/img/unique-dark-icon.png" alt="Dark" width="64"> | Unique: **Root Snare** | 50 | Làm suy yếu địch; tầm 3; 45% choáng; 1 lượt |
|  | <img src="docs/img/ultimate-thunder-icon.png" alt="Thunder" width="64"> | Ultimate: **World Tree Bind** | – | Phép sức mạnh 210 hệ Lục; tầm 4, lan 1 ô quanh mục tiêu; 40% choáng; 1 lượt |
| **Gish** | <img src="docs/img/unique-star-icon.png" alt="Star" width="64"> | Unique: **Rune Overload** | 60 | Phép sức mạnh 175; tầm 3; chí mạng +15% |
|  | <img src="docs/img/ultimate-dark-icon.png" alt="Dark" width="64"> | Ultimate: **Forbidden Script** | – | Phép sức mạnh 320 hệ Đen; tầm 4; đốt 40% MP; +30% lên địch dưới 30% HP |
| **Alsace** | <img src="docs/img/unique-blade-icon.png" alt="Blade" width="64"> | Unique: **Brave Swing** | 35 | 145% sát thương vật lý; tầm 1; đồng minh trong 2 ô hồi 8% HP |
|  | <img src="docs/img/ultimate-holy-icon.png" alt="Holy" width="64"> | Ultimate: **Hero in the Making** | – | 310% sát thương vật lý hệ Trắng; tầm 2; đồng minh trong 2 ô tăng 20% công; đồng minh trong 2 ô hồi 25% HP; 2 lượt |
| **Rain** | <img src="docs/img/unique-flame-icon.png" alt="Flame" width="64"> | Unique: **Ember Spark** | 40 | Phép sức mạnh 150 hệ Lửa; tầm 3 |
|  | <img src="docs/img/ultimate-flame-icon.png" alt="Flame" width="64"> | Ultimate: **First Inferno** | – | Phép sức mạnh 230 hệ Lửa; tầm 4, lan 1 ô quanh mục tiêu; địch nhận thêm 15% sát thương; 2 lượt |
| **Teath** | <img src="docs/img/unique-blade-icon.png" alt="Blade" width="64"> | Unique: **Steady Guard** | 35 | 140% sát thương vật lý; tầm 1; đồng minh trong 2 ô giảm 12% sát thương nhận; 2 lượt |
|  | <img src="docs/img/ultimate-blade-icon.png" alt="Blade" width="64"> | Ultimate: **Shieldwall Charge** | – | 270% sát thương vật lý; tầm 2, xuyên thẳng 2 ô; đồng minh trong 2 ô giảm 25% sát thương nhận; 2 lượt |
| **Gallowin** | <img src="docs/img/unique-blade-icon.png" alt="Blade" width="64"> | Unique: **Bear Hug** | 40 | 150% sát thương vật lý; tầm 1; giảm 15% công địch; 2 lượt |
|  | <img src="docs/img/ultimate-frost-icon.png" alt="Frost" width="64"> | Ultimate: **Grizzly Avalanche** | – | 260% sát thương vật lý hệ Nước; tầm 1, lan 1 ô quanh người dùng; giảm 30% công địch; 2 lượt |
| **Hyude** | <img src="docs/img/unique-dark-icon.png" alt="Dark" width="64"> | Unique: **Hunter's Mark** | 25 | Làm suy yếu địch; tầm 4; địch nhận thêm 30% sát thương; 3 lượt |
|  | <img src="docs/img/ultimate-dark-icon.png" alt="Dark" width="64"> | Ultimate: **Hunt of the Moon** | – | 325% sát thương vật lý hệ Đen; tầm 4; chí mạng +20%; +40% lên địch dưới 30% HP |
| **Rimlit** | <img src="docs/img/unique-flame-icon.png" alt="Flame" width="64"> | Unique: **Flame Whip** | 45 | Phép sức mạnh 155 hệ Lửa; tầm 3; giảm 10% công địch; 2 lượt |
|  | <img src="docs/img/ultimate-flame-icon.png" alt="Flame" width="64"> | Ultimate: **Scarlet Serpent** | – | Phép sức mạnh 235 hệ Lửa; tầm 4, xuyên thẳng 4 ô; 30% độc; 2 lượt |
| **Sophia** | <img src="docs/img/unique-life-icon.png" alt="Life" width="64"> | Unique: **Healing Rain** | 45 | Hỗ trợ đồng minh; tầm 3, lan 1 ô quanh mục tiêu; hồi 30% HP |
|  | <img src="docs/img/ultimate-life-icon.png" alt="Life" width="64"> | Ultimate: **Rainbow Fountain** | – | Hỗ trợ đồng minh; tầm 4, lan 2 ô quanh mục tiêu; hồi 50% HP; hồi 15% MP |
| **Filo** | <img src="docs/img/unique-life-icon.png" alt="Life" width="64"> | Unique: **Bright Ribbon** | 15 | Hỗ trợ đồng minh; tầm 3, lan 1 ô quanh mục tiêu; giảm 15% sát thương phép nhận; tăng 12% AGI; 2 lượt |
|  | <img src="docs/img/ultimate-life-icon.png" alt="Life" width="64"> | Ultimate: **Ribbon of Miracles** | – | Hỗ trợ đồng minh; tầm 4, lan 2 ô quanh mục tiêu; tăng 20% AGI; hồi 40% HP; +1 MOVE; 3 lượt |
| **Faticia** | <img src="docs/img/unique-thunder-icon.png" alt="Thunder" width="64"> | Unique: **Piercing Gale** | 35 | 140% sát thương vật lý hệ Lục; tầm 2; xuyên 30% DEF |
|  | <img src="docs/img/ultimate-thunder-icon.png" alt="Thunder" width="64"> | Ultimate: **Cyclone Lancer** | – | 255% sát thương vật lý hệ Lục; tầm 3, xuyên thẳng 3 ô; xuyên 50% DEF |
| **Eloute** | <img src="docs/img/unique-blade-icon.png" alt="Blade" width="64"> | Unique: **Double Edge** | 40 | 160% sát thương vật lý; tầm 1; chí mạng +10% |
|  | <img src="docs/img/ultimate-holy-icon.png" alt="Holy" width="64"> | Ultimate: **Cross of Valor** | – | 330% sát thương vật lý hệ Trắng; tầm 2; chí mạng +30%; đồng minh trong 2 ô tăng 15% công; 2 lượt |

</details>

<details>
<summary><b>Tướng 78–95: Gasch đến MelTorefas</b></summary>

| Tướng | Hiệu&nbsp;ứng | Kỹ năng | MP | Tác dụng |
|---|---|---|---|---|
| **Gasch** | <img src="docs/img/unique-life-icon.png" alt="Life" width="64"> | Unique: **Chakra Release** | 45 | Hỗ trợ đồng minh; tầm 1, lan 1 ô quanh mục tiêu; tăng 12% công; hồi 25% HP; 2 lượt |
|  | <img src="docs/img/ultimate-flame-icon.png" alt="Flame" width="64"> | Ultimate: **Inner Sun Fist** | – | 320% sát thương vật lý hệ Lửa; tầm 1; chí mạng +30%; đồng minh trong 2 ô hồi 25% HP |
| **Cierra** | <img src="docs/img/unique-dark-icon.png" alt="Dark" width="64"> | Unique: **Velvet Hex** | 20 | Làm suy yếu địch; tầm 3, lan 1 ô quanh mục tiêu; địch nhận thêm 20% sát thương; 2 lượt |
|  | <img src="docs/img/ultimate-dark-icon.png" alt="Dark" width="64"> | Ultimate: **Queen of Thorns** | – | Phép sức mạnh 215 hệ Đen; tầm 4, lan 1 ô quanh mục tiêu; 30% độc; hút 25% máu; 2 lượt |
| **Baleen** | <img src="docs/img/unique-blade-icon.png" alt="Blade" width="64"> | Unique: **Skipping Stone** | 40 | 125% sát thương vật lý; tầm 4; 20% choáng; 1 lượt |
|  | <img src="docs/img/ultimate-flame-icon.png" alt="Flame" width="64"> | Ultimate: **Festival of Arrows** | – | 220% sát thương vật lý hệ Lửa; tầm 5, lan 1 ô quanh mục tiêu; 20% choáng; 1 lượt |
| **Chantail** | <img src="docs/img/unique-flame-icon.png" alt="Flame" width="64"> | Unique: **Candle Dance** | 45 | Phép sức mạnh 155 hệ Lửa; tầm 3; giảm 15 chính xác; 2 lượt |
|  | <img src="docs/img/ultimate-flame-icon.png" alt="Flame" width="64"> | Ultimate: **Thousand Candles** | – | Phép sức mạnh 185 hệ Lửa; tầm 4, lan 2 ô quanh mục tiêu |
| **Zerafin** | <img src="docs/img/unique-flame-icon.png" alt="Flame" width="64"> | Unique: **Lava Seed** | 50 | Phép sức mạnh 160 hệ Lửa; tầm 3; địch nhận thêm 15% sát thương; 2 lượt |
|  | <img src="docs/img/ultimate-flame-icon.png" alt="Flame" width="64"> | Ultimate: **Volcano Heart** | – | Phép sức mạnh 195 hệ Lửa; tầm 3, lan 2 ô quanh người dùng; địch nhận thêm 25% sát thương; 2 lượt |
| **Irvine** | <img src="docs/img/unique-dark-icon.png" alt="Dark" width="64"> | Unique: **Smoke Screen** | 25 | Làm suy yếu địch; tầm 3, lan 1 ô quanh mục tiêu; giảm 25 chính xác; 2 lượt |
|  | <img src="docs/img/ultimate-flame-icon.png" alt="Flame" width="64"> | Ultimate: **Ashen Horizon** | – | Phép sức mạnh 225 hệ Lửa; tầm 4, lan 1 ô quanh mục tiêu; giảm 30 chính xác; 2 lượt |
| **Eniede** | <img src="docs/img/unique-blade-icon.png" alt="Blade" width="64"> | Unique: **Feather Shot** | 40 | 135% sát thương vật lý; tầm 4; đồng minh trong 2 ô tăng 12% AGI; 2 lượt |
|  | <img src="docs/img/ultimate-holy-icon.png" alt="Holy" width="64"> | Ultimate: **Wings of Artemis** | – | 320% sát thương vật lý hệ Trắng; tầm 5; chí mạng +30%; đồng minh trong 2 ô tăng 25% AGI; 2 lượt |
| **Gilsus** | <img src="docs/img/unique-frost-icon.png" alt="Frost" width="64"> | Unique: **Tidal Lance** | 75 | Phép sức mạnh 160 hệ Nước; tầm 3, xuyên thẳng 3 ô |
|  | <img src="docs/img/ultimate-frost-icon.png" alt="Frost" width="64"> | Ultimate: **Leviathan's Path** | – | Phép sức mạnh 235 hệ Nước; tầm 4, xuyên thẳng 4 ô; giảm 20% công địch; 2 lượt |
| **Aphelia** | <img src="docs/img/unique-life-icon.png" alt="Life" width="64"> | Unique: **Devoted Heart** | 45 | Hỗ trợ đồng minh; tầm 3; hồi 35% HP; hồi 8% MP |
|  | <img src="docs/img/ultimate-life-icon.png" alt="Life" width="64"> | Ultimate: **Vow of Aphelia** | – | Hỗ trợ đồng minh; tầm 4, lan 1 ô quanh mục tiêu; giảm 30% sát thương nhận; giảm 30% sát thương phép nhận; hồi 60% HP; giải độc, choáng và suy yếu; 3 lượt |
| **Roadbull** | <img src="docs/img/unique-holy-icon.png" alt="Holy" width="64"> | Unique: **Stern Doctrine** | 50 | Phép sức mạnh 160 hệ Trắng; tầm 3; giảm 20% công địch; 2 lượt |
|  | <img src="docs/img/ultimate-holy-icon.png" alt="Holy" width="64"> | Ultimate: **Road to Salvation** | – | Phép sức mạnh 225 hệ Trắng; tầm 4, xuyên thẳng 4 ô; đồng minh trong 2 ô hồi 20% HP |
| **Elaine** | <img src="docs/img/unique-life-icon.png" alt="Life" width="64"> | Unique: **Fairy Whisper** | 20 | Hỗ trợ đồng minh; tầm 3; hồi 20% MP |
|  | <img src="docs/img/ultimate-dark-icon.png" alt="Dark" width="64"> | Ultimate: **Elaine's Lullaby** | – | Làm suy yếu địch; tầm 4, lan 2 ô quanh mục tiêu; 50% choáng; giảm 30% công địch; giảm 20 chính xác; 2 lượt |
| **Adilicia** | <img src="docs/img/unique-blade-icon.png" alt="Blade" width="64"> | Unique: **Amazon Drive** | 40 | 150% sát thương vật lý; tầm 2; đồng minh trong 2 ô tăng 10% công; 2 lượt |
|  | <img src="docs/img/ultimate-blade-icon.png" alt="Blade" width="64"> | Ultimate: **Spear of the Huntress** | – | 330% sát thương vật lý; tầm 3; xuyên 40% DEF; +35% lên địch dưới 30% HP |
| **Brangien** | <img src="docs/img/unique-blade-icon.png" alt="Blade" width="64"> | Unique: **Heartseeker** | 45 | 145% sát thương vật lý; tầm 4; +20% lên địch dưới 30% HP |
|  | <img src="docs/img/ultimate-holy-icon.png" alt="Holy" width="64"> | Ultimate: **Arrow of Longing** | – | 315% sát thương vật lý hệ Trắng; tầm 6; chí mạng +30%; +30% lên địch dưới 30% HP |
| **Ector** | <img src="docs/img/unique-blade-icon.png" alt="Blade" width="64"> | Unique: **Honest Blow** | 35 | 150% sát thương vật lý; tầm 1; địch nhận thêm 10% sát thương; 2 lượt |
|  | <img src="docs/img/ultimate-blade-icon.png" alt="Blade" width="64"> | Ultimate: **Trial of the Brave** | – | 330% sát thương vật lý; tầm 2; địch nhận thêm 30% sát thương; chí mạng +25%; 3 lượt |
| **Carmine** | <img src="docs/img/unique-flame-icon.png" alt="Flame" width="64"> | Unique: **Red Rosary** | 50 | Phép sức mạnh 155 hệ Lửa; tầm 3; đồng minh trong 2 ô hồi 8% HP |
|  | <img src="docs/img/ultimate-flame-icon.png" alt="Flame" width="64"> | Ultimate: **Carmine Cathedral** | – | Phép sức mạnh 210 hệ Lửa; tầm 4, lan 1 ô quanh mục tiêu; đồng minh trong 2 ô hồi 20% HP; đồng minh trong 2 ô giải độc, choáng và suy yếu |
| **Gallo** | <img src="docs/img/unique-blade-icon.png" alt="Blade" width="64"> | Unique: **Ambush** | 45 | 150% sát thương vật lý; tầm 2; +20% lên địch dưới 30% HP; không bị phản công |
|  | <img src="docs/img/ultimate-thunder-icon.png" alt="Thunder" width="64"> | Ultimate: **Hunter's Dominion** | – | 225% sát thương vật lý hệ Lục; tầm 3, lan 1 ô quanh mục tiêu; +25% lên địch dưới 30% HP; không bị phản công |
| **Shred** | <img src="docs/img/unique-blade-icon.png" alt="Blade" width="64"> | Unique: **Champion's Fist** | 45 | 160% sát thương vật lý; tầm 1; giảm 15% công địch; 2 lượt |
|  | <img src="docs/img/ultimate-blade-icon.png" alt="Blade" width="64"> | Ultimate: **Undefeated Combo** | – | 320% sát thương vật lý; tầm 1; 35% choáng; chí mạng +40%; 1 lượt |
| **MelTorefas** | <img src="docs/img/unique-blade-icon.png" alt="Blade" width="64"> | Unique: **Sword of Youth** | 35 | 145% sát thương vật lý; tầm 1; đồng minh trong 2 ô tăng 12% AGI; 2 lượt |
|  | <img src="docs/img/ultimate-holy-icon.png" alt="Holy" width="64"> | Ultimate: **Morning Star Rush** | – | 330% sát thương vật lý hệ Trắng; tầm 2; chí mạng +25%; đồng minh trong 2 ô tăng 25% AGI; 2 lượt |

</details>

<details>
<summary><b>Tướng 96–113: Aldis đến Gaheris</b></summary>

| Tướng | Hiệu&nbsp;ứng | Kỹ năng | MP | Tác dụng |
|---|---|---|---|---|
| **Aldis** | <img src="docs/img/unique-life-icon.png" alt="Life" width="64"> | Unique: **Saintly Veil** | 35 | Hỗ trợ đồng minh; tầm 3, lan 1 ô quanh mục tiêu; giảm 30% sát thương phép nhận; hồi 10% HP; 2 lượt |
|  | <img src="docs/img/ultimate-life-icon.png" alt="Life" width="64"> | Ultimate: **Veil of the Goddess** | – | Hỗ trợ đồng minh; tầm 4, lan 2 ô quanh mục tiêu; giảm 25% sát thương nhận; giảm 40% sát thương phép nhận; hồi 30% HP; giải độc, choáng và suy yếu; 3 lượt |
| **Walther** | <img src="docs/img/unique-frost-icon.png" alt="Frost" width="64"> | Unique: **Ice Mirror** | 50 | Phép sức mạnh 155 hệ Nước; tầm 3; đồng minh trong 2 ô giảm 15% sát thương phép nhận; 2 lượt |
|  | <img src="docs/img/ultimate-frost-icon.png" alt="Frost" width="64"> | Ultimate: **Mirror of Winter** | – | Phép sức mạnh 210 hệ Nước; tầm 4, lan 1 ô quanh mục tiêu; 20% choáng; đồng minh trong 2 ô giảm 30% sát thương phép nhận; 2 lượt |
| **Helrato** | <img src="docs/img/unique-dark-icon.png" alt="Dark" width="64"> | Unique: **Black Banner** | 45 | 155% sát thương vật lý hệ Đen; tầm 1; đồng minh trong 2 ô tăng 12% công; 2 lượt |
|  | <img src="docs/img/ultimate-dark-icon.png" alt="Dark" width="64"> | Ultimate: **March of Death** | – | 225% sát thương vật lý hệ Đen; tầm 2, lan 1 ô quanh mục tiêu; giảm 15% công địch; đồng minh trong 2 ô tăng 20% công; 2 lượt |
| **Kazan** | <img src="docs/img/unique-blade-icon.png" alt="Blade" width="64"> | Unique: **Vanishing Blade** | 45 | 145% sát thương vật lý; tầm 2; chí mạng +15%; không bị phản công |
|  | <img src="docs/img/ultimate-dark-icon.png" alt="Dark" width="64"> | Ultimate: **Eclipse Assassin** | – | 330% sát thương vật lý hệ Đen; tầm 3; +45% lên địch dưới 30% HP; không bị phản công |
| **Dillard** | <img src="docs/img/unique-blade-icon.png" alt="Blade" width="64"> | Unique: **Brawler's Pride** | 40 | 155% sát thương vật lý; tầm 1; đồng minh trong 2 ô hồi 8% HP |
|  | <img src="docs/img/ultimate-blade-icon.png" alt="Blade" width="64"> | Ultimate: **Knockout Hurricane** | – | 250% sát thương vật lý; tầm 1, lan 1 ô quanh người dùng; 35% choáng; 1 lượt |
| **Kirkmond** | <img src="docs/img/unique-star-icon.png" alt="Star" width="64"> | Unique: **Mana Siphon** | 45 | Phép sức mạnh 150; tầm 3; đốt 25% MP |
|  | <img src="docs/img/ultimate-dark-icon.png" alt="Dark" width="64"> | Ultimate: **Arcane Black Hole** | – | Phép sức mạnh 215 hệ Đen; tầm 4, lan 1 ô quanh mục tiêu; giảm 15% công địch; đốt 35% MP; 2 lượt |
| **Peryner** | <img src="docs/img/unique-life-icon.png" alt="Life" width="64"> | Unique: **Tiny Miracle** | 30 | Hỗ trợ đồng minh; tầm 4; tăng 10% AGI; hồi 25% HP; 2 lượt |
|  | <img src="docs/img/ultimate-life-icon.png" alt="Life" width="64"> | Ultimate: **Peryner's Wish** | – | Hỗ trợ đồng minh; tầm 5, lan 2 ô quanh mục tiêu; hồi 45% HP; hồi 20% MP; giải độc, choáng và suy yếu |
| **Sheluna** | <img src="docs/img/unique-life-icon.png" alt="Life" width="64"> | Unique: **Moonlit Prayer** | 35 | Hỗ trợ đồng minh; tầm 3; giảm 15% sát thương phép nhận; hồi 30% HP; 2 lượt |
|  | <img src="docs/img/ultimate-frost-icon.png" alt="Frost" width="64"> | Ultimate: **Moon Goddess Tear** | – | Phép sức mạnh 205 hệ Nước; tầm 4, lan 1 ô quanh mục tiêu; đồng minh trong 2 ô hồi 30% HP |
| **Auron** | <img src="docs/img/unique-holy-icon.png" alt="Holy" width="64"> | Unique: **Golden Dawn Cut** | 40 | 155% sát thương vật lý hệ Trắng; tầm 1; chí mạng +15% |
|  | <img src="docs/img/ultimate-holy-icon.png" alt="Holy" width="64"> | Ultimate: **Aurora Blade** | – | 255% sát thương vật lý hệ Trắng; tầm 3, xuyên thẳng 3 ô; chí mạng +30% |
| **Vanessa** | <img src="docs/img/unique-blade-icon.png" alt="Blade" width="64"> | Unique: **Crescent Spear** | 40 | 145% sát thương vật lý; tầm 2; giảm 10% công địch; chí mạng +15%; 2 lượt |
|  | <img src="docs/img/ultimate-frost-icon.png" alt="Frost" width="64"> | Ultimate: **Eternal Crescent** | – | 230% sát thương vật lý hệ Nước; tầm 3, lan 1 ô quanh mục tiêu; chí mạng +25% |
| **Rod** | <img src="docs/img/unique-holy-icon.png" alt="Holy" width="64"> | Unique: **Temple Strike** | 40 | 145% sát thương vật lý hệ Trắng; tầm 1; đồng minh trong 2 ô hồi 10% HP |
|  | <img src="docs/img/ultimate-holy-icon.png" alt="Holy" width="64"> | Ultimate: **Hundred Temple Palms** | – | 325% sát thương vật lý hệ Trắng; tầm 1; chí mạng +30%; đồng minh trong 2 ô hồi 20% HP |
| **Almina** | <img src="docs/img/unique-star-icon.png" alt="Star" width="64"> | Unique: **Dream Prophecy** | 55 | Phép sức mạnh 155; tầm 3; 20% choáng; 1 lượt |
|  | <img src="docs/img/ultimate-dark-icon.png" alt="Dark" width="64"> | Ultimate: **Oracle of Twilight** | – | Phép sức mạnh 215 hệ Đen; tầm 4, lan 1 ô quanh mục tiêu; 35% choáng; 1 lượt |
| **Neville** | <img src="docs/img/unique-dark-icon.png" alt="Dark" width="64"> | Unique: **Swamp Miasma** | 50 | Làm suy yếu địch; tầm 3, lan 1 ô quanh mục tiêu; 50% độc; giảm 10% công địch; 2 lượt |
|  | <img src="docs/img/ultimate-thunder-icon.png" alt="Thunder" width="64"> | Ultimate: **Plague of Neville** | – | Phép sức mạnh 175 hệ Lục; tầm 4, lan 2 ô quanh mục tiêu; 55% độc; 3 lượt |
| **Clarence** | <img src="docs/img/unique-blade-icon.png" alt="Blade" width="64"> | Unique: **Clarence Charge** | 40 | 145% sát thương vật lý; tầm 2; 15% choáng; 1 lượt |
|  | <img src="docs/img/ultimate-blade-icon.png" alt="Blade" width="64"> | Ultimate: **Pride of the Realm** | – | 240% sát thương vật lý; tầm 3, xuyên thẳng 3 ô; đồng minh trong 2 ô tăng 20% công; đồng minh trong 2 ô giảm 15% sát thương nhận; 2 lượt |
| **Belgar** | <img src="docs/img/unique-blade-icon.png" alt="Blade" width="64"> | Unique: **Mad Bull Rush** | 45 | 165% sát thương vật lý; tầm 2 |
|  | <img src="docs/img/ultimate-flame-icon.png" alt="Flame" width="64"> | Ultimate: **Frenzy of Belgar** | – | 330% sát thương vật lý hệ Lửa; tầm 1; hút 35% máu; chí mạng +35% |
| **Sheridan** | <img src="docs/img/unique-dark-icon.png" alt="Dark" width="64"> | Unique: **Trapper's Net** | 50 | Làm suy yếu địch; tầm 3; 35% choáng; giảm 15% công địch; 1 lượt |
|  | <img src="docs/img/ultimate-thunder-icon.png" alt="Thunder" width="64"> | Ultimate: **Endless Ambush** | – | 230% sát thương vật lý hệ Lục; tầm 3, lan 1 ô quanh mục tiêu; 40% độc; 2 lượt |
| **Olwen** | <img src="docs/img/unique-dark-icon.png" alt="Dark" width="64"> | Unique: **Death's Whisper** | 50 | 145% sát thương vật lý hệ Đen; tầm 5; +25% lên địch dưới 30% HP |
|  | <img src="docs/img/ultimate-dark-icon.png" alt="Dark" width="64"> | Ultimate: **Last Bullet of Fate** | – | 305% sát thương vật lý hệ Đen; tầm 7; +50% lên địch dưới 30% HP; không bị phản công |
| **Gaheris** | <img src="docs/img/unique-dark-icon.png" alt="Dark" width="64"> | Unique: **Fallen Honor** | 45 | 160% sát thương vật lý hệ Đen; tầm 1; địch nhận thêm 20% sát thương; 2 lượt |
|  | <img src="docs/img/ultimate-dark-icon.png" alt="Dark" width="64"> | Ultimate: **Abyssal Round Table** | – | 195% sát thương vật lý hệ Đen; tầm 2, lan 2 ô quanh người dùng; địch nhận thêm 20% sát thương; hút 25% máu; 2 lượt |

</details>

### Ultimate của quái class gốc

Quái class cuối có sẵn trong game gốc. Ultimate của quái class mới nằm trong bảng của từng class ở trên.

<details>
<summary><b>Xem danh sách</b></summary>

| Class | Hiệu&nbsp;ứng | Ultimate | Tác dụng |
|---|---|---|---|
| **Seraph** | <img src="docs/img/ultimate-holy-icon.png" alt="Holy" width="64"> | **Seraphic Judgment** | Phép sức mạnh 225 hệ Trắng; tầm 3, lan 1 ô quanh mục tiêu; đồng minh trong 2 ô hồi 20% HP |
| **ArchSeraph** | <img src="docs/img/ultimate-holy-icon.png" alt="Holy" width="64"> | **Wings of Lucifer** | Phép sức mạnh 180 hệ Trắng; tầm 4, lan 2 ô quanh mục tiêu; 20% choáng; 1 lượt |
| **Succubus** | <img src="docs/img/ultimate-dark-icon.png" alt="Dark" width="64"> | **Succubus Eden** | Phép sức mạnh 225 hệ Đen; tầm 3, lan 1 ô quanh mục tiêu; giảm 20% công địch; hút 30% máu; 2 lượt |
| **Lilith** | <img src="docs/img/ultimate-dark-icon.png" alt="Dark" width="64"> | **Lilith's Paradise** | Phép sức mạnh 220 hệ Đen; tầm 4, lan 1 ô quanh mục tiêu; đốt 30% MP; hút 30% máu |
| **Vampire Lord** | <img src="docs/img/ultimate-dark-icon.png" alt="Dark" width="64"> | **Crimson Eternity** | Phép sức mạnh 230 hệ Đen; tầm 3, lan 1 ô quanh mục tiêu; hút 40% máu |
| **Poseidon** | <img src="docs/img/ultimate-frost-icon.png" alt="Frost" width="64"> | **Maelstrom of Kings** | Phép sức mạnh 205 hệ Nước; tầm 3, lan 2 ô quanh người dùng; giảm 20% công địch; 2 lượt |
| **Lizard Guard** | <img src="docs/img/ultimate-frost-icon.png" alt="Frost" width="64"> | **Scale Phalanx** | 265% sát thương vật lý hệ Nước; tầm 1, lan 1 ô quanh người dùng; đồng minh trong 2 ô giảm 25% sát thương nhận; 2 lượt |
| **Titan** | <img src="docs/img/ultimate-thunder-icon.png" alt="Thunder" width="64"> | **Titan's Foot** | 260% sát thương vật lý hệ Lục; tầm 1, lan 1 ô quanh người dùng; 35% choáng; 1 lượt |
| **Gigantes** | <img src="docs/img/ultimate-flame-icon.png" alt="Flame" width="64"> | **Colossus Hammer** | 320% sát thương vật lý hệ Lửa; tầm 1; 50% choáng; địch nhận thêm 25% sát thương; 2 lượt |
| **Salamander** | <img src="docs/img/ultimate-flame-icon.png" alt="Flame" width="64"> | **Magma Dominion** | 205% sát thương vật lý hệ Lửa; tầm 2, lan 2 ô quanh người dùng; địch nhận thêm 20% sát thương; 2 lượt |
| **Fafnir** | <img src="docs/img/ultimate-dark-icon.png" alt="Dark" width="64"> | **Dragon Hoard Curse** | 235% sát thương vật lý hệ Đen; tầm 3, lan 1 ô quanh mục tiêu; địch nhận thêm 30% sát thương; 3 lượt |
| **Bahamut** | <img src="docs/img/ultimate-flame-icon.png" alt="Flame" width="64"> | **Mega Flare** | Phép sức mạnh 190 hệ Lửa; tầm 4, lan 2 ô quanh mục tiêu |
| **Thor** | <img src="docs/img/ultimate-thunder-icon.png" alt="Thunder" width="64"> | **Mjolnir Storm** | Phép sức mạnh 220 hệ Lục; tầm 4, lan 1 ô quanh mục tiêu; 35% choáng; 1 lượt |
| **Loki** | <img src="docs/img/ultimate-dark-icon.png" alt="Dark" width="64"> | **Ragnarok Trick** | Phép sức mạnh 225 hệ Đen; tầm 4, lan 1 ô quanh mục tiêu; giảm 30 chính xác; đốt 25% MP; 2 lượt |
| **Talos** | <img src="docs/img/ultimate-blade-icon.png" alt="Blade" width="64"> | **Bronze Colossus Ray** | 260% sát thương vật lý; tầm 3, xuyên thẳng 3 ô; xuyên 60% DEF |
| **Lizard King** | <img src="docs/img/ultimate-thunder-icon.png" alt="Thunder" width="64"> | **King's Venom Tide** | 250% sát thương vật lý hệ Lục; tầm 2, lan 1 ô quanh người dùng; 60% độc; đồng minh trong 2 ô tăng 15% công; 3 lượt |

</details>

<!-- catalog:end -->
