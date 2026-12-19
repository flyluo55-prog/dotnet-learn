# P1 — 患者管理纵向切片：实施计划

## 目标

把当前患者管理演示从“能新增/删除的原型”升级为结构清晰、可验证、真正使用 BootstrapBlazor 的完整 CRUD 示例。仅处理虚构数据。

## 当前代码基线（已核对仓库）

- `Program.cs` 已注册 Razor Components、Interactive Server、BootstrapBlazor、EF Core/Npgsql、异常处理、OpenAPI、Health Checks。
- `Features/Patients` 已有 Patient、DTO、EditModel、IPatientService、PatientService、Minimal API endpoints。
- `Components/Pages/Patients.razor` 目前用原生 HTML table 和 EditForm，只有新增与删除 UI；服务层已有 UpdateAsync，但页面没有编辑操作。
- 查询目前一次性 ToListAsync，没有服务端分页。
- 开发环境使用 EnsureCreatedAsync；尚未建立 Migration 工作流。
- 项目尚无测试项目。

## P1 范围

### P1.1 启动与构建基线
- 本机执行 `dotnet --info`、`dotnet restore`、`dotnet build`。
- 记录 SDK、NuGet 和编译问题。
- 验证 PostgreSQL 容器健康、连接字符串和应用启动。
- 不在未构建验证前宣称功能完成。

### P1.2 数据契约与服务层
- 定义 Patient 查询参数和分页结果 DTO。
- 服务层提供分页、关键字、排序白名单。
- 保持 AsNoTracking 和 DTO 投影。
- 创建、更新、删除均有明确结果与错误语义。
- 数据库唯一索引保证 MRN 唯一，处理并发重复插入。

### P1.3 BootstrapBlazor UI
- 使用 BootstrapBlazor Table/Grid 展示数据，启用服务端分页和查询。
- 使用 BootstrapBlazor 表单/输入/选择/按钮/对话框或确认交互。
- 完成新增、查看、编辑、删除。
- 加载、空数据、验证失败、服务错误均有可见反馈。
- 组件不直接依赖 DbContext。

### P1.4 API 与验证
- Minimal API 使用一致的 HTTP 语义和 ProblemDetails。
- 输入验证与业务冲突映射到 400/409/404 等合适状态。
- API 与 Blazor 页面共用应用服务，不复制业务规则。

### P1.5 测试和文档
- 患者服务单元/集成测试。
- API 集成测试。
- README 更新启动、迁移、测试和演示数据说明。

## 验收用例

1. 新建有效患者成功，列表能查询到。
2. 病历号重复时拒绝保存，页面显示可理解的错误。
3. 编辑患者后，列表显示新值。
4. 删除患者后，列表不再显示该记录。
5. 关键字可以匹配姓名或病历号。
6. 翻页后记录不重复、不遗漏（在稳定排序前提下）。
7. 年龄越界、必填项缺失时服务端拒绝无效数据。
8. 数据库断开时页面/API 给出可理解错误，不泄露堆栈或连接信息。
9. `dotnet build` 与相关测试通过。

## 本阶段首个开发任务

**P1-00：本地构建与启动验证。**

在 Windows PowerShell：

```powershell
cd <本地仓库路径>\BlazorEnterpriseLab

dotnet --info
dotnet restore
dotnet build
```

如果构建成功，再启动 PostgreSQL：

```powershell
docker compose up -d postgres
docker compose ps
dotnet run
```

将完整的首个失败输出（从 error 前后约 20 行）或成功构建摘要记录到本阶段工作记录。不要一次性修多个无关问题；按首个根因逐个修复。