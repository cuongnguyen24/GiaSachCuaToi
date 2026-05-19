# Hướng dẫn chạy GiaSach (local)

Dự án gồm **PostgreSQL** (Docker), **API** (.NET 9), **Web** (Next.js).

---

## 1. Yêu cầu

| Công cụ | Phiên bản gợi ý | Kiểm tra |
|---------|------------------|----------|
| Docker Desktop | Đang chạy | `docker --version` |
| .NET SDK | 9.x | `dotnet --version` |
| Node.js | 18+ (khuyên 20+) | `node --version` |
| npm | Đi kèm Node | `npm --version` |

Cài `dotnet-ef` (chỉ lần đầu):

```powershell
dotnet tool install --global dotnet-ef
```

---

## 2. PostgreSQL bằng Docker

Mở **Docker Desktop**, đợi engine sẵn sàng.

### 2.1. Chạy Postgres

Tại thư mục gốc repo `GiaSachCuaToi`:

```powershell
cd e:\GiaSachCuaToi
```

**Trường hợp A — Máy chưa cài PostgreSQL local (dùng cổng 5432):**

```powershell
docker compose -f deploy\compose\docker-compose.yml up -d postgres
```

Sau đó sửa `apps\api\src\GiaSach.Api\appsettings.Development.json` → `Port=5432` (nếu đang là 5433).

**Trường hợp B — Đã có PostgreSQL trên Windows (thường chiếm cổng 5432):**

Dùng cổng **5433** cho Docker (file `appsettings.Development.json` trong repo đã cấu hình `Port=5433`):

```powershell
$env:POSTGRES_PORT = "5433"
docker compose -f deploy\compose\docker-compose.yml up -d postgres
```

### 2.2. Kiểm tra container

```powershell
docker ps
```

Cần thấy container `giasach-postgres` trạng thái **healthy**.

Dừng Postgres:

```powershell
docker compose -f deploy\compose\docker-compose.yml down
```

---

## 3. Cấu hình môi trường (lần đầu)

### 3.1. Web

```powershell
copy apps\web\.env.example apps\web\.env.local
```

Nội dung mẫu (đã có trong `.env.example`):

```env
NEXT_PUBLIC_API_BASE_URL=http://localhost:5000/api/v1
NEXT_PUBLIC_APP_NAME=Gia sach cua toi
```

### 3.2. API

API dùng `apps\api\src\GiaSach.Api\appsettings.Development.json`.

Đảm bảo `ConnectionStrings:DefaultConnection` khớp Docker:

- Docker cổng **5432** → `Port=5432`
- Docker cổng **5433** → `Port=5433`

---

## 4. Tạo database (lần đầu)

```powershell
cd e:\GiaSachCuaToi\apps\api
dotnet restore GiaSach.slnx
dotnet ef database update --project src\GiaSach.Infrastructure --startup-project src\GiaSach.Api
```

Nếu lỗi kết nối / sai mật khẩu: kiểm tra lại cổng Postgres (5432 vs 5433) và container Docker.

---

## 5. Chạy ứng dụng (mỗi lần dev)

Cần **3 bước** (có thể mở 3 cửa sổ PowerShell).

### Terminal 1 — PostgreSQL (nếu chưa chạy)

```powershell
cd e:\GiaSachCuaToi
$env:POSTGRES_PORT = "5433"
docker compose -f deploy\compose\docker-compose.yml up -d postgres
```

(Bỏ `$env:POSTGRES_PORT` nếu dùng cổng 5432.)

### Terminal 2 — API

```powershell
cd e:\GiaSachCuaToi\apps\api
$env:ASPNETCORE_ENVIRONMENT = "Development"
$env:ASPNETCORE_URLS = "http://localhost:5000"
dotnet run --project src\GiaSach.Api --no-launch-profile
```

Kiểm tra:

| Mục | URL |
|-----|-----|
| Health | http://localhost:5000/api/v1/health |
| Swagger | http://localhost:5000/swagger |

### Terminal 3 — Web

```powershell
cd e:\GiaSachCuaToi\apps\web
npm install
npm run dev
```

Mở trình duyệt: **http://localhost:3000**

---

## 6. Luồng sử dụng nhanh

1. Đăng ký / đăng nhập tại http://localhost:3000/register hoặc `/login`
2. **Books** — thêm sách, upload ảnh bìa
3. **Bookshelf** — xem Cover Flow / 3D Carousel
4. Các trang khác: Analytics, Timeline, Settings

---

## 7. Lỗi thường gặp

### `Network Error` khi đăng nhập / tạo sách

- API chưa chạy hoặc sai cổng → kiểm tra http://localhost:5000/api/v1/health
- Cần **CORS** (API đã bật cho `http://localhost:3000`)

### `password authentication failed` khi `dotnet ef database update`

- Máy có PostgreSQL local trên 5432 nhưng API trỏ nhầm cổng → dùng Docker cổng **5433** hoặc tắt service PostgreSQL Windows

### Ảnh bìa không hiện

- Upload xong cần API phục vụ file tại `/files` (API đã cấu hình static files)
- Thử **Edit** sách và chọn lại ảnh

### `415` khi upload ảnh

- Đã xử lý ở web: không gửi `Content-Type: application/json` cho FormData — pull code mới nhất

### Cổng 5000 bị chiếm

```powershell
Get-NetTCPConnection -LocalPort 5000 -ErrorAction SilentlyContinue | Select-Object OwningProcess
Stop-Process -Id <PID> -Force
```

---

## 8. Tóm tắt lệnh (copy nhanh)

```powershell
# 1) DB
cd e:\GiaSachCuaToi
$env:POSTGRES_PORT = "5433"
docker compose -f deploy\compose\docker-compose.yml up -d postgres

# 2) Migration (lần đầu)
cd apps\api
dotnet restore GiaSach.slnx
dotnet ef database update --project src\GiaSach.Infrastructure --startup-project src\GiaSach.Api

# 3) API (terminal riêng)
$env:ASPNETCORE_ENVIRONMENT = "Development"
$env:ASPNETCORE_URLS = "http://localhost:5000"
dotnet run --project src\GiaSach.Api --no-launch-profile

# 4) Web (terminal riêng)
cd ..\web
copy .env.example .env.local
npm install
npm run dev
```

---

## 9. Cấu trúc thư mục

```text
GiaSachCuaToi/
├── apps/
│   ├── api/          # Backend .NET
│   └── web/          # Frontend Next.js
├── deploy/compose/   # docker-compose Postgres
└── docs/             # Tài liệu
```
