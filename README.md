# BGEEditor · Rise of Darkness 1.7

Editor WinForms và bản mod cho Brigandine Grand Edition Việt hóa (PS1). Based on the idea of the mod Rise of the Darkness for Brigandine GE, this repo is 100% vibe code with Codex.

**Bản thử nghiệm.** Cần giả lập có RAM 8 MB. Chưa chơi trọn chiến dịch.

## Mod có gì

| Phần | Nội dung |
|---|---|
| Class | 34 class mới (ID 112–145): 16 cho tướng, 18 cho quái, mở bằng cách lên cấp. 112 class gốc giữ nguyên |
| Hình ảnh | 8 tư thế 32×32 cho mỗi class mới, 8 kiểu hiệu ứng kỹ năng |
| Skill class | 34 nội tại, 34 đòn sát thương, 12 phép hỗ trợ |
| Unique Skill | 114 kỹ năng, mỗi Rune Knight một kỹ năng, không đổi khi chuyển class |
| Rune Gauge và Ultimate | 114 Ultimate của tướng và 33 của quái cấp cuối, cần đầy 100% gauge |
| Class Mastery | XP riêng cho từng class, 5 bậc, 16 nội tại kế thừa và 7 nội tại ẩn |
| AI | Địch biết dùng skill mới, Unique và Ultimate, có cân nhắc mục tiêu và MP. Di chuyển theo logic gốc |
| Công cụ | Skill Editor, Unique / Ultimate Editor và Passive Manager trên Windows |

## Bắt đầu

1. Cài .NET Desktop Runtime 9. Tự chuẩn bị hai BIN VH gốc đúng phiên bản trong Disc.cs. Kho mã không kèm đĩa trò chơi, BIOS hay thẻ nhớ.
2. Build theo [mục bên dưới](#build), mở BGEEditor.exe → **Skill Editor** → xuất hai đĩa. Cần trống ít nhất 1,6 GB. Các nút xuất khác tạo bản cũ, không có đủ tính năng.
3. Thư mục xuất có hai cặp BIN/CUE, hai tệp JSON và thẻ Rise-Mastery.mcd trống.
4. Cài giả lập như bảng dưới rồi khởi động từ CUE đĩa 1. Không dùng save state của bản cũ.

### Cài đặt giả lập

| | DuckStation | RetroArch, core SwanStation |
|---|---|---|
| RAM | 8 MB (Forced) | Advanced Settings → Enable 8MB RAM (Dev Console) → Enabled |
| Khe 1 | Thẻ chiến dịch | Port Settings → Memory Card 1 Type → Libretro |
| Khe 2 | Shared, trỏ tới Rise-Mastery.mcd | Port Settings → Memory Card 2 Type → Shared Between All Games |
| Tên thẻ Mastery | Rise-Mastery.mcd | Đổi thành `duckstation_shared_card_2.mcd`, đặt trong thư mục save |

Hai đĩa phải dùng chung một thẻ Mastery. Sao lưu trước khi ghi đè thẻ có sẵn.

Trên RetroArch, tạo tệp .m3u ghi tên hai CUE, mỗi dòng một tên, để đổi đĩa bằng Quick Menu → Disc Control. Các tùy chọn nằm trong Quick Menu → Core Options. ArkOS thường lưu save ngay cạnh game. PCSX-ReARMed không có tùy chọn RAM 8 MB. Phần RetroArch dựa trên mã nguồn SwanStation, chưa xác nhận trọn vẹn trên máy cầm tay.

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

Kiểm thử đĩa đã xuất: xem [ULTIMATE17.md](ULTIMATE17.md#build-và-kiểm-thử).

skills.mips chỉ chứa mã mở rộng do dự án biên dịch. Thiết kế class dựa trên sơ đồ Rise of Darkness do người dùng cung cấp.
