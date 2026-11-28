# Kiến trúc solution — Tuần 05

## 1. Sơ đồ thành phần

```mermaid
flowchart LR
    Client["Client<br/>(Swagger / curl / Postman)"]
    subgraph API["QTKD.Api"]
        Controllers["Controllers<br/>CustomersController<br/>ContractsController"]
        DTOs["DTOs<br/>CustomerListItemDto<br/>ContractDetailDto"]
        Program["Program.cs<br/>DI + Swagger + ProblemDetails"]
    end
    subgraph Infra["QTKD.Infrastructure"]
        DbContext["QtkdDbContext"]
        Configs["Entity configurations<br/>(table, FK, index, check, seed)"]
        Migrations["Migrations<br/>InitialCreate"]
    end
    subgraph Domain["QTKD.Domain"]
        Entities["Entities<br/>Customer, Contract,<br/>PriceList, PriceItem"]
        Enums["Enums<br/>CustomerStatus, ContractStatus"]
    end
    DB[("PostgreSQL<br/>qtkd")]

    Client -->|HTTP JSON| Controllers
    Controllers --> DTOs
    Controllers --> DbContext
    Program -.-> Controllers
    DbContext --> Configs
    Configs --> Migrations
    DbContext -->|EF Core / Npgsql| DB
    Infra --> Domain
    API --> Infra
    API --> Domain
```

## 2. Trách nhiệm từng tầng

| Tầng | Project | Trách nhiệm | Không làm |
|---|---|---|---|
| Domain | `QTKD.Domain` | Entity, enum, quy tắc cốt lõi của mô hình | Không biết EF, HTTP, PostgreSQL |
| Infrastructure | `QTKD.Infrastructure` | `QtkdDbContext`, cấu hình bảng/quan hệ/ràng buộc, migration, đăng ký DbContext | Không chứa controller hay DTO |
| API | `QTKD.Api` | Nhận HTTP, kiểm tra đầu vào, trả DTO/ProblemDetails, cấu hình ứng dụng | Không truy vấn SQL thủ công |

Tuần 06 có thể thêm `Services/` (hoặc project `QTKD.Application`) để đặt
`ContractService.SubmitAsync` và các kiểm tra CTR-01–03; controller chỉ gọi
service. Cách tách hiện tại cho phép thêm tầng đó mà không đổi database.

## 3. Mô hình dữ liệu

```mermaid
erDiagram
    CUSTOMER ||--o{ CONTRACT : "ký"
    PRICELIST ||--o{ PRICEITEM : "gồm"

    CUSTOMER {
        uuid Id PK
        varchar(200) Name
        varchar(30) Status
        varchar(50) TaxCode
        varchar(200) Email
        varchar(30) Phone
        timestamptz CreatedAt
    }
    CONTRACT {
        uuid Id PK
        varchar(50) ContractNo UK
        uuid CustomerId FK
        date StartDate
        date EndDate
        varchar(30) Status
        varchar(1000) Notes
        timestamptz CreatedAt
        timestamptz UpdatedAt
    }
    PRICELIST {
        uuid Id PK
        varchar(200) Name UK
        date EffectiveDate
        boolean IsActive
        timestamptz CreatedAt
    }
    PRICEITEM {
        uuid Id PK
        uuid PriceListId FK
        varchar(50) ServiceCode
        varchar(500) Description
        numeric(18,2) UnitPrice
        varchar(3) Currency
    }
```

Ràng buộc chính:

- `Contracts.ContractNo` unique.
- `Contracts.CustomerId` → `Customers.Id`, `ON DELETE RESTRICT`.
- `Contracts`: check `EndDate >= StartDate`.
- `PriceItems.PriceListId` → `PriceLists.Id`, `ON DELETE CASCADE`.
- `PriceItems`: unique `(PriceListId, ServiceCode)`, check `UnitPrice > 0`.

## 4. Luồng xử lý một request đọc

```text
GET /api/contracts/{id}
  → ContractsController.GetById
  → QtkdDbContext.Contracts.AsNoTracking()
  → projection sang ContractDetailDto (join Customers)
  → PostgreSQL
  → 200 OK + JSON   (hoặc 404 + ProblemDetails)
```

- `AsNoTracking()` vì đây là thao tác chỉ đọc, giảm bộ nhớ và tăng tốc.
- Projection chỉ lấy các cột cần trả, không load toàn bộ entity.
- Enum được serialize thành chuỗi nhờ `JsonStringEnumConverter`.
- Lỗi trả theo chuẩn `ProblemDetails` (RFC 7807/9110) để client dễ xử lý.

## 5. Cấu hình và bảo mật

- Chuỗi kết nối lấy từ `ConnectionStrings:DefaultConnection`.
- `appsettings.json` để trống; mật khẩu nằm trong user-secrets hoặc biến môi
  trường, không commit lên Git.
- Ứng dụng kiểm tra cấu hình lúc khởi động và báo lỗi rõ ràng nếu thiếu.
- Swagger chỉ bật ở môi trường Development.
