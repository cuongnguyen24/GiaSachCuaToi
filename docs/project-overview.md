GIÁ SÁCH CỦA TÔI (MY BOOKSHELF)

1. Tổng quan dự án

“Giá sách của tôi” là một website quản lý và trưng bày sách cá nhân theo phong cách hiện đại, tối giản và trực quan.

Mục tiêu của hệ thống không chỉ là lưu danh sách sách, mà còn giúp người dùng:

- Theo dõi hành trình đọc
- Ghi nhớ mình đã đọc đến đâu
- Lưu cảm nghĩ sau khi đọc
- Xem lại lịch sử đọc theo thời gian
- Trưng bày thư viện sách cá nhân đẹp mắt như một giá sách thật

Website sẽ có trải nghiệm hiển thị sách theo dạng:

- Kệ sách 3D
- Cover Flow
- Timeline đọc sách
- Grid bookshelf
- Stack/Carousel

Phong cách UI:

- Dark mode
- Minimal
- Smooth animation
- Premium
- Có chiều sâu 3D

2. Mục tiêu chính

Website cần mang lại cảm giác:

- Nhìn giống một thư viện cá nhân thật
- Sách có chiều sâu vật lý
- Người dùng có cảm giác “sưu tầm”
- Đọc sách trở thành trải nghiệm cảm xúc

3. Chức năng chính
   3.1 Authentication

- Features
- Đăng ký
- Đăng nhập
- JWT Authentication
- Refresh Token
- Profile người dùng
  3.2 Quản lý sách
  CRUD Book
  Người dùng có thể:
- Thêm sách
- Sửa sách
- Xóa sách
- Xem chi tiết sách

Thông tin sách
Basic Information

- Id
- Title
- Author
- Description
- Publisher
- PublishYear
- ISBN
- Category
- Language
- TotalPages

Reading Information

- Status
  - WantToRead
  - Reading
  - Completed
  - Paused
  - ReReading
- CurrentPage
- ProgressPercent
- StartedAt
- FinishedAt
- LastReadAt

Personal Review

- Rating (1-5)
- Thoughts
- FavoriteQuote
- MoodAfterReading

  3.3 Upload ảnh bìa sách
  Người dùng upload:

- ảnh bìa sách
  Hệ thống sẽ:
- lưu ảnh gốc
- generate ảnh hiển thị dạng 3D

  3.4 Generate Book 3D
  Yêu cầu
  Từ ảnh bìa:

- tạo cạnh sách (spine)
- tạo shadow
- render góc nhìn nghiêng
  Frontend sử dụng:
- CSS perspective
- transform rotateY
- smooth transition
  Không dùng ThreeJS ở giai đoạn đầu.

  3.5 Reading Notes
  Người dùng có thể:

- ghi chú theo trang
- lưu quote
- lưu cảm nghĩ

  3.6 Reading Sessions
  Hệ thống lưu:

- ngày đọc
- số trang đọc
- thời gian đọc
  Mục đích:
- tạo analytics
- timeline đọc sách

  3.7 Reading Analytics
  Dashboard thống kê:

- Tổng số sách
- Tổng số trang
- Sách đã đọc
- Đang đọc
- Reading streak
- Thể loại đọc nhiều nhất
- Tác giả đọc nhiều nhất

  3.8 Timeline Reading
  Hiển thị sách theo:

- tháng
- năm
- thời gian hoàn thành
  Phong cách:
- timeline
- smooth scroll
- dark minimal

  3.9 Search & Filter
  Tìm kiếm theo:

- tên sách
- tác giả
- thể loại
- trạng thái
  Filter:
- Đã đọc
- Đang đọc
- Muốn đọc
  Sort:
- mới nhất
- rating
- progress

4. Các dạng hiển thị sách
   Website cần hỗ trợ nhiều view mode.

4.1 3D Bookshelf Carousel
Đặc điểm:

- sách hiển thị nghiêng
- có chiều sâu
- animation mượt

  4.2 Cover Flow
  Đặc điểm:

- sách trung tâm nổi bật
- hai bên nghiêng
- scroll ngang

  4.3 Grid Bookshelf
  Đặc điểm:

- nhiều sách
- dễ quản lý

  4.4 Timeline View
  Đặc điểm:

- hiển thị theo thời gian đọc

  4.5 Stack View
  Đặc điểm:

- sách xếp lớp
- có chiều sâu

5. UI/UX Requirements
   UI Style

- Dark mode
- Modern
- Minimal
- Premium
- Smooth animation

UX Requirements

- Animation mượt
- Hover đẹp
- Transition có chiều sâu
- Scroll smooth
- Responsive

6. Frontend Tech Stack
   Framework:

- Next.js
- TypeScript

Styling

- TailwindCSS

Animation

- Framer Motion

State Management

- Zustand

Data Fetching

- TanStack Query
- Axios

7. Backend Tech Stack
   Framework:

- ASP.NET Core Web API
- .NET 9

Architecture

- Clean Architecture

Layers:

- API
- Application
- Domain
- Infrastructure

Database

- PostgreSQL

ORM

- Entity Framework Core

Authentication

- JWT
- Refresh Token

Image Processing

- ImageSharp

8. Database Tables
   Users

- Id
- Email
- PasswordHash
- DisplayName
- Avatar
- CreatedAt

Books

- Id
- UserId
- Title
- Author
- Description
- CoverImage
- SpineImage
- Status
- CurrentPage
- TotalPages
- StartedAt
- FinishedAt
- Rating
- Thoughts
- CreatedAt

ReadingSessions

- Id
- BookId
- FromPage
- ToPage
- ReadAt
- DurationMinutes

Notes

- Id
- BookId
- Page
- Content
- CreatedAt

Quotes

- Id
- BookId
- Page
- Content
- CreatedAt

9. API Requirements
   RESTful APIs
   Ví dụ:
   GET /api/books
   POST /api/books
   PUT /api/books/{id}
   DELETE /api/books/{id}

10. Responsive Design
    Website phải hoạt động tốt trên:

- Desktop
- Tablet
- Mobile

11. Performance Requirements

- Lazy loading images
- Image optimization
- Virtualized list nếu nhiều sách
- Smooth animation 60fps
