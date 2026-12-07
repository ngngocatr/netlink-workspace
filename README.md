# NetLink Workspace

Windows Forms project tích hợp TCP calculator, Chat Server/Client và Remote Desktop launcher.

## Mở project

1. Mở `tuan-3/LTM_Tuan_1_2_3.slnx` bằng Visual Studio 2022 hoặc mới hơn.
2. Cài workload `.NET desktop development` và .NET 10 SDK.
3. Build solution bằng `Build > Build Solution`.

## Chức năng

- **Calculation Server**: chạy TCP server cho phép tính và kiểm tra số.
- **Calculation Client**: gửi phép tính hoặc kiểm tra số đến server.
- **Chat Server**: quản lý client kết nối ở cổng mặc định `1308`.
- **Chat Client**: chat riêng, danh sách online và gửi file.
- **Điều khiển Desktop từ xa**: mở Remote Desktop Connection cho máy được phép truy cập.

## Chạy

1. Chạy `LTM_TichHop`.
2. Mở `Calculation Server`, chọn **Khởi động**.
3. Mở `Calculation Client`, nhập số rồi chọn **Tính** hoặc **Kiểm tra số**.
4. Với chat: mở `Chat Server`, sau đó mở một hoặc nhiều cửa sổ `Chat Client`.

## Điều kiện RDP

- Máy đích dùng Windows Pro, Enterprise hoặc Education và đã bật Remote Desktop.
- Tài khoản có quyền Remote Desktop.
- Hai máy cùng LAN hoặc dùng VPN hợp lệ.
- Không mở cổng RDP ra Internet.
- Ứng dụng không lưu mật khẩu.
