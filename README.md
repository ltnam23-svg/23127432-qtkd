# QTKD — Phase 2 · Tuần 05

**MSSV:** 23127432

Bài thực hành xây dựng nền tảng hệ thống Quản trị Kinh doanh (QTKD) bằng
**ASP.NET Core Web API + Entity Framework Core + PostgreSQL**.

Tuần 05 hoàn thành phần nền:

- Solution 3 tầng: `QTKD.Domain`, `QTKD.Infrastructure`, `QTKD.Api`.
- Entity `Customer`, `Contract`, `PriceList`, `PriceItem` và quan hệ giữa chúng.
- `QtkdDbContext`, migration `InitialCreate`, dữ liệu mẫu.
- API đọc dữ liệu: `GET /api/customers`, `GET /api/contracts/{id}`.
- Swagger UI để thử API.

> Phạm vi tuần 05 **chỉ gồm đọc dữ liệu**. Các chức năng tạo/sửa/gửi trình duyệt
> và kiểm thử tự động thuộc tuần 06–07, sẽ bổ sung trên chính mã nguồn này.

## 1. Công nghệ và yêu cầu

| Thành phần | Phiên bản đã dùng |
|---|---|
| .NET SDK | 10.0.402 |
| ASP.NET Core | 10.0 |
| Entity Framework Core | 10.0.15 |
| Npgsql EF Core Provider | 10.0.4 |
| PostgreSQL | 18 |
| Swashbuckle (Swagger) | 10.3.1 |

Cần cài thêm công cụ EF Core CLI:

```bash
dotnet tool install --global dotnet-ef --version 10.0.15
dotnet ef --version
```

## 2. Cấu trúc solution

```text
QTKD/
├─ QTKD.slnx
├─ src/
│  ├─ QTKD.Domain/                 # Entity + enum, không phụ thuộc EF
│  │  ├─ Entities/
│  │  └─ Enums/
│  ├─ QTKD.Infrastructure/         # EF Core, DbContext, cấu hình bảng, migration
│  │  └─ Persistence/
│  │     ├─ Configurations/
│  │     └─ Migrations/
│  └─ QTKD.Api/                    # Controller, DTO, cấu hình ứng dụng
│     ├─ Controllers/
│     └─ Dtos/
├─ docs/
│  ├─ architecture.md
│  └─ api.md
└─ README.md
```

Luồng phụ thuộc: `QTKD.Api` → `QTKD.Infrastructure` → `QTKD.Domain`.
`QTKD.Domain` không tham chiếu project nào, nhờ vậy quy tắc nghiệp vụ tuần 06
có thể đặt ở tầng service mà không phụ thuộc controller hay database.

## 3. Cấu hình database

### 3.1. Tạo database

```bash
# dùng psql (thay postgres bằng user của bạn)
psql -U postgres -h localhost -c "CREATE DATABASE qtkd;"
```

### 3.2. Khai báo chuỗi kết nối bằng user-secrets

Mật khẩu **không được đưa lên Git**. Project đã bật user-secrets
(`UserSecretsId` nằm trong `QTKD.Api.csproj`). Chạy tại thư mục gốc repo:

```bash
dotnet user-secrets set "ConnectionStrings:DefaultConnection" \
  "Host=localhost;Port=5432;Database=qtkd;Username=postgres;Password=MAT_KHAU_CUA_BAN" \
  --project src/QTKD.Api
```

Kiểm tra lại:

```bash
dotnet user-secrets list --project src/QTKD.Api
```

Có thể thay bằng biến môi trường nếu chạy CI/container:

```bash
export ConnectionStrings__DefaultConnection="Host=localhost;Port=5432;Database=qtkd;Username=postgres;Password=..."
```

`appsettings.json` chỉ để trống `ConnectionStrings:DefaultConnection`.
Nếu chưa cấu hình, ứng dụng dừng ngay với thông báo hướng dẫn (fail-fast),
tránh chạy nhầm với database không xác định.

## 4. Chạy migration

```bash
dotnet ef database update \
  --project src/QTKD.Infrastructure \
  --startup-project src/QTKD.Api
```

Lệnh tương đương khi đứng trong thư mục repo:

```bash
dotnet ef database update --project src/QTKD.Infrastructure --startup-project src/QTKD.Api
```

Migration `InitialCreate` tạo 4 bảng nghiệp vụ, khóa chính, khóa ngoại,
unique index `ContractNo`, check constraint `EndDate >= StartDate`,
`UnitPrice > 0`, và chèn dữ liệu mẫu.

Nếu cần tạo lại migration (chỉ khi sửa model):

```bash
dotnet ef migrations add <TenMigration> \
  --project src/QTKD.Infrastructure \
  --startup-project src/QTKD.Api \
  --output-dir Persistence/Migrations
```

## 5. Chạy API

```bash
dotnet run --project src/QTKD.Api --launch-profile http
```

- API: <http://localhost:5066>
- Swagger UI: <http://localhost:5066/swagger>
- OpenAPI JSON: <http://localhost:5066/swagger/v1/swagger.json>

Có thể đổi cổng: `dotnet run --project src/QTKD.Api --urls http://localhost:5080`.

## 6. Thử hai endpoint

### 6.1. Danh sách khách hàng

```bash
curl http://localhost:5066/api/customers
```

