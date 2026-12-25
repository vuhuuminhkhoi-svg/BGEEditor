# Rise of Darkness 1.2 – 1.7 · Unique Skill, Rune Gauge và Ultimate

Bản thử nghiệm cho BGE VH. Cần DuckStation với RAM **8 MB (Forced)**. Chế độ 2 MB chỉ chạy dự phòng và không có các tính năng này. Cách gắn thẻ Mastery và nạp tiến trình giữ như [bản 1.1](MASTERY11.md).

## Trong trận

Mở lệnh tấn công của Rune Knight hoặc quái cấp cuối. Dùng ↑ ↓ để chọn dòng, → để vào MASTERY.

| Dòng | Ai có | Chi phí |
|---|---|---|
| Đòn thường | Tất cả | Không |
| Active, Support | Class 112–145 | MP |
| Unique | 114 Rune Knight | MP |
| Ultimate | 114 Rune Knight và 33 quái cấp cuối | 100% Rune Gauge |

- **Unique** gắn với tướng, không đổi khi chuyển class.
- **Ultimate** của sáu vị vua dùng được từ đầu. Tướng khác cần cấp 10. Quái cần ở class cuối của nhánh tiến hóa.
- Ultimate không thể trượt hay bị né. Nếu đòn không diễn ra, gauge được giữ lại.
- Đòn lan gây 75% sát thương lên mục tiêu phụ. Đồng minh không bị trúng.
- Tướng thuộc class gốc nay mở menu này trước. Chọn đòn thường để vào danh sách đòn gốc.

## Rune Gauge

Gauge bắt đầu từ 0 mỗi lần triển khai, tối đa 100, không lưu vào thẻ. Sáu vị vua nạp nhanh hơn 25%.

| Sự kiện | Gauge |
|---|---|
| Bắt đầu lượt | 6 |
| Đánh trúng, dùng phép gốc | 10 |
| Dùng Support hoặc Unique | 12 |
| Bị đánh | 6, cộng tối đa 30 theo phần HP mất |
| Bị trúng đòn lan | 6 |
| Hạ mục tiêu | 15 |

Đòn Ultimate không tự nạp lại gauge cho người dùng.

## AI

AI so sánh đòn gốc, skill class, Unique và Ultimate trên cùng thang điểm. Nó ưu tiên hạ gục, nhắm tướng, đánh cụm và cứu đồng minh sắp chết. Gauge đầy được giữ lại nếu trước mặt chỉ có một quái còn khỏe. AI vẫn di chuyển theo logic gốc.

## Hoạt ảnh

Có tám kiểu: Holy, Dark, Flame, Frost, Thunder, Blade, Star và Life. Ultimate dùng sáu khung 64×64, Unique dùng ba khung 32×32. Hiệu ứng cộng sáng lên người dùng và mọi mục tiêu, kể cả sprite gốc.

## Chỉnh sửa

Trong **Skill Editor** chọn **Unique / Ultimate…** để sửa tên, loại, vùng, sức mạnh, hiệu ứng, MP và hoạt ảnh. Lưu và mở bằng Rise-Arts.json. Danh sách mặc định nằm trong [Arts.txt](Arts.txt). Mỗi kỹ năng mặc định có ngân sách điểm: MP của Unique và sức mạnh của Ultimate được tính từ ngân sách này. Bản build kiểm tra để không kỹ năng nào lệch nhóm. Giá trị tự chỉnh chỉ bị giới hạn theo khoảng hợp lệ.

## Tương thích

- Thẻ Mastery RDM1 của bản 1.0 và 1.1 dùng tiếp được, định dạng không đổi.
- Rise-80.skills.json của bản 1.1 mở được.
- Mod không ghi thêm gì vào save chiến dịch.
- **Không** dùng save state của bản cũ vì mã và bộ nhớ đã dời chỗ. Hãy khởi động lại từ CUE và nạp save thẻ nhớ.

## Đã kiểm thử

Trên cả hai đĩa:

- Mô phỏng R3000: 261 kỹ năng, menu, chi phí, hủy, trượt, đòn lan, gauge, AI, hoạt ảnh và các chức năng cũ.
- DuckStation: khởi động CUE, dùng lần lượt 114 Unique và 147 Ultimate, lưu và nạp thẻ, đọc lại ảnh hiệu ứng từ GPU.
- DuckStation: 19 trận dựng sẵn mỗi đĩa, mỗi trận 16 quân do AI điều khiển, lần lượt đủ 114 tướng. Không có bước di chuyển.
- Thẻ do bản 1.1 ghi được nạp đúng XP và ô kế thừa (chạy với đĩa 1).

**Chưa kiểm thử:** chơi chiến dịch từ đầu đến cuối, nạp save chiến dịch thật và chạy trên máy PS1 thật. Cân bằng dựa trên ngân sách điểm và trận mẫu, chưa có dữ liệu từ người chơi.

## Build và kiểm thử

Các bước build, verify32 và verify giống [bản 1.1](MASTERY11.md#build-và-kiểm-thử). verify32 tự đọc Rise-Arts.json cạnh Rise-80.skills.json. duck-test.ps1 có ba chế độ:

```powershell
./duck-test.ps1 -disc $bin -z $zig            # kỹ năng và thẻ, cần thẻ thử ở khe 2
./duck-test.ps1 -disc $bin -z $zig -scenes    # in ảnh hiệu ứng ra TTY
./duck-test.ps1 -disc $bin -z $zig -battles   # AI tự đánh 19 trận
```

Mỗi lần chạy ghi đè obj/duck-test.exe. Kết quả cần có là dòng RISE PASS.
