# Kế hoạch seminar F5

CSC13114 · 23KTPM1 · Nhóm hai thành viên

Thiết kế đề xuất dùng một HTTP API nhỏ viết bằng Python. So sánh hai lịch chạy agent, tuần tự và song song, với một nhánh và một worktree riêng cho mỗi agent trong cả hai lịch. Đo thời gian từ lúc tạo worktree đến khi tích hợp xong và test đạt, số tệp xung đột trên mỗi lượt và thời gian xử lý xung đột. Dùng hai kịch bản sửa tệp riêng và sửa cùng một đoạn đăng ký route. [Thiết kế phép đo](README.md)

## Phân công

| Người phụ trách | Việc cần làm | Bàn giao |
| --- | --- | --- |
| Thành viên 1 | Học và demo `git worktree add/list/remove`, cách merge và xử lý xung đột. Tạo hai fixture từ API mẫu, viết yêu cầu cho hai endpoint và test độc lập cho từng endpoint cùng với test tích hợp. Chạy các phiên agent theo yêu cầu đã chốt, kiểm tra diff và lưu patch, phản hồi gốc, thời lượng. | Fixture, test, prompt, bản ghi và patch có mã định danh. Phần phương pháp trong `REPORT.md`. Đăng ký F5 và nộp Classroom. |
| Thành viên 2 | Đọc rubric về khả năng chạy lại và đối chiếu cách đếm tệp xung đột với tài liệu Git. Viết `scripts/measure.py` để dựng worktree, chạy hai lịch, ghi kết quả merge, giải quyết xung đột dự kiến và chạy test. Tổng hợp theo cặp, viết phần kết quả, khuyến nghị và giới hạn. | Script, log `results/`, bảng số liệu có ID đối chiếu, `slides.pdf`, `TALK.md` và bản nháp `SELF_ASSESSMENT_REPORT.md`. |
| Cả hai | Chốt cách thu dữ liệu, chi phí nếu dùng API trả phí và cách xử lý xung đột trước khi đo. Cập nhật phần mình dùng AI trong `AI-LOG.md`. Kiểm tra chéo từ một clone mới. Mỗi người trình bày một phần và cùng thực hiện red-team. | Bộ nộp đã kiểm tra cùng nhau. Thành viên 2 mở issue red-team, Thành viên 1 kiểm tra lệnh, số liệu và bằng chứng. |

### Điểm bàn giao

- Thành viên 1 cung cấp mỗi bản ghi với mã kịch bản, mã cặp, mã commit fixture, prompt, phiên bản công cụ và model, thời lượng mỗi tác vụ và đường dẫn patch. Raw output phải đủ để kiểm tra patch và thời lượng. Kiểm tra thông tin nhạy cảm trước khi công khai.
- Thành viên 2 có thể viết script song song bằng một cặp mẫu. Khi nhận dữ liệu, xác minh hai nhánh xuất phát từ cùng fixture, patch áp dụng được và test tích hợp đi qua đúng cả hai endpoint. Tạo bản sao tạm mới cho mỗi lượt và dùng một quy trình xử lý xung đột đã chốt cho cả hai lịch.
- Chạy thử một cặp mỗi kịch bản trước khi thu số liệu chính thức. Kiểm tra mốc bắt đầu và kết thúc, log trước khi xử lý xung đột và trường hợp lỗi Git không phải xung đột. Mục tiêu chính thức là ít nhất năm cặp chạy mỗi kịch bản. Nếu bị giới hạn thời gian hoặc chi phí, ghi rõ lý do, số lần thực tế và mọi lượt lỗi.
- Thành viên 1 chạy đúng lệnh trong README trên clone sạch. Thành viên 2 đối chiếu số liệu trên slide và báo cáo với log, ghi rõ đơn vị, trung vị, min–max và giới hạn của việc dùng thời lượng đã ghi.

## Lịch đề xuất

| Mốc (giờ Việt Nam) | Việc cần hoàn thành |
| --- | --- |
| 07/12/2026 | Chốt câu hỏi, fixture, prompt, cách đo và công cụ. Điền MSSV vào dòng F5 hoặc dòng Extra trên bảng đăng ký trước khi nộp. |
| 08–09/12 | Thành viên 1 xây fixture, test và thu cặp mẫu. Thành viên 2 làm script replay và định dạng log. |
| 10–11/12 | Chạy thử, sửa lỗi phương pháp, thu bản ghi và chạy đủ các cặp đo. Giữ đầu ra thô của mọi lượt được báo cáo. |
| 12/12 | Viết báo cáo, làm slide, đối chiếu số liệu, thử lại trên clone sạch và ghi hình bài nói. |
| 13/12 trước 22:00 | Mốc mục tiêu nếu nhóm muốn tham gia lượt bình chọn cuối. Nộp Classroom và đăng bài trong nhóm Facebook AWAD FIT HCMUS với hashtag `#AWADSeminar23KTPM1`, tiêu đề, câu hỏi, một con số tiêu biểu và link video. |
| 17/12 lúc 22:00 | Hạn nộp chính thức. Thành viên 1 nộp từ tài khoản email sinh viên. |
| Theo lịch Classroom | Kiểm tra cặp red-team ngày 14/12 nếu nộp trước mốc bình chọn cuối, hoặc ngày 18/12 nếu nộp sau. Nộp issue trong 7 ngày, trước 22:00 ngày 21/12 hoặc 25/12 tương ứng. Nếu được chọn, trình bày ngày 18/12 trong 10 phút và dành 5 phút hỏi đáp. |

## Kiểm tra trước khi nộp

- [ ] Repo GitHub công khai. Zip chứa cả `.git`, tên theo mẫu hai thành viên `<MSSV1>-<MSSV2>_<tổng điểm>.zip`, với MSSV xếp tăng dần.
- [ ] `README.md` bằng tiếng Anh có từng bước từ clone mới đến lệnh đo. Lệnh in số liệu, ghi log vào `results/` và chạy được không cần key. Với API trả phí, đặt giới hạn chi tiêu khi thu bản ghi và lưu phản hồi gốc để replay.
- [ ] `REPORT.md` bằng tiếng Anh, tối đa ba trang, có link repo ở dòng đầu. Nêu thiết lập, phiên bản, biến giữ cố định, số liệu và độ phân tán, chi phí hoặc đánh đổi, khi nào không nên dùng và giới hạn. Trích nguồn chính thức và ngày đọc cho các thông tin kỹ thuật liên quan.
- [ ] `slides.pdf` bằng tiếng Anh và `TALK.md` có link video ai có link cũng xem được. Video tối đa 8 phút, có câu hỏi, demo hoặc log, số liệu kèm độ phân tán và khuyến nghị. Cả hai thành viên đều nói. Phần nói có thể bằng tiếng Việt.
- [ ] `AI-LOG.md` ghi công cụ, phần được hỗ trợ, các mục Changed / Rejected thực tế và cách nhóm phát hiện ít nhất một sai sót của AI.
- [ ] `SELF_ASSESSMENT_REPORT.md` bằng tiếng Anh và dùng mẫu trên Classroom. Mỗi tiêu chí có điểm và bằng chứng, thêm đoạn về phần chưa làm được. Đối chiếu tổng điểm với tên zip.
- [ ] Sau khi được ghép, mở issue `[red-team] <MSSV>` trên repo được giao. Ghi lệnh đã chạy, so sánh số của hai nhóm và nêu ít nhất một phát hiện có bằng chứng.
