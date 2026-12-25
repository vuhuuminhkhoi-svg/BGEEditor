# Rise of Darkness 0.6 · Bản thử nghiệm

## Dùng trên Windows

Cài .NET Desktop Runtime 9 và mở BGEEditor.exe. Chọn **Skill Editor • 80** ở thanh trên. Nút **34 class + hoạt ảnh** vẫn xuất chế độ v0.5 riêng. Các thay đổi ở bảng chính và ở cửa sổ Evolution không được gộp khi xuất từ Skill Editor.

1. Chọn class hoặc tìm theo ID 112–145, tên class hoặc skill. Mỗi class có một nội tại và một đòn gây sát thương. 12 class phép có thêm một phép hỗ trợ.
2. Bật hoặc tắt từng skill, đổi tên ASCII, MP, mức chính, mức phụ, số lượt, kiểu và màu hoạt ảnh. Tên dùng trong editor và dữ liệu mở rộng. Ý nghĩa các chỉ số phụ thuộc từng skill. Cơ chế, loại và class sở hữu được cố định trong mã. Mô tả là ý tưởng mặc định.
3. **Lưu bộ 80 skill** ghi JSON. **Mở JSON** đọc lại bộ đã lưu. **Đặt lại skill** phục hồi dòng hiện tại. **Xuất 34 class + 80 skill** tạo hai cặp BIN/CUE và bản sao JSON trong thư mục mới. Cần trống ít nhất 1,6 GB. Giữ hai BIN nguồn riêng.
4. Chọn RAM 8 MB trên giả lập hỗ trợ, khởi động lại từ CUE đĩa 1 và dùng save riêng. RAM 2 MB chạy chế độ dự phòng 12×12, không cài mã skill. Tránh nạp save state từ phiên bản khác.

## Cách kích hoạt

- Đòn sát thương tự kích hoạt khi game xử lý một lần đánh trúng địch có sát thương và đủ MP. Có thể kích hoạt khi phản công và tính phí theo lần xử lý từng mục tiêu. Nếu dùng phép gốc, game vẫn có thể tính phí phép gốc riêng. Tắt skill hoặc đặt MP phù hợp nếu muốn giữ MP.
- Hỗ trợ tự áp dụng theo vòng cập nhật trạng thái khi có mục tiêu hợp lệ và đủ MP. Phép giảm chỉ số chọn địch gần nhất trong ba ô. Hỗ trợ có thể tự làm mới, hiệu ứng hỗ trợ mới thay thế nhóm buff trước. Nội tại kích hoạt theo điều kiện riêng.
- Hoạt ảnh dùng 3 khung 32×32 mỗi skill trên đơn vị thi triển. Khi trùng sự kiện, bộ phát giữ thêm một hoạt ảnh chờ. Ba phép triệu hồi dùng bóng linh thú tạm thời, Orochi đại diện Tiamat. Preview.html được giải mã từ BIN, thời gian hiển thị mang tính minh họa.

## Giới hạn cần thử trong trận

Chưa chạy trận thật trên giả lập. Các điểm can thiệp được suy ra từ bản VH. Chưa có menu chọn skill hoặc tên mới trong trận. Đòn nhiều lần gộp sát thương một lần, sát thương lan dùng kết quả mục tiêu chính. Star Step cộng di chuyển tạm thời, chưa mở pha di chuyển thứ hai. Identity Theft dùng hệ số công, Armor Break và Doom Curse dùng hệ số sát thương nhận. Phản phép và độc bổ sung giữ tối thiểu 1 HP. Tầm mở rộng can thiệp vào bước chọn mục tiêu của người chơi, chưa xác nhận AI và mọi bước kiểm tra tầm. Các hiệu ứng có thể ảnh hưởng đơn vị gốc khi tham gia trận có class mới. Bảng skill gốc được giữ nguyên.

## Kiểm tra và build

Dùng Windows, .NET SDK 9.0.300 và Node.js. Chuẩn bị hai BIN VH đúng bản có SHA-256 trong Disc.cs. Đặt biến môi trường BGE_DIR nếu dùng thư mục khác mặc định. Tên tệp theo Disc.FileName. Chạy từ thư mục mã nguồn.

```powershell
$env:BGE_DIR = 'H:\PSP\BGE VH\BGE VH'
dotnet publish -c Release -o bin/Rise06
dotnet bin/Rise06/BGEEditor.dll --ui-test
dotnet bin/Rise06/BGEEditor.dll --skills quick
dotnet bin/Rise06/BGEEditor.dll --skills obj
# Gán $dir bằng đường dẫn BGE-Mod-... vừa in
foreach ($i in 1,2) {
  node verify.cjs "$dir/BGE-Mod-Disc$i.bin" full
  node verify32.cjs "$dir/BGE-Mod-Disc$i.bin" "$dir/Rise-80.skills.json"
}
node preview.cjs "$dir/BGE-Mod-Disc1.bin" bin/Rise06/Preview.html
```

skills.mips là mã mở rộng tự biên dịch từ skills.c, skills.S và skills.ld. Khi sửa mã chiến đấu, chạy `./build-skills.ps1 -z C:\zig\zig.exe` với Zig 0.13.0 rồi publish lại. Trình mô phỏng giới hạn trong verify32.cjs kiểm tra các đường chạy mẫu, khung DMA và bảng gốc. Nó không thay thế kiểm thử toàn bộ trận, AI, chuyển đĩa và lưu game. Khi kiểm tra đĩa gốc, dùng đúng cặp BIN VH tương ứng với hai BIN đã xuất.
