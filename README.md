# BGEEditor
Based on the idea of the mod Rise of the Darkness for Brigandine GE, this repo is 100% vibe code with Codex

## Rise of Darkness 1.7 · Thử nghiệm

[Unique Skill, Rune Gauge, Ultimate, AI và giới hạn](ULTIMATE17.md) · [Danh sách kỹ năng](Arts.txt)

Mỗi Rune Knight có một Unique và một Ultimate riêng, 33 quái cấp cuối có Ultimate. Có hoạt ảnh và AI biết dùng cả hai. Thẻ Mastery 1.1 dùng tiếp được. Cần RAM 8 MB. Chưa chơi trọn chiến dịch.

| Bản | Nội dung |
|---|---|
| 1.2 | 114 Unique Skill gắn với từng tướng |
| 1.3 | Rune Gauge và Ultimate của sáu vị vua |
| 1.4 | Ultimate của mọi Rune Knight |
| 1.5 | Ultimate của 33 quái cấp cuối |
| 1.6 | Hoạt ảnh kỹ năng và AI mới |
| 1.7 | Cân bằng, trận AI tự đánh và tương thích thẻ cũ |

### Chạy trên RetroArch và ArkOS

Dùng core **SwanStation**. PCSX-ReARMed không có tùy chọn RAM 8 MB nên không dùng được mod. Trong Quick Menu → Core Options:

| Mục | Tùy chọn | Giá trị |
|---|---|---|
| Advanced Settings | Enable 8MB RAM (Dev Console) | Enabled |
| Port Settings | Memory Card 1 Type | Libretro |
| Port Settings | Memory Card 2 Type | Shared Between All Games |

1. Chép hai BIN và hai CUE vào thư mục psx. Tạo tệp .m3u ghi tên hai CUE, mỗi dòng một tên, rồi mở game bằng tệp này. Đổi đĩa bằng Quick Menu → Disc Control.
2. Đổi tên Rise-Mastery.mcd thành `duckstation_shared_card_2.mcd` và đặt vào thư mục save của RetroArch. ArkOS thường lưu save ngay cạnh game. Sao lưu trước nếu đã có tệp cùng tên.
3. Thoát hẳn game rồi mở lại sau khi đổi tùy chọn. Không dùng save state của bản cũ.

Hướng dẫn này dựa trên mã nguồn SwanStation. Chưa xác nhận trọn vẹn trên máy cầm tay.

## Rise of Darkness 1.1 · Thử nghiệm

[Class Mastery, Passive Manager và hướng dẫn lưu tiến trình](MASTERY11.md)

Mở **Skill Editor** để xuất hai đĩa kèm thẻ Rise-Mastery.mcd. Dùng RAM 8 MB và gắn thẻ riêng ở khe 2. Sau mỗi lần khởi động lại, vào lệnh tấn công của Rune Knight, nhấn → và chọn Load A hoặc Load B. Dùng **Passive Manager** khi đã đóng giả lập để xem hoặc chỉnh XP và hai ô kế thừa. Có 16 nội tại kế thừa và 7 nội tại ẩn.

Đã thử khởi động hai CUE và chạy trận mẫu trên DuckStation, gồm lưu thủ công, tự lưu và nạp lại qua hai lần khởi động. Chưa kiểm thử trọn trận chiến dịch. Điểm chiếm thành dùng vị trí tướng cuối bị hạ.

## Rise of Darkness 0.9 · Thử nghiệm

[Hướng dẫn, cách build và giới hạn](TACTICS09.md) · [Danh sách skill](Skills.txt)

Editor WinForms cho Windows và .NET 9. Mở **Skill Editor • 80** để chỉnh 34 nội tại, 34 đòn sát thương và 12 phép hỗ trợ cho class 112–145. Chế độ này yêu cầu RAM giả lập 8 MB. Trong trận, mở lệnh tấn công để chọn active skill. Passive vẫn tự kích hoạt. AI có thể dùng 46 active skill. Người chơi chọn mục tiêu buff/debuff và xem trước vùng tác dụng. Đã thử hai đĩa và tình huống mẫu trên DuckStation. Chưa chơi trọn trận chiến dịch.

Tự cung cấp hai BIN VH đúng phiên bản. Kho mã không kèm đĩa trò chơi. skills.mips chỉ chứa mã mở rộng do dự án biên dịch. Thiết kế class dựa trên sơ đồ Rise of Darkness do người dùng cung cấp.

Các chế độ cũ có tài liệu riêng tại [0.7](MENU07.md), [0.6](SKILLS06.md), [0.5](BATTLE32.md), [0.4](RISE34.md), [0.3](NEW-CLASSES.md) và [0.2](EDITOR02.md).
