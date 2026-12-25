# User Stories — EduHub

Viết ít nhất 5 User Story, đủ 3 vai trò (Sinh viên, Ban CLB, Admin).
Mỗi story có ít nhất 2 tiêu chí nghiệm thu (Given/When/Then hoặc gạch đầu dòng).

## US-01 · Sinh viên: Hủy phiếu đăng ký sự kiện

Là sinh viên đã đăng ký sự kiện nhưng bận đột xuất, tôi muốn hủy phiếu đăng ký của mình, để nhường chỗ cho bạn khác tham gia.

Tiêu chí 1 (Thành công): Given sinh viên có phiếu đăng ký đang ở trạng thái Pending hoặc Confirmed, When sinh viên yêu cầu hủy phiếu, Then trạng thái phiếu chuyển sang Cancelled.
Tiêu chí 2 (Bị chặn): Given phiếu đăng ký đã ở trạng thái Cancelled, When sinh viên tiếp tục yêu cầu hủy lần nữa, Then hệ thống từ chối và báo lỗi không thể hủy phiếu đã hủy.

<!-- TODO: thêm US-02 đến US-05 (hoặc nhiều hơn) -->

US-02 · Sinh viên: Đăng ký tham dự sự kiện

Là sinh viên, tôi muốn đăng ký một sự kiện do CLB tổ chức, để giữ chỗ và được tham gia đúng lịch.

Tiêu chí 1 (Thành công): Given sự kiện vẫn còn chỗ trống (số lượt đăng ký < sức chứa), When sinh viên gửi đăng ký, Then hệ thống tạo phiếu đăng ký mới ở trạng thái Pending.
Tiêu chí 2 (Bị chặn): Given sự kiện đã đủ sức chứa (Capacity), When sinh viên gửi đăng ký thêm, Then hệ thống từ chối và thông báo sự kiện đã hết chỗ.
US-03 · Sinh viên: Hủy phiếu đăng ký sự kiện

Là sinh viên đã đăng ký sự kiện nhưng bận lịch đột xuất, tôi muốn hủy phiếu đăng ký của mình, để nhường lại suất tham gia cho bạn khác.

Tiêu chí 1 (Thành công): Given phiếu đăng ký đang ở trạng thái Pending hoặc Confirmed, When sinh viên thực hiện hủy, Then trạng thái phiếu chuyển sang Cancelled.
Tiêu chí 2 (Bị chặn): Given phiếu đăng ký đã ở trạng thái Cancelled, When sinh viên tiếp tục yêu cầu hủy lần nữa, Then hệ thống từ chối và báo lỗi không thể hủy phiếu đã hủy.
US-04 · Sinh viên: Điểm danh (check-in) tại sự kiện

Là sinh viên đã được xác nhận đăng ký sự kiện, tôi muốn check-in bằng mã QR hoặc thủ công khi đến nơi, để được ghi nhận đã tham dự thực tế.

Tiêu chí 1 (Thành công): Given phiếu đăng ký đang ở trạng thái Confirmed, When sinh viên thực hiện check-in bằng QR hoặc thủ công, Then hệ thống tạo bản ghi CheckIn gắn đúng mã phiếu đăng ký và thời gian điểm danh.
Tiêu chí 2 (Bị chặn): Given phiếu đăng ký còn ở trạng thái Pending hoặc đã Cancelled, When sinh viên thực hiện check-in, Then hệ thống từ chối và báo lỗi chỉ phiếu đã xác nhận mới được check-in.
US-05 · Ban CLB: Tạo sự kiện mới cho CLB

Là thành viên ban chủ nhiệm CLB, tôi muốn tạo một sự kiện mới (trực tiếp hoặc trực tuyến) có giới hạn sức chứa rõ ràng, để chủ động tổ chức và quản lý số lượng sinh viên tham gia.

Tiêu chí 1 (Thành công): Given tiêu đề sự kiện không trống và sức chứa lớn hơn 0, When ban CLB tạo sự kiện gắn với mã CLB (ClubId), Then hệ thống lưu sự kiện với đúng thông tin ngày diễn ra, sức chứa và hình thức tổ chức.
Tiêu chí 2 (Bị chặn): Given tiêu đề để trống hoặc sức chứa ≤ 0, When ban CLB gửi yêu cầu tạo sự kiện, Then hệ thống từ chối và báo lỗi dữ liệu đầu vào không hợp lệ.
US-06 · Ban CLB: Xác nhận phiếu đăng ký và xem báo cáo tham dự

Là thành viên ban tổ chức CLB, tôi muốn xác nhận các phiếu đăng ký hợp lệ và xem báo cáo số lượng đăng ký/check-in, để đánh giá mức độ tham gia của sinh viên sau sự kiện.

Tiêu chí 1 (Thành công): Given sự kiện có danh sách phiếu đăng ký và một số phiếu đã check-in, When ban CLB mở báo cáo tham dự, Then hệ thống hiển thị tổng số đăng ký / sức chứa, số người đã check-in và trạng thái từng người (đã hoặc chưa check-in).
Tiêu chí 2 (Bị chặn): Given một phiếu đăng ký đã ở trạng thái Cancelled, When ban CLB cố xác nhận lại phiếu đó, Then hệ thống từ chối và báo lỗi chỉ phiếu Pending mới được xác nhận.
US-07 · Admin: Ngừng kích hoạt tài khoản thành viên

Là quản trị viên hệ thống, tôi muốn ngừng hoạt động một tài khoản thành viên khi sinh viên tốt nghiệp hoặc vi phạm nội quy, để kiểm soát quyền tham gia nhưng vẫn giữ nguyên dữ liệu lịch sử.

Tiêu chí 1 (Thành công): Given thành viên đang ở trạng thái Active, When Admin thực hiện ngừng hoạt động, Then trạng thái thành viên chuyển sang không hoạt động (IsActive() = false).
Tiêu chí 2 (Bảo toàn dữ liệu): Given thành viên đã từng đăng ký sự kiện trước đó, When Admin ngừng hoạt động thành viên đó, Then toàn bộ lịch sử phiếu đăng ký cũ vẫn được giữ nguyên trong hệ thống.