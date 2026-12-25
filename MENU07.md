# Rise of Darkness 0.7 · Menu active skill

## Chạy thử

Mở BGE-Mod-Disc1.cue của v0.7 bằng giả lập PS1 hỗ trợ RAM 8 MB. Bật 8 MB trước khi khởi động đĩa, dùng save riêng và tránh nạp save state cũ. RAM 2 MB dùng chế độ dự phòng, không có menu mới.

Trong trận, chọn **Tấn công** với một đơn vị ID 112–145 để mở **ACTIVE SKILL**. Dùng **↑ / ↓**, nút xác nhận và nút hủy theo thiết lập của game. Hàng đầu hiển thị MP hiện tại. Mỗi skill ghi số MP cần dùng sau giảm phí. Tên trong trận dùng tối đa 22 ký tự ASCII.

| Lựa chọn | Cách dùng |
|---|---|
| Normal attack | Mở danh sách đòn gốc, hiện khi có ít nhất một đòn khả dụng. |
| Skill sát thương | Chọn skill, chọn ô địch rồi xác nhận trong giao diện gốc. Chỉ trừ MP một lần khi đòn trúng và gây sát thương. |
| Skill hỗ trợ | Xem nhóm mục tiêu và bán kính. Xác nhận lần đầu để hiện “Confirm and end action”. Xác nhận lần nữa để thi triển và kết thúc hành động. Hủy để quay lại menu. |
| Not enough MP / No target | Chưa đủ MP hoặc không có mục tiêu hỗ trợ hợp lệ. Không mất lượt hoặc MP. |

- Phép hỗ trợ tự tìm mục tiêu theo thiết kế. Identity Theft, Eternal Fear và Doom Curse chọn địch gần nhất trong 3 ô. Beast Empower chọn quái đồng minh gần nhất trong 3 ô. Các phép còn lại tác động theo vùng quanh người dùng. Không có con trỏ chọn từng đồng minh.
- Đòn sát thương dùng quy trình đánh trúng của game. Phép tấn công có tầm tối thiểu 3 ô. Với Master Jinn, khi danh sách đòn trống, menu mượn thông số chọn mục tiêu của đòn 0x39 trong bộ nhớ tạm. Bảng đòn gốc giữ nguyên.
- Nội tại tự kích hoạt. Đánh thường, phản công, AI và cập nhật lượt không tự dùng active skill mới. Tắt cả hai active trong editor sẽ bỏ qua menu mới của class đó.

## Xuất lại đĩa

Trong BGEEditor.exe chọn **Skill Editor • 80 / Menu** và **Xuất 34 class + 80 skill**. Có thể mở lại cấu hình JSON v0.6. Các chế độ khác, bao gồm nút “34 class + hoạt ảnh”, xuất riêng. Chọn thư mục trống ít nhất 1,6 GB. Hai BIN VH gốc dùng làm đầu vào. Preview.html minh họa các hoạt ảnh từ đĩa.

## Kiểm tra

Mã menu ở menu.h, các điểm gọi ở skills.S và Battle32.cs. Biên dịch lại skills.mips với Zig 0.13.0 khi sửa mã MIPS. Dùng .NET SDK 9.0.300 và Node.js trên Windows.

```powershell
$env:BGE_DIR = 'H:\PSP\BGE VH\BGE VH'
./build-skills.ps1 -z C:\zig\zig.exe
dotnet publish -c Release -o bin/Rise07
dotnet bin/Rise07/BGEEditor.dll --ui-test
dotnet bin/Rise07/BGEEditor.dll --skills obj
# Gán $dir bằng thư mục BGE-Mod-... vừa xuất
foreach ($i in 1,2) {
  node verify32.cjs "$dir/BGE-Mod-Disc$i.bin" "$dir/Rise-80.skills.json"
  node verify.cjs "$dir/BGE-Mod-Disc$i.bin" full
}
```

Đã mô phỏng các đoạn mã R3000 từ hai BIN, bao gồm thao tác menu, lệnh vẽ ký tự, sát thương, hỗ trợ và đối chiếu bảng gốc. Các phép thử dựng trạng thái trận mẫu và tách riêng bước chọn mục tiêu khỏi bước xác nhận. Chưa kiểm tra toàn trận trên giả lập, bố cục thực tế, phản hồi tay cầm, AI, lưu game và chuyển đĩa. Khung dự báo sát thương của game có thể vẫn dùng thông số đòn mẫu.
