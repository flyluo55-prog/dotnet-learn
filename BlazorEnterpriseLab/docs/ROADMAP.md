# Blazor Enterprise Lab — 开发路线图

估算按每周 8–12 小时的业余项目节奏；实际以验收结果而非日历日期为准。

| 阶段 | 里程碑 | 主要交付 | 验收 |
|---|---|---|---|
| P0 | 工程基线 | PRD、架构、目录约定、构建基线 | 本地可 restore/build |
| P1 | 患者管理纵向切片 | BootstrapBlazor Grid/Table、CRUD、搜索、分页、验证 | UI→服务→EF→PostgreSQL 全链路可用 |
| P2 | 数据访问与质量 | EF Migration、索引、事务、并发、单元/集成测试 | 可重建数据库，测试通过 |
| P3 | Blazor 深入 | 生命周期、参数、EventCallback、状态、RenderFragment、动态组件 | 独立完成可复用组件 |
| P4 | ASP.NET Core | Middleware、DI 生命周期、Minimal API、OpenAPI、ProblemDetails | API 契约和错误处理完整 |
| P5 | 身份与权限 | Identity、Cookie、RBAC、Policy、审计 | 不同角色访问边界正确 |
| P6 | 高级交互 | SignalR、JS Interop、文件上传、后台任务 | 实时通知和文件流程可用 |
| P7 | 架构演进 | Domain/Application/Infrastructure 拆分、模块边界、CQRS（按需） | 依赖方向清晰，模块可测试 |
| P8 | 渲染与性能 | SSR、Interactive Server、WASM/Auto 实验、缓存、虚拟化 | 有性能测量与设计说明 |
| P9 | 交付运维 | Docker、CI/CD、日志、OpenTelemetry、备份恢复 | 新环境按文档可部署 |

## 每个阶段的完成定义（Definition of Done）

1. 需求和验收条件明确。
2. 代码符合目录和依赖规则。
3. `dotnet build` 成功。
4. 对应单元/集成测试通过。
5. 无未解释的严重日志或安全问题。
6. README/技术文档已更新。
7. Git 提交包含清晰的 Conventional Commit 信息。

## 学习节奏

每个功能按以下循环推进：

需求卡片 → 设计/数据模型 → 最小实现 → 测试 → 代码审查 → 重构 → 文档 → Git 提交。

AI 可以协助解释、生成和审查代码，但学习者必须能解释关键设计、独立复现错误并完成验收。