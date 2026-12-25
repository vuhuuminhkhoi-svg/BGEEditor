# Rise of Darkness 1.0 và 1.1 · Class Mastery

Bản thử nghiệm cho BGE VH. Cần Windows có .NET Desktop Runtime 9 và DuckStation với RAM **8 MB (Forced)**. Chế độ 2 MB chỉ chạy dự phòng. Các bảng class và phép gốc giữ nguyên. Khi chơi, tướng thuộc class gốc vẫn nhận điểm thành thạo, hiệu ứng kế thừa và hào quang.

## Bắt đầu

1. Chạy BGEEditor.exe và xuất hai đĩa từ **Skill Editor**. Mỗi lần xuất tạo thư mục mới kèm Rise-Mastery.mcd trống. Các chế độ xuất cũ nằm ngoài Skill Editor không có Mastery.
2. Giữ thẻ chiến dịch ở khe 1. Tại khe 2 của DuckStation chọn **Shared** và trỏ đến **cùng một tệp Rise-Mastery.mcd** cho cả hai đĩa. Mỗi chiến dịch nên dùng thẻ Mastery riêng. Sao lưu thẻ khi giả lập đã tắt. Không dùng save state của bản cũ.
3. Khởi động BGE-Mod-Disc1.cue. Trong trận, mở lệnh tấn công của Rune Knight và nhấn → ở danh sách lệnh để vào MASTERY. Class gốc cũng nhấn → như vậy khi danh sách đòn đang mở. Nếu không có địch trong tầm đánh, chọn ATTACK sẽ mở thẳng MASTERY.
4. Dùng ↑ ↓ để chọn dòng. Tại hai ô đầu, dùng ← → để đổi passive đã học hoặc chọn Empty. Chữ mờ báo ô bị khóa hoặc hiệu ứng đã có từ class hiện tại. Hủy để quay lại. Quản lý passive không tiêu lượt.
5. **Khi chơi tiếp sau khi khởi động lại, chọn Load A hoặc Load B trước khi đánh.** Nhấn xác nhận hai lần. Load thay toàn bộ XP và các ô của 114 tướng trong RAM, kể cả điểm mới nhận từ lúc vào trận. Save ghi đè bản được chọn. Có thể hủy ở lần xác nhận đầu. Chờ báo OK trước khi tiếp tục. Card error báo thao tác thất bại, hãy kiểm tra khe 2 và bản dự phòng.
6. Sau lần Save hoặc Load thành công, Auto A hoặc Auto B cho biết bản được tự ghi khi hạ tướng địch cuối cùng. Bản còn lại giữ nguyên. Trước lần đó, Manual chỉ lưu trong RAM. Với trận rút lui hoặc kết thúc theo kịch bản, hãy chủ động Save trước khi rời trận. Lưu chiến dịch và lưu Mastery hoạt động độc lập. Đổi chiến dịch cần khởi động lại giả lập và chọn lại thẻ. Tránh tua ngược save state vì có thể ghi đè tiến trình mới.

## v1.0 · Thành thạo và kế thừa

Mỗi ID Rune Knight có 60 thanh XP độc lập cho class 0–43 và 112–127. Quái không có hồ sơ riêng. Điểm cộng khi triển khai là 5, đánh trúng 2, dùng skill 3, hạ quái 5, hạ tướng 10 hoặc 20 nếu ID 0–5. Đòn có sát thương của skill mới tính 5 cho mục tiêu chính. Đòn lan có thể nhận thêm điểm hạ gục. Giới hạn 50 điểm mỗi vị trí tướng mỗi trận và 300 mỗi class.

Khi hạ Rune Knight cuối cùng của đối phương, tướng còn sống bên thắng nhận 10 điểm. Nếu mục tiêu này ở ô thành thì cộng thêm 15. Đây là dấu hiệu thay thế cho chiếm thành, có thể khác kết quả trên bản đồ chiến dịch. Thắng do rút lui hoặc sự kiện chưa có tín hiệu riêng.

| XP | Bậc | Hiệu ứng |
|---|---|---|
| 0 | Novice | Bắt đầu |
| 50 | Apprentice | +3% |
| 120 | Expert | +5% |
| 200 | Elite | +8% |
| 300 | Master | Giữ +8% và ghi nhận thành thạo |

