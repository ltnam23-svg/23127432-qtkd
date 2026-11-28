# Tài liệu API — Tuần 05

- Base URL: `http://localhost:5066`
- Định dạng: `application/json; charset=utf-8`
- Swagger UI: `/swagger`
- Mã lỗi dùng `ProblemDetails` (`type`, `title`, `status`, `detail`, `traceId`).

## GET /api/customers

Lấy danh sách khách hàng, sắp xếp theo tên, kèm số hợp đồng của mỗi khách hàng.

**Request**

```http
GET /api/customers HTTP/1.1
Host: localhost:5066
Accept: application/json
```

**Response 200**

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

| Trường | Kiểu | Ghi chú |
|---|---|---|
| `id` | GUID | Khóa chính |
| `name` | string | Tên khách hàng |
| `status` | enum string | `Prospect`, `Active`, `Inactive` |
| `taxCode` | string? | Mã số thuế |
| `email` | string? | Email liên hệ |
| `phone` | string? | Số điện thoại |
| `contractCount` | int | Số hợp đồng của khách hàng |

## GET /api/contracts/{id}

Lấy chi tiết hợp đồng, bao gồm thông tin khách hàng.

**Request**

```http
GET /api/contracts/33333333-3333-3333-3333-333333333333 HTTP/1.1
Host: localhost:5066
Accept: application/json
```

**Response 200**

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

| Trường | Kiểu | Ghi chú |
|---|---|---|
| `id` | GUID | Khóa chính |
| `contractNo` | string | Số hợp đồng, unique |
| `customerId` | GUID | Khách hàng ký hợp đồng |
| `customerName` | string | Tên khách hàng (join) |
| `customerTaxCode` | string? | MST khách hàng (join) |
| `startDate`, `endDate` | date | Ngày hiệu lực, `endDate >= startDate` |
| `status` | enum string | `Draft`, `PendingApproval`, `RevisionRequested`, `Approved`, `Rejected`, `Cancelled` |
| `notes` | string? | Ghi chú nội dung hợp đồng |
| `createdAt`, `updatedAt` | datetime? | Thời điểm tạo/cập nhật (UTC) |

**Response 404**

```json
{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.5.5",
  "title": "Không tìm thấy hợp đồng",
  "status": 404,
  "detail": "Không có hợp đồng với id '00000000-0000-0000-0000-000000000000'.",
  "traceId": "00-...-...-00"
}
```

## Ghi chú cho tuần 06

Khi thêm `POST /api/contracts/{id}/submit` và các API ghi dữ liệu, cần bổ sung
vào tài liệu này:

- Request body và validation.
- Mẫu phản hồi thành công (trạng thái `Draft` → `PendingApproval`).
- Mẫu phản hồi lỗi nghiệp vụ (400/409) kèm mã lỗi CTR-01/02/03.
- Quy ước idempotency khi gửi lặp một hợp đồng.