```json
[
  {
    "id": "22222222-2222-2222-2222-222222222222",
    "name": "Công ty CP An Bình",
    "status": "Active",
    "taxCode": "0309876543",
    "email": "info@anbinh.vn",
    "phone": "028 8765 4321",
    "contractCount": 0
  },
  {
    "id": "11111111-1111-1111-1111-111111111111",
    "name": "Công ty TNHH Minh Phát",
    "status": "Active",
    "taxCode": "0312345678",
    "email": "contact@minhphat.vn",
    "phone": "028 1234 5678",
    "contractCount": 1
  }
]
```

### 6.2. Chi tiết hợp đồng

```bash
curl http://localhost:5066/api/contracts/33333333-3333-3333-3333-333333333333
```

```json
{
  "id": "33333333-3333-3333-3333-333333333333",
  "contractNo": "HD-2026-018",
  "customerId": "11111111-1111-1111-1111-111111111111",
  "customerName": "Công ty TNHH Minh Phát",
  "customerTaxCode": "0312345678",
  "startDate": "2026-01-01",
  "endDate": "2026-12-31",
  "status": "Draft",
  "notes": "Hợp đồng dịch vụ tư vấn và bảo trì hệ thống năm 2026.",
  "createdAt": "2026-01-05T09:30:00Z",
  "updatedAt": null
}
```

Id không tồn tại trả `404` kèm `ProblemDetails`:

```json
{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.5.5",
  "title": "Không tìm thấy hợp đồng",
  "status": 404,
  "detail": "Không có hợp đồng với id '00000000-0000-0000-0000-000000000000'.",
  "traceId": "..."
}
```

Chi tiết request/response: xem [`docs/api.md`](docs/api.md).

## 7. Đối chiếu dữ liệu trong PostgreSQL

```bash
psql -U postgres -h localhost -d qtkd
```

```sql
\dt
SELECT "ContractNo", "CustomerId", "StartDate", "EndDate", "Status" FROM "Contracts";
SELECT "Name", "Status" FROM "Customers" ORDER BY "Name";
SELECT p."Name", i."ServiceCode", i."UnitPrice"
FROM "PriceLists" p
JOIN "PriceItems" i ON i."PriceListId" = p."Id";
```

> Tên bảng/cột do EF tạo theo PascalCase nên khi truy vấn bằng psql phải đặt
> trong dấu nháy kép (`"Contracts"`).

## 8. Dữ liệu mẫu

| Bảng | Dữ liệu |
|---|---|
| Customers | 2 khách hàng: Công ty TNHH Minh Phát, Công ty CP An Bình (Active) |
| Contracts | 1 hợp đồng `HD-2026-018`, trạng thái `Draft`, thuộc Minh Phát |
| PriceLists | 1 bảng giá `Bảng giá dịch vụ 2026`, hiệu lực 2026-01-01 |
| PriceItems | `SVC-001` = 1.500.000 VND, `SVC-002` = 2.750.000 VND |

Dữ liệu mẫu dùng `HasData` nên được chèn ngay trong migration, id cố định để
tiện gọi API và kiểm tra.

## 9. Quyết định thiết kế

- **Khóa chính `Guid`**: tránh phụ thuộc sequence, thuận tiện khi seed và khi
  mở rộng sang nhiều môi trường.
- **Enum lưu dạng chuỗi** (`Draft`, `Active`, ...): dễ đọc khi truy vấn trực tiếp
  PostgreSQL và ổn định khi thêm giá trị mới.
- **Ràng buộc ở database**: unique `ContractNo`, unique cặp
  `(PriceListId, ServiceCode)`, check ngày hiệu lực và đơn giá dương — không chỉ
  kiểm tra ở tầng ứng dụng.
- **Xóa khách hàng bị chặn** (`ON DELETE RESTRICT`) để không mất dấu hợp đồng.
- **DTO riêng** cho response, không trả entity trực tiếp: tránh lộ navigation
  property và giữ hợp đồng API ổn định.
- **Không commit mật khẩu**: dùng user-secrets/biến môi trường.

## 10. Tài liệu kèm theo

| Nội dung | Tệp |
|---|---|
| Sơ đồ thành phần và mô hình dữ liệu | `docs/architecture.md` |
| Request/response mẫu của 2 endpoint | `docs/api.md` |

Video demo được nộp kèm trong file zip (`23127432_th5.mp4`).

## 11. Lỗi thường gặp

| Lỗi | Cách xử lý |
|---|---|
| `password authentication failed` | Kiểm tra lại user/mật khẩu trong user-secrets; thử `psql -U postgres -h localhost`. |
| `database "qtkd" does not exist` | Chạy `CREATE DATABASE qtkd;`. |
| `Chưa cấu hình ConnectionStrings:DefaultConnection` | Chạy lại lệnh `dotnet user-secrets set ...`. |
| `dotnet ef` không nhận project | Truyền đủ `--project` và `--startup-project` như trên. |
| Cổng 5066 đang bận | Đổi cổng bằng `--urls http://localhost:5080`. |
| Tiếng Việt hiển thị sai trong terminal | Đặt `PGCLIENTENCODING=UTF8` và dùng terminal hỗ trợ UTF-8; dữ liệu trong DB vẫn đúng. |
