# BGE VH · Class mới 112+ · 0.3 thử nghiệm

Mở BGEEditor.exe rồi bấm **Class mới 112+** ở hàng trên. Dùng hai BIN gốc của bản VH đã kiểm tra. Các nút Evolution / Class Expansion và Xuất 2 đĩa ở cửa sổ chính là công cụ 0.2 cũ có thể dùng lại ID. Để giữ nguyên class gốc, dùng nút xuất bên trong cửa sổ Class mới 112+.

1. Chọn 1–5 mẫu liên tục từ trên xuống. 34 lựa chọn lấy cảm hứng từ hai ảnh Rise of Darkness. ID 112–116 phụ thuộc thứ tự trong gói. Không đổi thứ tự nếu tiếp tục cùng save.
2. Chọn nguồn chuyển cấp, cấp yêu cầu và DEF. Các chỉ số còn lại lấy theo mẫu ghi ở cột cuối. Với tướng, chỉ thêm một đích cho mỗi nghề. Với quái, các đích thường cùng dùng một ngưỡng cấp, tối đa năm đích kể cả đích gốc. Một số nhánh vốn có thể phụ thuộc vật phẩm. Bản này dùng ngưỡng cấp riêng cho nhánh mới, không thêm vật phẩm, khóa, phép triệu hồi hoặc điều kiện sự kiện.
3. Lưu gói .rise.json và xuất vào nơi còn ít nhất 1,6 GB. Mỗi lần xuất dùng BIN gốc và gói đang chọn, không nhập các thay đổi ở cửa sổ chính. Khi xuất thành công, mở BGE-Mod-Disc1.cue bằng giả lập và thử New Game với thẻ nhớ riêng. Không dùng chung save với bản khác. Nếu bị treo hoặc hiển thị sai, quay về cặp BIN/CUE cũ và save cũ. Không thay đổi PBP.
4. Demo.rise.json trùng với gói mặc định. ID 112 Royal Knight từ Paladin cấp 30, 113 Dark Knight từ Black Knight cấp 30, 114 Holy Pegasus từ Pegasus cấp 20, 115 Darkness từ Nightmare cấp 20, 116 Doppelganger từ Vampire cấp 20. Tên, DEF, ngưỡng cấp và cách ghép mẫu là lựa chọn thử nghiệm.

## Cách hoạt động và giới hạn

Giữ nguyên 112 bản ghi class và các điểm ảnh sprite đã sử dụng. Di chuyển bảng triệu hồi, tăng trưởng và tra nghề, cập nhật các tham chiếu đã tìm thấy rồi thêm bản ghi class 48 byte, tên, bảng chuyển cấp và con trỏ khung đứng. Dữ liệu bổ sung sử dụng khoảng trống trong chương trình gốc. Chưa kiểm chứng khi chạy game có thành phần khác dùng chung các vùng này hay không.

Rise.png là atlas được tạo theo ảnh tham khảo. Editor hiển thị ảnh nguồn. Khi xuất, năm vùng trống 32×32 của SPR.BIN được dùng để lưu sprite 4 bit dùng bảng màu theo mẫu. Hình và màu trong game có thể khác. Khung đứng có dữ liệu riêng. Các động tác khác dùng lại dữ liệu mẫu, ACT.BIN giữ nguyên. Có thể gặp lỗi do giới hạn ID, bộ nhớ, bảng màu hoặc hoạt ảnh. Chưa thử trên giả lập, bao gồm chuyển nghề thực, giao chiến và lưu/nạp.

Kiểm thử với .NET 9 bằng dotnet bin/NewClasses/BGEEditor.dll --ui-test và --new-test quick. Thay quick bằng đường dẫn thư mục thử để xuất gói mặc định. Chạy node verify.cjs <đường-dẫn-BIN> independent để mô phỏng phần menu của gói mặc định. Khi biên dịch lại, sao chép các mẫu JSON vào thư mục chứa EXE.