Phần trăm áp dụng vào hệ số sát thương và sức mạnh chính của hỗ trợ mới. Chỉ số gốc trên màn hình nhân vật vẫn giữ nguyên. Đạt Master với một trong 16 class Rune Knight mới sẽ học nội tại kế thừa riêng. Hai ô mở ở cấp 10 và 20. Mỗi nội tại chỉ trang bị một lần. Nội tại cùng class tạm ngừng khi quay về class đó. Phiên bản kế thừa dùng trị số riêng trong Passive Manager, không tự nhân theo Power tùy chỉnh của Skill Editor. Skill Editor điều khiển nội tại mặc định của class.

## v1.1 · Hidden Mastery

Đạt 300 XP ở cả hai class để mở nội tại ẩn. Mỗi nội tại ẩn sử dụng một ô kế thừa.

| Nội tại | Cặp class | Hiệu ứng |
|---|---|---|
| Twilight Soul | Royal Knight + Dark Knight | Giảm 20% sát thương theo hệ Trắng hoặc Đen của bên tấn công |
| Blade Saint | Samurai + Sword Master | 15% cơ hội phản công thêm một lần |
| Phantom | Assassin + Rogue | Dưới 50% HP có 15% cơ hội né |
| Life and Death | Bishop + Raven | Hồi 10% MP khi có đơn vị chết trong 2 ô |
| Sky Dominator | Pegasus Knight + Griff Rider | +1 MOVE khi bay |
| Arcane Genius | Rune Caster + Sage | Giảm 15% MP skill mới, hoàn 15% MP sau khi dùng phép gốc |
| Spirit Guardian | Summoner + Cleric | Quái dưới quyền giảm 10% sát thương |

## Passive Manager trên Windows

Đóng giả lập rồi mở thẻ .mcd. Chọn A/B, tướng và class. Dùng **Đặt XP** hoặc **Master** để chỉnh điểm. Chọn nội tại để xem điều kiện và hiệu ứng. Hạ XP dưới 300 sẽ tự gỡ các nội tại mất điều kiện. Hai hộp chọn cho phép chuẩn bị trước, game kiểm tra cấp thực tế trong trận. **Lưu bản mới** yêu cầu tên mới. Gắn thẻ vừa lưu vào khe 2 rồi Load đúng bản trong trận.

Thẻ chuyên dụng có hai bản ghi một block, mỗi bản có dấu RDM1 và checksum. Nếu chỉ một bản hợp lệ, editor tạo lại hai bản từ dữ liệu tốt trên thẻ mới, chỉ giữ dữ liệu Mastery. Trình quản lý dùng tên nội tại mặc định. Không đổi tên hay di chuyển các block bằng công cụ quản lý thẻ khác.

## Build và kiểm thử

Dùng .NET 9, Zig và Node.js. Đặt BGE_DIR nếu thư mục gốc khác cấu hình mặc định. Giữ dữ liệu trò chơi, BIOS và thẻ nhớ ở máy cá nhân.

```powershell
./build-skills.ps1 -z C:\zig\zig.exe
dotnet publish -c Release -o bin/Rise11
dotnet bin/Rise11/BGEEditor.dll --ui-test
dotnet bin/Rise11/BGEEditor.dll --skills obj
# Đặt $dir bằng thư mục BGE-Mod vừa tạo
foreach ($i in 1,2) {
  node verify32.cjs "$dir/BGE-Mod-Disc$i.bin" "$dir/Rise-80.skills.json"
  node verify.cjs "$dir/BGE-Mod-Disc$i.bin" full
  ./duck-test.ps1 -disc "$dir/BGE-Mod-Disc$i.bin" -z C:\zig\zig.exe
  Copy-Item obj/duck-test.exe "obj/fixture$i.exe"
}
dotnet bin/Rise11/BGEEditor.dll --new-card obj/Test.mcd
```

Dùng thẻ thử trống Test.mcd ở khe 2. Bật TTY Logging và Log to File. Chạy fixture1.exe như PS-X EXE trong DuckStation, chờ BGE11 PASS và đóng. Chạy fixture2.exe với cùng thẻ để kiểm tra đọc lại. Hai chương trình dùng dữ liệu game cục bộ, dựng trận mẫu, cấp trước hai mốc Master và gọi các hàm đã vá. Kiểm tra ngoài giả lập bằng `dotnet bin/Rise11/BGEEditor.dll --check-card obj/Test.mcd`. Kết quả dự kiến cho tướng 0 là A có 5 XP Daimyo, B có 27 XP và cả hai có ô 2, 17. Khởi động riêng từng CUE để kiểm tra boot. Các bài thử này chưa bao phủ trọn chiến dịch, mọi điều kiện thắng hay tất cả tổ hợp nội tại.
