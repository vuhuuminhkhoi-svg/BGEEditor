# BGE VH · Rise of Darkness 0.5 · Thử nghiệm

Mở Preview.html trong trình duyệt để xem 272 khung được giải mã từ BIN. Chọn class, hành động hoặc bấm từng tư thế. Mở BGEEditor.exe → 34 class + hoạt ảnh nếu muốn xuất lại hai đĩa từ hai BIN gốc của bản VH. Gói 5 class và các chế độ cũ hoạt động riêng. Bản xuất 34 class không dùng thay đổi ở cửa sổ chính.

## Chạy thử

1. Chọn RAM giả lập PS1 8 MB trước khi khởi động game. Bản dựng dùng vùng RAM mở rộng để lưu hình, bảng màu, chuỗi động tác và lệnh đồ họa. Khi phát hiện bộ nhớ 2 MB được ánh xạ lặp, chương trình dùng lại bản 12×12 của 0.4, không có bộ hoạt ảnh mới.
2. Mở BGE-Mod-Disc1.cue. Bắt đầu New Game với thẻ nhớ thử riêng. Không nạp save state cũ. Chọn đúng bộ BIN/CUE khi đổi đĩa. Giữ đĩa và save gốc riêng.
3. Kiểm tra một tướng và một quái. Thử di chuyển rồi đứng yên, nhận sát thương, phản công, về 0 HP và kết thúc trận. Kiểm tra cả hai đĩa và lưu/nạp trước khi chơi lâu. Roster.md liệt kê tên và nhánh chuyển cấp.

## Phạm vi

ID 112–145 có 8 tư thế riêng mỗi class, gồm đứng, lấy đà, ra đòn, hai bước di chuyển, trúng đòn, ngã và nằm xuống. Khi HP về 0, mã vẽ thử chuyển từ trúng đòn sang ngã rồi nằm cho đến lúc game xóa đơn vị. Hướng khác dùng chung bộ khung. Tốc độ trong trình xem mang tính minh họa.

Bản 8 MB nạp từng khung cùng bảng 16 màu vào vùng trống trước khi vẽ. Từ bản 1.7.2 khung không còn cố định 32×32: rộng tới 64, cao tới 48, tối đa 1896 điểm ảnh, chia thành hai phần và đặt ở dải trống dưới vùng hiển thị của VRAM (256,480). Bản ghi 112 class gốc và hình gốc giữ nguyên. Bản mod thay đổi cấu trúc đĩa bản sao, mã khởi động và mã vẽ dùng chung. Đã kiểm tra tĩnh và mô phỏng riêng mã MIPS, chưa thử khởi động BIOS hoặc trận thực tế trên giả lập. Việc chọn động tác, thời điểm chết, vùng nhớ và tải đồ họa có thể khác khi chơi. Chưa có xác nhận tương thích PSP/PBP hay máy PS1 thật.

## Kiểm tra kỹ thuật

Dùng .NET SDK 9, lệnh dotnet publish -c Release -o bin/Battle32. Sao chép các mẫu JSON vào thư mục xuất. Dùng dotnet bin/Battle32/BGEEditor.dll --ui-test, --32-test <thư mục thử> để xuất đĩa, node verify32.cjs <BIN> để mô phỏng đường nạp và vẽ. Dùng node preview.cjs <BIN> Preview.html để tạo lại trình xem từ bản xuất.
