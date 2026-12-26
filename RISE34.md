# Rise of Darkness · BGE VH 0.4 thử nghiệm

Mở BGEEditor.exe → **34 class + hoạt ảnh**. Chọn một dòng để xem chuyển động dựng từ ba ảnh nguồn. Nút xuất trong cửa sổ này luôn tạo đủ ID 112–145 từ hai BIN VH gốc. Cần ít nhất 1,6 GB. Chế độ này độc lập với các bảng chỉnh số, gói 5 class và cơ chế thay thế cũ. Giữ Rise.png, Windup.png, Strike.png và các tệp đi kèm bên cạnh EXE.

Mở BGE-Mod-Disc1.cue đã xuất bằng giả lập PS1. Dùng thẻ nhớ riêng, bắt đầu New Game, không nạp save hoặc save state của bản khác. Thử một tướng và một quái trước khi chơi lâu. Kiểm tra danh sách chuyển cấp khi dưới và đủ cấp, chiêu đánh thường, đòn phản công, kết thúc trận, lưu và nạp lại. Nếu gặp lỗi hãy quay về đĩa và save gốc. Không thay đổi PBP.

## Tướng

| ID | Class mới | Từ | Cấp |
|---|---|---|---|
|112|Royal Knight|Paladin|30|
|113|Dark Knight|Black Knight|30|
|114|Daimyo|Shogun|30|
|115|Brigand|Berserker|10|
|116|Griff Rider|Brigand|30|
|117|Sword Master|Champion|30|
|118|Assassin|Shadow Master|30|
|119|Lycanthrope|Guardian|30|
|120|Pipe|Cardinal|30|
|121|Gunner|Artemis|30|
|122|Pegasus Knight|Valkyrie|30|
|123|Summoner|Cleric|10|
|124|High Summoner|Summoner|20|
|125|Arch Summoner|High Summoner|30|
|126|Rogue|Ranger|10|
|127|Shooting Star|Archer|20|

## Quái

| ID | Class mới | Từ | Cấp |
|---|---|---|---|
|128|Komodo|Lizard Man|10|
|129|Minotaur|Giant|10|
|130|Doppelganger|Vampire|20|
|131|Champion Centaur|High Centaur|20|
|132|Centaur Warchief|High Centaur|20|
|133|Twin Head Wyvern|Couatl|20|
|134|Holy Pegasus|Pegasus|20|
|135|Darkness|Nightmare|20|
|136|Ceberus|Fenrir|20|
|137|King Scorpion|Death Needle|20|
|138|Carnivore|Maneater|20|
|139|Queenbird|Phoenix|20|
|140|Master Jinn|Djinni, Efreet, Marid, Dao hoặc Shaitan|20|
|141|Orochi|Tiamat|20|
|142|Dryst|Fairy|20|
|143|Godgriff|Holy Griffin|20|
|144|Darkgriff|Griffin|10|
|145|Devilgriff|Darkgriff|20|

## Phạm vi

Tên và ý tưởng lấy theo hai ảnh. Các đường mở khóa, cấp và chỉ số là cấu hình thử. Mỗi class kế thừa kỹ năng của mẫu, cộng 10 DEF và tăng một bậc đến tối đa bậc 3 trong dữ liệu. Không thêm cơ chế phép triệu hồi, vật phẩm hay điều kiện khóa mới. Các nhánh cũ của cùng quái dùng chung ngưỡng cấp.

Mỗi class có bộ đứng, lấy đà và ra đòn riêng. Khi đánh, chuỗi chạy lấy đà → ra đòn → thu đòn → về đứng. Các hướng và kỹ năng của cùng class dùng chung chuỗi. Chưa có bộ đi bộ, trúng đòn, tử trận hay hiệu ứng riêng từng phép. Dữ liệu ảnh được đóng gói 12×12 vào SPR.BIN và dùng bảng màu mẫu. ACT.BIN giữ nguyên. Hình trong game có thể khác bản xem trước.

Kiểm tra đã thực hiện gồm dữ liệu trên hai đĩa, tính toàn vẹn sector, so sánh bảng cũ và mô phỏng mã menu. Chưa xác minh trên giả lập. Có rủi ro về giới hạn ID trong các hệ thống khác, vùng nhớ khi chạy, ghi save, màu, hoạt ảnh và xử lý đòn đánh.

## Kiểm tra lại

Với SDK .NET 9, biên dịch bằng dotnet publish -c Release -o bin/Rise34 rồi sao chép các mẫu JSON vào thư mục xuất. Dùng dotnet bin/Rise34/BGEEditor.dll --all-test quick để kiểm tra dữ liệu, --ui-test cho giao diện. Thay quick bằng đường dẫn thư mục thử để xuất và đọc lại hai đĩa. Chạy node verify.cjs <đường-dẫn-BIN> full cho mỗi BIN.
