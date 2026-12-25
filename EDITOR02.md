# BGE VH · Rise Editor 0.2

Mở bin/RiseEditor/BGEEditor.exe với .NET Desktop Runtime 9. Giữ file TXT và JSON cạnh EXE. Editor dùng hai BIN gốc ở H:\PSP\BGE VH\BGE VH. Khi xuất, chọn nơi còn ít nhất 1,6 GB. Thử bằng Disc1.cue mới và save riêng. PBP không thay đổi.

## Thử nhanh

- Mở mod → Rise-Branches.json. Bản này giữ tên và ID gốc. Dragon lên Fire Drake ở cấp 10. Fire Drake có ba đích Bahamut, Salamander, Fafnir ở cấp 20. Couatl mất đường lên Bahamut. Lizard Guard, Titan, Gigantes, Seraph và Succubus có thêm đích thông qua lên cấp. Các cấp là đề xuất, biểu tượng bình chưa được triển khai thành yêu cầu vật phẩm.
- Mở mod → Rise-Variants.json để thử riêng Paladin → Royal Knight cấp 30 và Pegasus → Holy Pegasus cấp 20. Mẫu này thay Black Knight (7) và Silver Dragon (83) trên toàn bộ bản mod. Royal Knight dùng chỉ số Paladin với DEF 148. Holy Pegasus dùng mẫu Pegasus. Dragon không còn lên Silver Dragon, Fire Drake có ba đích. Hai JSON là hai dự án riêng.
- Chọn Evolution / Class Expansion, chọn dòng có dấu + hoặc ◆ để xem. ID quái 44–102 cho phép đặt lại danh sách thường với tối đa 5 đích hoặc để trống. ID tướng 0–35 có thể thêm một lựa chọn theo cấp và class hiện tại. Chọn tên từ danh sách ý tưởng hoặc gõ tên ASCII, chọn mẫu rồi áp dụng biến thể. Mẫu lấy dữ liệu đĩa gốc. Bấm áp dụng riêng cho từng phần trước khi đổi dòng. Dùng nút bỏ nhánh hoặc bỏ biến thể để hủy. Ctrl+Z chỉ áp dụng cho ô số.
- Xem sơ đồ để đối chiếu hai ảnh gốc. Màu tím là ghép tên dự kiến, sơ đồ tĩnh không thể hiện các chỉnh sửa của dự án. Chỉ những nhánh và biến thể đã áp dụng mới được xuất.
- Lưu mod JSON trước khi xuất. Định dạng mới gồm Edits, Routes, Classes. Vẫn đọc được JSON chỉnh số của bản 0.1.

## Giới hạn thử nghiệm

Game có 112 bản ghi class. Tối đa 16 biến thể dùng lại ID, giữ con trỏ đồ họa và thông tin nghề của ID đích, lấy byte 4–31 cùng tăng trưởng của mẫu. Chỉ số chỉnh tay được ưu tiên. Chọn mẫu có hoạt ảnh và loại vũ khí tương thích. Không có sprite mới, ID mới độc lập, phép triệu hồi riêng của Summoner hay điều kiện khóa mới. Các đường lên nghề cũ, vật phẩm, AI và sự kiện có thể vẫn dùng ID bị thay thế.

Bản xuất thay đổi mã menu trên cả hai BIN nếu có Routes. Phần mở rộng dùng các vùng trống tại địa chỉ RAM 0x80015000 và 0x800154F0. Đã kiểm tra dữ liệu tĩnh và mô phỏng riêng menu. Chưa xác nhận vùng nhớ lúc chơi, hiển thị tên dài, hành vi sau chuyển nghề hoặc chiến đấu. Có thể treo game. Giữ save thử riêng.

## Kiểm thử

Trong thư mục BGEEditor chạy dotnet publish -c Release -o bin/RiseEditor rồi sao chép các file JSON mẫu vào thư mục xuất. Chạy dotnet bin/RiseEditor/BGEEditor.dll --ui-test và dotnet bin/RiseEditor/BGEEditor.dll --test quick. Thay quick bằng obj để xuất dữ liệu thử, rồi chạy node verify.cjs với đường dẫn BIN thử. Tệp thử có thay đổi bổ sung phục vụ kiểm tra, không dùng để chơi.
