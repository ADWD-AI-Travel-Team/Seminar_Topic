# Kế hoạch seminar F5 — TaskManager benchmark

CSC13114 · 23KTPM1 · Kế hoạch rút gọn 5 ngày (08–12/12)

## Mục tiêu và trạng thái protocol

**Câu hỏi nghiên cứu:** Does running multiple AI coding agents in parallel using Git Worktrees reduce development time compared with running the same agents sequentially, and what is the cost in merge conflicts and integration effort?

**BASE_COMMIT:** `395642ebd08b9584c2c8fa0fea7c31768aeec991`

Fixture là ASP.NET Core TaskManager starter. Ba benchmark tasks đã xác định:

- **Agent A:** Users CRUD.
- **Agent B:** Products CRUD.
- **Agent C:** Tasks CRUD và lọc trạng thái.

### Benchmark protocol là gì?

Protocol là bộ quy tắc cố định để mọi lần chạy có thể so sánh và kiểm tra lại: commit bắt đầu, task và acceptance criteria, prompt, agent/model/tool và phiên bản, điều kiện tuần tự/song song, cách tạo worktree, thứ tự merge, lệnh test, định nghĩa chỉ số, cách ghi nhận lỗi và định dạng raw logs.

Hiện đã xác định **nhóm chỉ số**, base commit và các task. Chưa thể xem toàn bộ protocol là đã chốt cho đến khi nhóm quyết định và ghi lại các chi tiết còn thiếu trong ngày 08/12: model/tool/version/settings, prompt và acceptance criteria chính xác, merge order, lệnh kiểm thử và quy tắc đo cụ thể bên dưới.

| Chỉ số đã chọn | Đơn vị/kết quả cần báo cáo | Quy tắc cần chốt trước pilot |
| --- | --- | --- |
| Completion time | Giây; tổng thời gian hoàn thành và tích hợp | Đề xuất: từ lúc task đầu tiên bắt đầu đến khi tích hợp xong và kiểm thử cuối hoàn tất. Chốt chính xác hai mốc thời gian. |
| Merge conflicts | Số xung đột | Chốt đơn vị đếm. Đề xuất: đếm số file conflicted ở từng merge attempt và ghi riêng số merge attempt có xung đột; không gộp file, attempt và conflict hunk thành một số. |
| Integration time | Giây | Đề xuất: từ merge attempt đầu tiên đến khi tất cả thay đổi được tích hợp và conflict resolution hoàn tất; quyết định rõ có tính thời gian chạy test cuối hay không. |
| Test results | `tests_passed`, `tests_total`, và tỷ lệ % | Tính `tests_passed / tests_total * 100` sau tích hợp; giữ số đếm gốc và ghi lỗi test. |

### Điều kiện so sánh cần giữ cố định

- Mỗi điều kiện có ít nhất **5 lần chạy**; pilot không tính vào kết quả chính thức.
- Dùng cùng BASE_COMMIT, task, prompt, agent/model/tool, cấu hình, máy, dependency, test suite và quy trình tích hợp.
- Dùng cùng cách ly worktree ở cả hai điều kiện: baseline chạy lần lượt; experimental chạy đồng thời, mỗi task trong worktree riêng.
- Chốt merge order xác định trước khi chạy chính thức; không bỏ các lần lỗi hoặc thất bại.
- Lưu timestamps, raw output, cấu hình, kết quả merge/test và bằng chứng conflict cho mọi lần chạy trong `results/`.
- Báo cáo median và spread đã chọn trước (min–max là lựa chọn đơn giản), có đơn vị và liên kết số liệu về raw logs.

## Lịch làm việc

| Ngày | Trọng tâm | M1 | M2 | Bàn giao/gate |
| --- | --- | --- | --- | --- |
| **08/12 · Ngày 1** | Chốt protocol | Chốt task, prompt, model/tool/version/settings và cách chạy agents. | Chốt định nghĩa/mốc đo, cách đếm conflict, merge order, test command và raw-log schema; kiểm tra BASE_COMMIT. | Protocol được ghi lại trước khi đo. Nếu còn mục chưa chốt, chưa bắt đầu pilot. |
| **09/12 · Ngày 2** | Pilot | Chạy một lượt sequential và một lượt parallel. | Quan sát, kiểm tra timestamps, merge/conflict evidence, test output và định dạng logs. | Sửa lỗi protocol/script nếu cần; ghi rõ thay đổi; pilot được đánh dấu và loại khỏi kết quả chính thức. Freeze protocol sau pilot. |
| **10/12 · Ngày 3** | Benchmark chính thức — lượt 1–3 | Chủ trì ba lần chạy mỗi điều kiện, theo protocol đã freeze. | Ghi raw output và metadata, kiểm tra mỗi run có đủ logs và bắt đầu đúng BASE_COMMIT. | Ít nhất 3 run/điều kiện được lưu; không sửa prompt hoặc quy tắc giữa các run. |
| **11/12 · Ngày 4** | Benchmark chính thức — lượt 4–5 | Hoàn tất tối thiểu 5 lần chạy mỗi điều kiện. | Đối chiếu số run, timestamps, conflict evidence, test counts và lưu cả run thất bại. | Đạt tối thiểu 5 run/điều kiện hoặc ghi rõ trở ngại và không trình bày thiếu run như kết quả đầy đủ. |
| **12/12 · Ngày 5** | Phân tích và report draft | Tính completion time, integration time, conflicts, test pass rate, median và spread từ raw logs. | Viết report draft; kiểm tra độc lập phép tính và đối chiếu mọi con số với file trong `results/`. | Draft `REPORT.md` và bảng kết quả có thể truy ngược tới từng run. |

### Hoàn thiện và nộp

| Ngày | Việc cần làm |
| --- | --- |
| **13/12 · trước 22:00** | Cùng hoàn thiện `README.md`, `REPORT.md` (tối đa 3 trang), `slides.pdf`, video tối đa 8 phút, `TALK.md`, `AI-LOG.md` và `SELF_ASSESSMENT_REPORT.md`; kiểm tra lệnh benchmark từ clone sạch. M2 đăng bài vote với hashtag `#AWADSeminar23KTPM1`, câu hỏi, headline number có spread và talk link; M1 kiểm tra nội dung và bằng chứng. |
| **14–17/12** | Theo dõi ghép red-team trên Classroom, phản hồi findings bằng evidence, kiểm tra ZIP có `.git` và tên đúng quy định. Nộp chậm nhất **17/12/2026 22:00**. |

## Điều kiện hoàn tất

- [ ] Protocol, prompt, cấu hình, merge order và định nghĩa metric được chốt trước các run chính thức.
- [ ] Có tối thiểu 5 run mỗi điều kiện; mọi run lỗi, timeout hoặc không hợp lệ đều được ghi và giải thích.
- [ ] Mọi số liệu báo cáo có đơn vị, median/spread và đối chiếu được với raw output trong `results/`.
- [ ] README hướng dẫn từ fresh clone tới một lệnh đo; test fixture không bị nhầm là benchmark.
- [ ] Report, slides và self-assessment bằng tiếng Anh; video không quá 8 phút, cả hai thành viên đều trình bày.
- [ ] Repo công khai; ZIP gồm `.git`, đúng mẫu tên; hoàn tất red-team theo lịch được Classroom giao.
