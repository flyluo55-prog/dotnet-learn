# Blazor Enterprise Lab

面向 C# / .NET 学习者的 Blazor 全栈示例工程。以虚构医院患者管理场景作为练习业务，采用 BootstrapBlazor UI 组件库与响应式页面布局。

> 本项目为教学示例，不是生产级 HIS/EMR。请勿录入真实患者信息。

## 技术栈
- .NET 10 / ASP.NET Core 10
- Blazor Web App，Interactive Server
- BootstrapBlazor 10.x
- EF Core 10 + PostgreSQL
- Minimal API、ProblemDetails、Health Checks、OpenAPI
- JavaScript module interop、Docker Compose

## 运行
1. 安装 .NET 10 SDK、Visual Studio 2026（或支持 .NET 10 的 IDE）和 Docker Desktop。
2. 在项目目录启动 PostgreSQL：docker compose up -d postgres
3. 还原并运行：dotnet restore；dotnet run
4. 根据终端输出打开本地 HTTP/HTTPS 地址。

开发环境通过 EF Core EnsureCreated 初始化演示数据库。正式项目请使用 EF Core Migrations，并妥善管理连接字符串和密钥。

## 页面
- /：学习总览
- /patients：患者 CRUD 示例
- /architecture：高级知识地图
- /playground：组件状态、异步取消与 JS Interop

## 建议学习路线
1. Program.cs：启动、DI、Middleware、Endpoint。
2. Components/Layout：布局与路由。
3. Components/Pages：Razor 组件、绑定、事件、生命周期。
4. Features/Patients：分层服务、DTO、异步数据访问。
5. Data：EF Core 映射、索引、事务和迁移。
6. PatientEndpoints：REST API 与 HTTP 语义。
7. Infrastructure：Options、异常处理、可观测性。

## 后续进阶
认证授权（Identity / JWT / RBAC）、Interactive WebAssembly / Auto、DDD、CQRS、领域事件、Outbox、缓存、消息队列、SignalR、测试、Docker 部署和 CI/CD 作为后续迭代内容。