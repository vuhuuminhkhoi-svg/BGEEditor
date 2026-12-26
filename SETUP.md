# Cài đặt Rise of Darkness 1.7.2

Dùng hai đĩa xuất từ **Skill Editor**. Bạn tự chuẩn bị BIOS PS1. Mod cần RAM giả lập 8 MB và hai thẻ nhớ:

| Khe | Dùng cho | Tên trên DuckStation | Tên trên ArkOS |
|---|---|---|---|
| 1 | Save chiến dịch | BGE-Campaign.mcd | Trùng tên game, đuôi .srm |
| 2 | Class Mastery | Rise-Mastery.mcd | duckstation_shared_card_2.mcd |

Tệp .mcd và .srm ở đây cùng định dạng 128 KB, có thể đổi tên qua lại. Luôn sao lưu trước khi ghi đè. Không dùng save state của bản cũ.

## PC với DuckStation

1. Cài DuckStation, chạy một lần để chọn BIOS (đĩa thuộc vùng NTSC-J), rồi đóng lại.
2. Mở thư mục dữ liệu của DuckStation bằng menu Tools → **Open Data Directory**. Bản portable dùng chính thư mục chứa tệp EXE.
3. Chép hai tệp trong thư mục [duckstation](duckstation) vào `gamesettings`: `SLPS-02661.ini` và `SLPS-02662.ini`. Chúng bật RAM 8 MB và gắn hai thẻ, chỉ cho game này. Nếu đã có tệp cùng tên, hãy sao lưu trước.
4. Chép `Rise-Mastery.mcd` vào `memcards`. Nếu có save chiến dịch cũ, chép vào cùng chỗ với tên `BGE-Campaign.mcd`. Nếu không có, DuckStation tạo thẻ mới.
5. Mở `BGE-Mod-Disc1.cue`. Khi game yêu cầu đĩa 2, dùng lệnh đổi đĩa của DuckStation và chọn `BGE-Mod-Disc2.cue`.

Tệp ini cũng áp dụng cho game gốc vì có cùng mã đĩa. Muốn chơi bản gốc với save khác, hãy tạm dời hai tệp này.

## ArkOS với SwanStation

1. Tắt máy, cắm thẻ SD vào PC và mở phân vùng **EASYROMS**. Nếu Windows hỏi Format phân vùng khác, chọn Cancel.
2. Chép game vào thư mục `psx`. Hai BIN cần khoảng 1,5 GB. Kèm hai CUE và tệp `BGE-Mod.m3u` có hai dòng:

   ```text
   BGE-Mod-Disc1.cue
   BGE-Mod-Disc2.cue
   ```

3. Kiểm tra thư mục `bios` có `scph5500.bin`, BIOS mặc định của SwanStation cho game vùng Nhật.
4. Chép `Rise-Mastery.mcd` vào `psx` với tên `duckstation_shared_card_2.mcd`. Nếu có save chiến dịch, chép vào `psx` với tên `BGE-Mod.srm`.
5. Eject thẻ, lắp vào máy. Trong tùy chọn của game, đặt emulator là **retroarch** và core là **swanstation**.
6. Mở game, vào Quick Menu → Core Options:

   | Mục | Tùy chọn | Giá trị |
   |---|---|---|
   | Advanced Settings | Enable 8MB RAM (Dev Console) | Enabled |
   | Port Settings | Memory Card 1 Type | Libretro |
   | Port Settings | Memory Card 2 Type | Shared Between All Games |

7. Thoát hẳn game rồi mở lại. Đổi đĩa bằng Quick Menu → Disc Control.

Nếu Mastery báo Card error, máy có thể lưu save ở thư mục khác. Tìm `duckstation_shared_card_2.mcd` do core tạo rồi chép thẻ Mastery vào đó. PCSX-ReARMed không có tùy chọn RAM 8 MB.

## Kiểm tra

1. Vào một trận, mở lệnh tấn công của Rune Knight. Phải thấy dòng Unique và Ultimate. Nếu chỉ có đòn gốc, RAM 8 MB chưa bật.
2. Nhấn → để vào MASTERY, chọn Save A và xác nhận hai lần. Thoát hẳn game, mở lại, vào trận và chọn Load A.
3. Lưu chiến dịch sang ô mới trong lần thử đầu, giữ nguyên ô cũ.

Đã xác nhận trên DuckStation 0.1-13282: tệp ini nạp được mã mod và gắn thẻ khe 2. Phần ArkOS dựa trên mã nguồn và bản core SwanStation, chưa xác nhận trọn vẹn trên máy.
