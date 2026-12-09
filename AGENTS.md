# Repository Guidelines

## Project Overview

Kasio là ASP.NET Core **.NET 10** (C# 14) DDD API với write/read split. Các project:

`Kasio.Domain`, `Kasio.Contracts`, `Kasio.Application`, `Kasio.Infrastructure.Persistence`,
`Kasio.Infrastructure.Persistence.ReadModel`, `Kasio.Infrastructure.Cache`, host `Kasio.Api`.
Hạ tầng local: `docker-compose.yml` (PostgreSQL 17, MongoDB 8, Redis 7.4, RabbitMQ 4.1).

Trạng thái hiện tại (2026-12-08): **build xanh, 116 unit test pass + 1 integration test pass**. Đã có đầy đủ
auth (JWT + refresh token Redis), quản trị user/role/permission, tenant/property/room, lease
(template, invitation, PDF, renew/terminate), biên bản hiện trạng check-in/out (ảnh, Renter xác nhận/phản hồi, khóa, 72 giờ), chỉ số điện nước (Renter xác nhận, fallback 72 giờ),
invoice, ticket, renter OTP, listing/marketplace (revision, duyệt/từ chối, tìm kiếm công khai,
viewing request), thông báo in-app, email nhắc hóa đơn (phát hành/trước hạn 1 ngày/quá hạn),
property overview cho Platform Admin, audit viewer (Mongo), EF migration, CAP outbox + audit consumer, Hangfire job
(unconfirmed invoice, overdue, lease ending soon, invoice reminders), rate limit public marketplace,
kiểm tra magic bytes khi upload ảnh.
Read model Mongo đã có projection cho invoice, meter reading, listing và property overview; các
query đơn giản khác vẫn đọc PostgreSQL. **Không thêm Mongo cho query một bảng** — chỉ dùng cho
read tổng hợp nhiều entity (marketplace, property overview, audit/lease timeline sau này).

## Architecture & Data Flow

```mermaid
graph LR
  Api["Kasio.Api (host)"] --> App["Kasio.Application"]
  Api --> Contracts["Kasio.Contracts"]
  Api --> Pers["Infrastructure.Persistence"]
  Api --> RM["Infrastructure.Persistence.ReadModel"]
  Api --> Cache["Infrastructure.Cache"]
  App --> Domain["Kasio.Domain"]
  Pers --> App
  RM --> App
  Cache --> App
  App -.->|"vi phạm - xem Known Gaps"| Contracts
  Cache -.->|"vi phạm - JwtOptions nằm ở Persistence"| Pers
  Pers -.->|"EF Core / Npgsql"| PG[("PostgreSQL 17")]
  RM -.->|"MongoDB.Driver"| Mongo[("MongoDB 8")]
  Cache -.->|"StackExchange.Redis"| Redis[("Redis 7.4")]
```

Runtime: `Program.cs` → Serilog → `AddApplication` (MediatR + validators + behaviors) →
`AddPersistence` / `AddPermissionAuthorization` / `AddCache` / `AddReadModel` → health checks →
JWT auth → CORS → `UseExceptionHandler` + `UseStatusCodePages` → `/health/live`, `/health/ready` →
controllers. Development có `/openapi` và `/scalar` (redirect `/` → `/scalar/index.html`).

### Domain model

| Type | File | Ghi chú |
| --- | --- | --- |
| `Entity<TId>`, `AggregateRoot<TId>`, `IDomainEvent`, `IAggregateRoot` | `src/Kasio.Domain/Common/` | Event collection + `RaiseDomainEvent`; `ClearDomainEvents` công khai qua `IAggregateRoot` |
| `User : AggregateRoot<UserId>` | `src/Kasio.Domain/Users/User.cs` | `Create` → `ErrorOr<User>`; `AssignRole`; `SetPermission`; `Deactivate` |
| `UserPermission`, `PermissionEffect`, `Gender`, `EmailNormalizer` | `src/Kasio.Domain/Users/` | `EmailNormalizer` là nơi duy nhất chuẩn hóa email |
| `Role : AggregateRoot<RoleId>`, `RoleNames`, `RolePolicy`, `RoleErrors` | `src/Kasio.Domain/Roles/` | `RolePolicy` là nguồn sự thật cho ai tạo/quản lý role nào |
| `Permission`, `PermissionId`, `PermissionCatalog`, `PermissionGrantPolicy`, `PermissionGrantViolation` | `src/Kasio.Domain/Permissions/` | `PermissionCatalog` chứa mã quyền + `OwnerOnly` + `IsPlatform` |
| Repositories | `src/Kasio.Domain/Repositories/` | `IUserRepository`, `IRoleRepository`, `IPermissionRepository` |

Domain events (đều dùng `DateTime.UtcNow`, `EventType` lấy từ `*EventTypes`):

| Event | EventType | Phát khi |
| --- | --- | --- |
| `UserCreatedDomainEvent` | `User.Created` | `User.Create` (không chứa `PasswordHash`) |
| `UserDeactivatedDomainEvent` | `User.Deactivated` | `User.Deactivate` (idempotent) |
| `AssignUserRoleDomainEvent` | `User.AssignRole` | `User.AssignRole` (xóa toàn bộ override, có cờ `HadOverrides`) |
| `UserPermissionGrantedDomainEvent` | `UserPermission.Granted` | `SetPermission(Allow)` tạo mới hoặc đổi Deny→Allow |
| `UserPermissionDeniedDomainEvent` | `UserPermission.Denied` | `SetPermission(Deny)` tạo mới hoặc đổi Allow→Deny |
| `UserPermissionRemovedDomainEvent` | `UserPermission.Removed` | `SetPermission(Inherit)` khi đang có override |
| `RoleCreated/Updated/Deleted/PermissionGranted/PermissionRemoved...` | `Role.*`, `RolePermission.*` | các method tương ứng của `Role` |

`SetPermission` chỉ phát event khi trạng thái **thực sự thay đổi** (BRD 11.1 yêu cầu audit).

## API surface

| Method | Route | Policy | Ghi chú |
| --- | --- | --- | --- |
| POST | `/api/auth/login` | anonymous | sai thông tin/khóa tài khoản → **401** |
| POST | `/api/auth/refresh` | anonymous | rotation, dùng lại token cũ → revoke toàn bộ phiên |
| POST | `/api/auth/logout` | anonymous | revoke 1 refresh token |
| POST | `/api/auth/logout-all` | `[Authorize]` | revoke mọi refresh token của user hiện tại |
| GET | `/api/auth/me`, `/api/auth/me/permissions` | `[Authorize]` / `[Authorize]` | |
| GET | `/api/users` (page, pageSize, search) | `user.read` | pageSize 1..100 |
| GET | `/api/users/{id}` | `user.read` | |
| POST | `/api/users` | `user.create` | body bắt buộc `roleId`; Admin chỉ tạo Owner |
| PUT | `/api/users/{id}/role` | `staff.manage` | Owner gán role dưới mình |
| PUT | `/api/users/{id}/permissions` | `staff.manage` | theo BR-44/BR-48/mục 10 |
| DELETE | `/api/users/{id}` | `user.delete` | **soft delete** (`IsActive=false`), chặn Owner/Admin/chính mình |
| GET | `/api/users/{id}/permissions` | `user.read` | trạng thái Inherit/Allow/Deny |
| GET/POST/PUT/DELETE | `/api/roles...` | `role.read/create/update/delete` | chỉ Owner tạo/sửa role tùy chỉnh |
| GET | `/api/permissions` | `permission.read` | |
| POST/PUT | `/api/meter-readings`, `/api/meter-readings/{id}` | `meter.write` | nháp; chỉ sửa khi `Draft` |
| POST | `/api/meter-readings/{id}/submit` | `meter.write` | `Draft → PendingRenter` |
| GET | `/api/meter-readings` | `meter.read` | lọc status/roomId/year/month, đọc Mongo |
| GET | `/api/meter-readings/me` | `[Authorize]` | Renter xem chỉ số của mình, đọc Mongo |
| POST | `/api/meter-readings/{id}/confirm`, `/dispute`, `/dispute-response` | `[Authorize]` / `[Authorize]` / `meter.write` | Renter xác nhận/phản hồi; Owner phản hồi |
| POST | `/api/invoices` | `invoice.create` | body bắt buộc `meterReadingId`; từ chối nếu chỉ số chưa xác nhận và chưa quá 72 giờ |
| POST/PUT/GET | `/api/listings`, `/api/listings/{id}` | `listing.write` / `listing.read` | owner tạo/sửa tin, revision khi sửa tin đã publish |
| POST | `/api/listings/{id}/close` | `listing.write` | đóng tin, gỡ khỏi marketplace |
| GET | `/api/platform/listings` | `platform.listing.moderate` | hàng chờ duyệt (pending revision) |
| POST | `/api/platform/listings/{id}/approve`, `/reject` | `platform.listing.moderate` | duyệt/từ chối kèm lý do |
| GET | `/api/marketplace/listings`, `/{id}` | anonymous | tìm kiếm/chi tiết từ Mongo; rate limit public |
| POST | `/api/marketplace/listings/{id}/viewing-requests` | anonymous | Seeker gửi yêu cầu xem phòng; rate limit |
| GET/PUT | `/api/viewing-requests`, `/{id}/status` | `listing.read` / `listing.write` | Owner xử lý yêu cầu |
| GET/POST/PUT | `/api/condition-reports`, `/{id}` | `condition.read` / `condition.write` | biên bản check-in/out; sửa khi Draft/Disputed |
| POST | `/api/condition-reports/{id}/submit`, `/confirm`, `/dispute`, `/force-lock` | `condition.write` / `[Authorize]` / `[Authorize]` / `condition.write` | gửi, Renter xác nhận/phản hồi, chốt check-out sau 72h |
| GET | `/api/condition-reports/{id}/pdf` | `[Authorize]` | PDF biên bản |
| POST | `/api/leases/{id}/handover` | `condition.write` | ghi nhận bàn giao sau khi check-in đã gửi |
| GET | `/api/platform/properties/{id}` | `platform.property.manage` | property overview từ Mongo: tenant + owner + manager + phòng |
| GET | `/api/audit-logs`, `/{id}` | `audit.read` | audit viewer; Admin xem toàn bộ, Owner/Staff theo tenant |
| GET | `/api/notifications`, `/unread-count` | `[Authorize]` | thông báo của chính user |
| POST | `/api/notifications/{id}/read`, `/read-all` | `[Authorize]` | đánh dấu đã đọc |
| GET | `/health/live` | anonymous | process còn sống; **không** chạm hạ tầng |
| GET | `/health/ready` | anonymous | Postgres + Mongo + Redis (timeout 5s mỗi check) → 503 nếu có check Unhealthy; body JSON có `status`, `totalDurationMs`, `checks[]` (`Health/HealthCheckResponseWriter.cs`) |

Quy tắc phân quyền đang áp dụng (BRD):

- **BR-44**: chỉ cấp/thu hồi quyền mình đang có; không đổi vai trò/quyền của Owner; Platform Admin
  không bị quản lý qua API tenant.
- **BR-48**: `staff.manage` và `tenant.settings.write` chỉ thuộc Owner, không cấp qua role tùy chỉnh.
- **§10**: quyền `platform.*` không gán cho tenant.
- `RolePolicy.CanCreateAccount`: Admin → chỉ Owner; Owner → role dưới mình; không ai tạo `admin`.
- `RolePolicy.CanManageAccount`: chỉ Owner quản lý role dưới mình; Admin không có `staff.manage`
  nên không quản lý staff tenant qua API tenant.
- `PermissionGrantPolicy.Check`: một chỗ duy nhất cho 3 luật trên.

## Key Directories

| Path | Nội dung |
| --- | --- |
| `host/Kasio.Api` | `Program.cs`, `Controllers/` (Auth, Users, Roles, Permissions, Tenants, Properties, Rooms, Leases, LeaseTemplates, Listings, Marketplace, ViewingRequests, ConditionReports, platform), `Authorization/`, `Health/`, `appsettings*.json`, launch profile (5080) |
| `src/Kasio.Domain` | Base types, aggregates (User, Role, Tenant, Property, Room, Lease, LeaseTemplate, Listing, ViewingRequest, ConditionReport, Notification), events, policies, repository interfaces |
| `src/Kasio.Contracts` | DTO công khai (Auth, User, Role, Tenant, Property, Room, Lease, Listing, Marketplace, ConditionReport, Notification, `PagedResponse`) |
| `src/Kasio.Application` | Handlers/validators theo feature, `Common/Behaviors`, `Common/Interfaces`, `Common/Messaging` |
| `src/Kasio.Infrastructure.Persistence` | `KasioDbContext`, configurations, repositories, `UnitOfWork`, `UserPermissionReader`, seeders, `Security/` (JWT, BCrypt), `Messaging/CapEventPublisher`, `Auditing/`, `Migrations/` |
| `src/Kasio.Infrastructure.Cache` | `RedisConnection` (ConnectAsync một lần), `RedisRefreshTokenStore` |
| `src/Kasio.Infrastructure.Persistence.ReadModel` | Mongo client/database, `Stores/` (invoice/meter/listing/property overview/audit read model), `Documents/`, `Mapping/` |
| `src/Kasio.Infrastructure.Persistence.Jobs` | `InvoiceMaintenanceJob`, `InvoiceReminderJob`, `LeaseEndingSoonJob` (Hangfire, idempotent) |
| `src/Kasio.Infrastructure.Persistence.ReadModelSync` | CAP consumer chiếu invoice/meter/listing/property overview sang Mongo; `AuditLogProjector` chiếu audit PG sang Mongo |
| `tests/Kasio.UnitTests` | 20 test class, 116 test |
| `Makefile` | Generator scaffold — **lỗi thời**, xem Known Gaps |

## Development Commands

Yêu cầu: .NET SDK **10.0.100+** (`global.json` rollForward latestFeature, đã chạy 10.0.404),
Docker Desktop. `make` chỉ cần trên Linux (`ensure-dotnet` gọi `sudo dnf`).

```bash
dotnet tool restore                       # dotnet-ef 10.0.15
dotnet restore Kasio.sln
dotnet build Kasio.sln --nologo
dotnet test Kasio.sln --nologo
docker compose up -d --wait
dotnet run --project host/Kasio.Api       # http://localhost:5080, /scalar ở Development
docker compose down -v                    # reset dữ liệu local
```

Lệnh vận hành một lần (dùng chung connection/hạ tầng):

```bash
dotnet run --project host/Kasio.Api -- --rebuild-read-model
dotnet run --project host/Kasio.Api -- --run-invoice-maintenance
dotnet run --project host/Kasio.Api -- --run-lease-ending-soon
```

Tạo migration (chưa có thì thêm):

```bash
dotnet ef migrations add <Name> \
  --project src/Kasio.Infrastructure.Persistence \
  --startup-project host/Kasio.Api
```

`--startup-project` bắt buộc vì `Microsoft.EntityFrameworkCore.Design` chỉ có ở project Api.

## Configuration

Key bắt buộc: `ConnectionStrings:WriteDb`, `ConnectionStrings:Redis`, `Mongo:ConnectionString`,
`Mongo:Database`, `RabbitMQ:HostName`, `RabbitMQ:UserName`, `RabbitMQ:Password`, `Jwt:Secret`
(≥ 32 byte). Thiếu bất kỳ key nào → `InvalidOperationException` lúc khởi động, không có giá trị
mặc định ngầm.

Biến môi trường cho production: `ConnectionStrings__WriteDb`, `ConnectionStrings__Redis`,
`Mongo__ConnectionString`, `Mongo__Database`, `RabbitMQ__HostName`/`__UserName`/`__Password`,
`Jwt__Secret`, `SeedAdmin__Email`/`SeedAdmin__Password` (tùy chọn; thiếu thì seeder bỏ qua).
`LoginProtection:RateLimitEnabled` mặc định `true`; chỉ đặt `false` trong test/load test.

`appsettings.Development.json` chứa giá trị dev (Postgres trust không mật khẩu, RabbitMQ
`kasio/kasio`, Redis 6380, `Jwt:Secret` dev, `SeedAdmin` throwaway). `Database:MigrateOnStartup`
chỉ bật ở Development → tự migrate + seed permission/role/admin khi khởi động.

> `appsettings.json` (file commit) **không chứa credential**: `Jwt:Secret` để rỗng,
> `SeedAdmin:Password` để rỗng, `RabbitMQ:Password` không có, connection string không có password.
> Endpoint localhost vẫn còn. Production phải cấp đủ qua biến môi trường, nếu không app dừng ngay
> lúc khởi động. `ARCHITECTURE.md` vẫn ghi "no endpoints" — chưa đúng ở phần endpoint.

## Conventions & Invariants

- **Dependency direction:** `Domain`/`Contracts` không tham chiếu project khác; `Application` chỉ
  tham chiếu `Domain`; `Persistence`/`ReadModel`/`Cache` tham chiếu `Application`; `Api` tham chiếu
  tất cả. Hiện có 2 vi phạm đã biết (xem Known Gaps) — đừng thêm vi phạm mới.
- **Một DI extension mỗi project**, gộp trong `Program.cs`. Không đăng ký handler/validator thủ công.
- **MediatR + FluentValidation quét assembly.** `ValidationBehavior` trả `ErrorOr` (không throw);
  `ApiController.Problem` đổi `ErrorType.Validation` → 400 `HttpValidationProblemDetails`, các loại
  khác → 400/401/403/404/409 theo `ErrorType`.
- **Command bọc transaction qua marker:** `ICommand<T>` kế thừa `ICommandBase`; `UnitOfWorkBehavior`
  ràng buộc `TResponse : IErrorOr` và kiểm tra `request is ICommandBase` lúc chạy. **Không** đổi sang
  `where TRequest : ICommand<TResponse>` — MediatR đóng open behavior bằng `ErrorOr<X>` nên ràng buộc
  đó không bao giờ thoả và behavior bị DI bỏ qua (bug đã từng xảy ra: write trả 201 nhưng mất dữ liệu).
- **Aggregates:** private parameterless ctor cho EF, mutate qua method, collection `IReadOnlyList`,
  raise event khi state đổi, `DateTime.UtcNow` (Npgsql `timestamptz` từ chối `Unspecified`).
- **Email là định danh:** `EmailNormalizer.Normalize` (trim + lowercase) dùng ở `User.Create` và khi
  tra cứu; unique index trên `Users.Email`.
- **Password hash không đi lên message bus**; auth đọc write DB.
- **EF Core:** mapping trong `IEntityTypeConfiguration<T>` + `ApplyConfigurationsFromAssembly`; không
  map trong `OnModelCreating`.
- **Outbox:** `UnitOfWork.SaveChangesAsync` publish domain event qua CAP trong cùng transaction; chỉ
  clear event sau khi `SaveChanges` thành công. Seeder clear event trước khi lưu (CAP chưa chạy).
- **Refresh token chống hồi sinh:** `RevokeAllAsync` tăng `rt:epoch:{userId}` và xoá token trong **một**
  script Lua nguyên tử; `IssueAsync` chỉ ghi khi epoch khớp epoch lúc `ConsumeAsync` (script Lua).
  Vì thế refresh đang bay (đã consume, chưa issue) không tạo được phiên mới sau logout-all/dùng lại token.
- **Phiên có hạn tuyệt đối:** value `rt:{hash}` là `{userId}|{sessionExpiresAtMs}`; mỗi rotation cấp
  TTL = `min(Jwt:RefreshTokenExpiryDays, thời gian còn lại)` và từ chối khi phiên đã hết. Chuỗi rotation
  không thể sống quá `Jwt:RefreshTokenMaxSessionDays` (30 ngày). Set `rt:user:{id}` luôn giữ TTL =
  `RefreshTokenExpiryDays`, **không** co theo token ngắn — nếu co, set biến mất khi token khác còn sống
  và `RevokeAll` không xoá được chúng.
- **Analyzers là build blocker:** `TreatWarningsAsErrors`, `AnalysisLevel latest`,
  `Meziantou.Analyzer`. Hay gặp: MA0006 (`string.Equals` thay `==`), MA0011 (`ToLower` cần culture —
  tránh dùng trong LINQ to EF), MA0048 (một public type mỗi file, tên file = tên type),
  MA0051 (hàm ≤ 60 dòng).
- **Serilog only**, compact JSON ra console + `logs/log-<date>.txt`, giữ 7 ngày.

## Testing

xUnit 2.9.3 + `Microsoft.NET.Test.Sdk` 17.14.2. 20 test class, 116 unit test, không cần hạ tầng:

```bash
dotnet test Kasio.sln -c Debug --nologo
dotnet test tests/Kasio.UnitTests/Kasio.UnitTests.csproj --filter "FullyQualifiedName~RolePolicyTests"
```

Integration test dùng API thật + Postgres/Mongo/Redis/RabbitMQ local; mặc định **skip**.
Bật bằng `KASIO_INTEGRATION=1` khi `docker compose up -d --wait` đã chạy:

```bash
KASIO_INTEGRATION=1 dotnet test tests/Kasio.IntegrationTests
```

`IntegrationWebAppFactory` tạo database `kasio_it_*`, chạy migration + seed, tắt Hangfire/rate limit
login (cấu hình test), và drop DB sau khi xong. Test hiện có: cross-tenant meter/invoice/listing/condition report.

| File | Phạm vi |
| --- | --- |
| `ValidationBehaviorTests.cs` | trả `ErrorOr` khi rule fail, gọi `next` khi pass |
| `RolePolicyTests.cs` | ma trận tạo/quản lý tài khoản theo role |
| `PermissionGrantPolicyTests.cs` | 3 luật BR-44/BR-48/§10 |
| `UserEmailTests.cs` | email lưu lowercase + idempotent |
| `MeterReadingTests.cs` | state machine chỉ số, 72h, thay đồng hồ |
| `ConditionReportTests.cs` | default areas, submit/confirm lock, force-lock check-out 72h |
| `ListingTests.cs` | listing status, revision, approve/reject/close, photo/cover |
| `ViewingRequestTests.cs` | viewing request status machine, validate phone/time |
| `InvoiceConfirmationTests.cs` | Renter confirm/dispute, auto-issue 72h, Overdue |
| `MeterInvoiceIsolationTests.cs` | cross-tenant meter/invoice/listing qua HTTP (integration, cần hạ tầng) |
| `DomainEventTests.cs` | event permission (Granted/Denied/Removed), idempotent, UTC, Deactivate |

Test project `Kasio.UnitTests` chỉ tham chiếu `Application` (kéo theo `Domain`), không cần hạ tầng.
`Kasio.IntegrationTests` là project riêng, tham chiếu `Api`/`Persistence`, chỉ chạy khi có
`KASIO_INTEGRATION=1`; đừng đưa phụ thuộc hạ tầng vào unit test.

## Known Gaps & Gotchas

- **Vi phạm dependency (đã biết):** `Kasio.Application` tham chiếu `Kasio.Contracts`
  (`src/Kasio.Application/Kasio.Application.csproj:5`) và trả DTO Contracts trực tiếp;
  `Kasio.Infrastructure.Cache` tham chiếu `Persistence` + `ReadModel` để dùng `JwtOptions`.
  Sửa cần tách DTO nội bộ + Mapperly ở Api, và chuyển `JwtOptions` ra project dùng chung.
- **Chưa có tenant membership/property scope** (BRD 3.2). `Role` đã tenant-scoped, nhưng chưa có
  membership/property-level scope; RBAC vẫn theo thứ hạng role.
- **Audit log:** domain event nhạy cảm được CAP subscriber ghi vào PostgreSQL `AuditLogs`
  (actor qua CAP header, message id chống trùng) rồi chiếu sang Mongo `audit-logs` để viewer đọc.
  Admin xem toàn bộ; Owner/Staff theo tenant. Chưa audit login success/failure và chưa có CSV export.
- **Credential trong `appsettings.json`** (xem mục Configuration).
- **Health check chỉ phủ Postgres/Mongo/Redis.** RabbitMQ/CAP không được probe; `/health/ready`
  chưa trả chi tiết khi Redis chết. Redis chết: refresh/login/logout trả 503
  (`Session.StoreUnavailable`), không còn 500; lần probe đầu tạo multiplexer Redis mới (~2s).
- **Login protection:** rate limit 5/phút/IP và 10/phút/tài khoản, khóa tài khoản 10 lần/15 phút dùng Redis;
  Lua cho `INCR` + `PEXPIRE`/`SET` nguyên tử, key băm HMAC-SHA256 (`LoginProtection:HashSecret`).
  Redis lỗi thì bỏ qua để không chặn nhầm; `user.create` vẫn chưa giới hạn tần suất.
- **`Phone` chưa unique** dù BRD 3.2 nói định danh bằng email **hoặc** số điện thoại.
- **Reverse proxy:** đặt `ForwardedHeaders:Enabled=true` + `ForwardedHeaders:KnownProxies` để rate
  limit login lấy đúng IP; chỉ các proxy được cấu hình mới được tin.
- **Access token 15 phút** (khớp BRD NFR-SEC-03); logout/logout-all chỉ thu hồi refresh token,
  access token hết hạn theo TTL. Refresh TTL trượt 7 ngày nhưng phiên có hạn tuyệt đối 30 ngày
  (`Jwt:RefreshTokenMaxSessionDays`) — hết hạn thì phải đăng nhập lại.
- **Read model Mongo:** `InvoiceReadModel`, `MeterReadingReadModel`, `ListingReadModel` và
  `PropertyOverviewReadModel` projection qua CAP group `kasio.projection`; rebuild bằng
  `dotnet run --project host/Kasio.Api -- --rebuild-read-model`. Từ 2026-12-08, nguyên tắc là
  **chỉ dùng Mongo cho read tổng hợp nhiều entity** (marketplace, property overview, audit/lease
  timeline); query một bảng giữ PostgreSQL. Các read model invoice/meter đã có từ trước được giữ
  nguyên, không mở rộng thêm cho query đơn giản.
- **Rate limit:** login và public marketplace/search/viewing request đã có policy Redis; các route
  class khác (`upload`, `export`, `sensitive-document`, authenticated write) chưa có middleware.
- **File:** upload kiểm tra magic bytes JPEG/PNG/WebP/GIF; `/api/files/{key}` vẫn anonymous, chưa
  strip EXIF/thumbnail/signed URL. Chưa dùng cho CCCD.
- **Listing:** revision/approve/reject/close đã có; marketplace chỉ đọc Mongo. Chưa có notification
  khi duyệt/từ chối hoặc có viewing request; chưa có báo cáo vi phạm tin.
- **Ticket:** đã có notification in-app khi tạo ticket/cập nhật trạng thái/tin nhắn; chưa phát
  domain event → chưa audit; thiếu `Acknowledged`, category, ảnh, ghi chú nội bộ, reopen 7 ngày.
- **Condition report:** đã có check-in/out, ảnh URL + timestamp server, xác nhận/phản hồi, khóa,
  force-lock check-out 72h, PDF, audit/notification, handover gate. Chưa có phụ lục sau khóa,
  watermark ảnh, nhắc Renter hàng ngày, và **không xử lý khấu trừ/hoàn cọc** (hai bên tự xử lý).
- **Audit viewer:** read model Mongo chỉ giữ metadata đã khử PII (actor/role, tenant, action,
  entity, thời gian, result), không trả payload gốc. Chưa audit login failure/success và chưa
  audit mọi GET/write; hiện mới phủ domain event đã đăng ký.
- **Hangfire đã wire:** job `invoice-maintenance` (`*/15 * * * *`) tự phát hành hóa đơn quá 72 giờ
  và chuyển Overdue; job `invoice-reminders` (`*/15 * * * *`) gửi email + notification khi hóa đơn
  phát hành, trước hạn 1 ngày và quá hạn; job `lease-ending-soon` (daily) chuyển Lease còn ≤30 ngày
  sang EndingSoon. Chạy tay: `--run-invoice-maintenance`, `--run-invoice-reminders`,
  `--run-lease-ending-soon`. Chưa có push/websocket; notification UI poll 60 giây.
- **`Makefile` lỗi thời:** block `APPSETTINGS_DEV` vẫn sinh `Jwt:SigningKey` (code đọc `Jwt:Secret`),
  `Program.cs` mẫu còn `ValidationExceptionHandler`/health checks, Redis 6379. `make files` chỉ ghi
  file **thiếu** nên không ghi đè bản đang có; `make init` trên thư mục trống tạo ra scaffold cũ tự
  nhất quán nhưng khác code hiện tại — trộn file do Makefile sinh với code hiện tại thì app không
  khởi động (thiếu `Jwt:Secret`). Đừng dùng Makefile làm nguồn sự thật.
- **Redis trên host port 6380** vì service Redis của Windows giữ 6379; `ConnectionStrings:Redis`
  trong Development là `localhost:6380`.
- **`RedisRefreshTokenStore` fail 500 khi Redis chết** — chưa có fallback/circuit breaker.
- **Xung đột BRD:** FR-ACC-02 nói Owner tự đăng ký, nhưng API hiện tại để Admin tạo Owner.
  Khi làm tenant cần chốt lại luồng này.
- **Chưa có README, CI workflow.**

## Graphify (local only)

`graphify-out/` nằm trong `.gitignore`; không commit. Rebuild sau khi đổi code (AST-only):

```bash
python -m graphify update .
python -m graphify query "<câu hỏi>" --budget 600
python -m graphify god-nodes --top 15
python -m graphify explain "<node label>"
python -m graphify affected "<symbol>"
```
