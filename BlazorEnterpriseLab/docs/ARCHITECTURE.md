# Blazor Enterprise Lab — 技术架构设计

## 1. 架构决策

采用**模块化单体（Modular Monolith）+ Clean Architecture 分层 + Vertical Slice 功能组织**。

当前仓库已有单个 Web 项目。第一阶段不立即大规模拆分 csproj；先梳理边界、补测试和迁移基线，再按依赖方向渐进拆分。避免初学阶段陷入项目引用和部署复杂度。

## 2. 技术选型

| 层面 | 选择 | 说明 |
|---|---|---|
| 语言 | C# | 主力语言 |
| 平台 | .NET 10 / ASP.NET Core 10 | 当前仓库 TargetFramework |
| Web UI | Blazor Web App | 以 Interactive Server 起步 |
| UI 组件 | BootstrapBlazor 10.x | 表格、表单、弹窗、通知等 |
| 样式 | Bootstrap 5 + 少量项目 CSS | 组件样式优先，不重复造组件 |
| 数据库 | PostgreSQL | 关系型持久化 |
| ORM | EF Core 10 + Npgsql | 查询、事务、迁移 |
| API | Minimal API | 对外 HTTP 接口 |
| 实时通信 | SignalR（后续） | 通知和实时协作 |
| 缓存 | IMemoryCache 起步，Redis 后续 | 先理解缓存边界 |
| 测试 | xUnit、WebApplicationFactory、Playwright（后续） | 单元、集成、端到端 |
| 部署 | Docker Compose | 本地依赖服务和部署练习 |
| 可观测性 | ILogger、Health Checks，后续 OpenTelemetry | 日志、健康和追踪 |

具体 NuGet 版本以项目文件和 .NET 10 兼容性为准；升级需单独提交并执行完整测试。

## 3. 逻辑架构

```text
Browser
  |
  | HTTPS / SignalR
  v
ASP.NET Core Host
  |
  +-- Blazor Web App (Razor Components)
  |     +-- BootstrapBlazor UI
  |     +-- Pages / Layout / Shared Components
  |
  +-- HTTP API (Minimal API)
  |
  +-- Application Use Cases
  |     +-- DTO / Validation
  |     +-- Commands / Queries
  |     +-- Interfaces
  |
  +-- Domain
  |     +-- Entities / Value Objects
  |     +-- Business Rules
  |
  +-- Infrastructure
        +-- EF Core / PostgreSQL
        +-- External Services
        +-- File / Cache adapters
```

依赖规则：Presentation 调用 Application；Application 依赖 Domain 和抽象接口；Infrastructure 实现 Application 定义的接口；Domain 不依赖 UI、EF Core 或 Web 框架。

## 4. 推荐目标目录

在后续结构重构里逐步演进为：

```text
BlazorEnterpriseLab/
├── src/
│   ├── BlazorEnterpriseLab.Web/
│   │   ├── Components/
│   │   │   ├── Layout/
│   │   │   ├── Pages/
│   │   │   └── Shared/
│   │   ├── Endpoints/
│   │   ├── wwwroot/
│   │   └── Program.cs
│   ├── BlazorEnterpriseLab.Domain/
│   │   ├── Common/
│   │   └── Patients/
│   ├── BlazorEnterpriseLab.Application/
│   │   ├── Abstractions/
│   │   └── Patients/
│   │       ├── Commands/
│   │       ├── Queries/
│   │       └── Dtos/
│   └── BlazorEnterpriseLab.Infrastructure/
│       ├── Persistence/
│       ├── Identity/
│       └── Services/
├── tests/
│   ├── BlazorEnterpriseLab.UnitTests/
│   └── BlazorEnterpriseLab.IntegrationTests/
├── docs/
├── deploy/
├── Directory.Build.props
├── Directory.Packages.props
└── BlazorEnterpriseLab.sln
```

当前阶段保留现有 `BlazorEnterpriseLab/` 项目路径，避免在功能基线未稳定时移动所有文件。目录重构是独立里程碑。

## 5. 核心模块边界

- Learning：课程、知识点、阶段、学习进度。
- Patients：演示患者档案及其业务规则。
- Identity：用户、角色、权限（后续）。
- Audit：重要操作审计（后续）。
- Notifications：站内和实时通知（后续）。
- Platform：配置、异常、日志、健康检查。

每个模块对外暴露应用服务或端点，不允许页面直接访问数据库上下文。

## 6. Blazor 渲染策略

- 默认以 Interactive Server 学习组件状态、事件、表单和 SignalR 电路。
- 静态 SSR 用于不需要交互的页面。
- WebAssembly/Interactive Auto 作为后续独立实验，不将所有页面一开始都设为 Auto。
- JS Interop 通过 ES Module 隔离；优先使用 Blazor 组件，确有必要再操作 DOM。
- 长任务必须考虑 CancellationToken、断连和异常处理。

## 7. 数据与事务

- PostgreSQL 是本地开发数据库。
- 使用 EF Core Migrations 管理 schema；不把 EnsureCreated 当成长期迁移方案。
- 查询默认使用 AsNoTracking、投影 DTO、服务端分页。
- 唯一约束由数据库保证，不能只依赖先查后插。
- 事务边界放在应用用例/基础设施协调处；避免在 UI 组件内控制事务。
- 并发更新后续使用并发令牌或显式版本字段。

## 8. 安全基线

- 不提交密钥、密码或真实连接字符串。
- 开发配置使用 User Secrets / 环境变量。
- 对外输入在服务端验证；数据库使用参数化查询。
- 输出默认编码；谨慎使用 MarkupString。
- 身份认证与授权后续使用 ASP.NET Core Identity 和 Policy/RBAC。
- 演示患者数据必须是虚构数据；不将项目用于真实医疗业务。

## 9. 质量保障

- 单元测试：Domain 规则、应用服务。
- 集成测试：API、数据库持久化、异常映射。
- UI E2E：关键流程用 Playwright（后续）。
- CI：restore、build、test、格式检查。
- 发布前：数据库迁移演练、配置检查、健康检查。