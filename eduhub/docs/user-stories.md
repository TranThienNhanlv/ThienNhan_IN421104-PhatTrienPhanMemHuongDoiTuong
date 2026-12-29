# User Stories - EduHub

## US-01 · Sinh viên: huỷ đăng ký sự kiện
Là sinh viên, tôi muốn huỷ phiếu đăng ký khi bận, để nhường chỗ cho bạn khác.
1. Given phiếu Pending hoặc Confirmed và chưa check-in, When tôi huỷ, Then phiếu chuyển thành Cancelled và chỗ được trả lại.
2. Given phiếu đã check-in, When tôi huỷ, Then hệ thống từ chối.

## US-02 · Sinh viên: không bị đăng ký trùng
Là sinh viên, tôi muốn mỗi sự kiện chỉ có một phiếu còn hiệu lực của tôi, để không chiếm hai chỗ.
1. Given tôi đã có phiếu chưa huỷ, When tôi đăng ký lại, Then hệ thống từ chối.
2. Given phiếu cũ của tôi đã huỷ và sự kiện còn chỗ, When tôi đăng ký lại, Then có phiếu Pending mới.

## US-03 · Ban CLB: xác nhận phiếu đăng ký
Là thành viên ban CLB, tôi muốn xác nhận phiếu đang chờ, để chốt danh sách tham dự.
1. Given phiếu Pending, When tôi xác nhận, Then phiếu chuyển thành Confirmed.
2. Given phiếu Cancelled hoặc Confirmed, When tôi xác nhận, Then hệ thống báo lỗi.

## US-04 · Ban CLB: điểm danh bằng QR
Là thành viên ban CLB, tôi muốn điểm danh người tham dự bằng QR, để biết ai có mặt.
1. Given phiếu Confirmed chưa check-in, When tôi quét QR, Then một CheckIn được tạo với phương thức Qr.
2. Given phiếu đã check-in hoặc chưa Confirmed, When tôi quét QR, Then hệ thống từ chối.

## US-05 · Admin: chặn thành viên đã ngừng
Là admin, tôi muốn ngừng một thành viên, để người đó không đăng ký mới được.
1. Given thành viên đã bị ngừng, When người đó đăng ký sự kiện hoặc tham gia CLB, Then hệ thống từ chối.
2. Given thành viên có phiếu cũ, When tôi ngừng người đó, Then các phiếu cũ vẫn được giữ.

## US-06 · Admin: dữ liệu thành viên hợp lệ
Là admin, tôi muốn hệ thống kiểm tra thông tin khi tạo thành viên, để danh sách không có dữ liệu rác.
1. Given email không có ký tự @, When tạo thành viên, Then hệ thống báo lỗi.
2. Given tên hoặc mã số sinh viên trống, When tạo thành viên, Then hệ thống báo lỗi.
