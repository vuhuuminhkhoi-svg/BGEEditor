# Rise of Darkness 0.9 · AI và vùng tác dụng

Bản 0.9 gộp AI của mốc 0.8 với chọn mục tiêu và xem trước vùng tác dụng của mốc 0.9. Chỉ áp dụng bộ skill mới cho class ID 112–145. Hiệu ứng trong trận vẫn có thể tác động lên đồng minh và đối thủ thuộc class gốc.

## Cách dùng

1. Với .NET Desktop Runtime 9 trên Windows, mở BGEEditor.exe → **Skill Editor • 80 / Menu**. Giữ các tệp đi kèm trong cùng thư mục. Có thể mở JSON từ v0.6 hoặc v0.7.
2. Chọn **Xuất 34 class + 80 skill** để tạo hai cặp BIN/CUE trong thư mục mới. Chế độ xuất bên ngoài Skill Editor vẫn là các phiên bản cũ.
3. Dùng giả lập hỗ trợ RAM 8 MB. Đặt RAM thành **8 MB (Forced)** trên bản DuckStation đã thử, khởi động lại từ Disc 1 CUE và dùng thẻ nhớ riêng. Tránh nạp save state từ bản trước. RAM 2 MB chỉ dùng chế độ dự phòng.
4. Trong trận, vào lệnh tấn công. Chọn **Normal attack** để tiếp tục dùng đòn gốc khi có thể, hoặc chọn tên active skill. Nội tại vẫn tự kích hoạt.

## Chọn mục tiêu

- **Sát thương** — Di con trỏ của game đến một quân địch. Sơ đồ nhỏ hiển thị vùng tác dụng trước khi xác nhận. Game quyết định ô được phép tấn công. Đòn trượt không tiêu MP của skill mới.
- **Buff và debuff** — Chọn skill, sau đó dùng ↑ ↓ hoặc ← → để chuyển qua từng đơn vị hợp lệ. Đọc tên, HP, tọa độ, bán kính và số mục tiêu. Xác nhận sẽ dùng phép và kết thúc hành động. Hủy để quay về danh sách mà không tốn MP.
- **Sơ đồ** — Dấu + là mục tiêu chính, X là đơn vị khác chịu hiệu ứng, dấu chấm là ô trong vùng, o là đơn vị ngoài hiệu ứng và A đánh dấu người dùng nếu nằm ngoài vùng. Hits đếm số đơn vị dự kiến chịu hiệu ứng, gồm cả những đơn vị ngoài khung 9×9. Sơ đồ không hiển thị địa hình. Tâm chọn nằm ở giữa sơ đồ.
- **Tầm phép hỗ trợ** — Identity Theft, Eternal Fear và Doom Curse nhắm một địch trong 3 ô. Beast Empower nhắm một quái đồng minh trong 3 ô. War Beast Pact và Astral Dominion nhắm quái đồng minh trong 2 hoặc 3 ô, áp dụng quanh quái đã chọn với cùng bán kính. Các phép hỗ trợ còn lại chọn đồng minh trong 2 ô và tác động trong 2 ô quanh mục tiêu.

## AI

Khi game xử lý đòn đánh, phép hoặc kỹ năng đặc biệt của máy, AI mở rộng so sánh chi phí MP, HP còn lại, trạng thái, số mục tiêu và hiệu ứng hiện có. AI giữ lựa chọn di chuyển của game. Nó có thể thay hành động bằng hỗ trợ, ưu tiên cứu đồng minh bị thương, giải trạng thái hoặc tăng sức cho nhóm. Với đòn sát thương, AI dùng mục tiêu địch do game chọn. Nếu không đủ điều kiện, AI giữ hành động gốc. AI không tự tìm đường mới và không có lượt phụ khi đang chờ.

## Phạm vi đã kiểm thử

- DuckStation 0.1-13282-g9630c98ee, CPU Interpreter, RAM 8 MB, GPU Software. Hai CUE đã vào điểm khởi động 0x800A6800, CD_init và ResetGraph.
- Chương trình thử PS-X EXE tạo từ từng BIN chạy trên DuckStation với dữ liệu trận mẫu. Kiểm tra 34 đòn và 12 hỗ trợ cho AI và người chơi, hủy, đổi tâm buff, đổi địch nhận debuff và đường dùng MP của 112 class gốc. Các lệnh tay cầm trong thử nghiệm là dữ liệu mô phỏng. Chương trình tắt hai lời gọi dịch vụ không có môi trường âm thanh và camera, khởi tạo vùng vẽ riêng và kiểm tra qua log TTY.
- verify32.cjs kiểm tra đường gọi lệnh, dữ liệu gốc, khung hình và một số tình huống trên mã R3000. verify.cjs kiểm tra menu tiến hóa.
- Chưa chơi trọn trận từ save chiến dịch. Chưa xác nhận trực quan vị trí bảng trên mọi màn hình, hoạt ảnh hành động thay thế của AI, âm thanh, dự báo sát thương gốc, chuyển đĩa hay lưu/load. Dự báo gốc có thể vẫn tính theo đòn mẫu.

## Build và kiểm tra lại

Dùng .NET SDK 9.0.300, Node.js và Zig 0.13.0 trên Windows. Chuẩn bị hai BIN VH hợp lệ theo Disc.cs. Chạy từ thư mục repo bằng PowerShell.

```powershell
$env:BGE_DIR = 'H:\PSP\BGE VH\BGE VH'
./build-skills.ps1 -z C:\zig\zig.exe
dotnet publish -c Release -o bin/Rise09
dotnet bin/Rise09/BGEEditor.dll --ui-test
dotnet bin/Rise09/BGEEditor.dll --skills obj
# Đặt $dir bằng đường dẫn BGE-Mod-... vừa in
foreach ($i in 1,2) {
  node verify32.cjs "$dir/BGE-Mod-Disc$i.bin" "$dir/Rise-80.skills.json"
  node verify.cjs "$dir/BGE-Mod-Disc$i.bin" full
  ./duck-test.ps1 -disc "$dir/BGE-Mod-Disc$i.bin" -z C:\zig\zig.exe
  Copy-Item obj/duck-test.exe "obj/fixture$i.exe"
}
```

Mở từng fixture bằng **DuckStation** như một PS-X EXE, bật TTY Logging và Log to File. Xem dòng BGE09 PASS trong duckstation.log rồi đóng giả lập. Chương trình thử không có màn hình chơi. Các tệp fixture chứa dữ liệu trích từ bản game cá nhân, chỉ sử dụng cục bộ.
