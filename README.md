# MQTTPlus

MQTTPlus 又名 MQTT+，是 IoTSharp 组织为 MQTTnet Broker 设计的服务端控制面。

项目站点规划为 https://mqtt.plus。首版目标是把 MQTTnet 已经提供的运行时能力组织成可观测、可审计、可扩展的管理工作台，并为多个 Broker 实例建立统一入口。

## 当前状态

当前仓库包含可运行的 MQTTnet Broker 发行版、可打包的 MQTTPlus NuGet 管理库、EF Core Identity 用户管理、Broker 注册表、竞品分析、架构路线图和可直接打开的控制台设计原型。远程 Broker 适配器、跨实例实际代理、TLS 证书工作流和生产部署仍按路线图推进。

## 产品承诺

- 通过 MQTTPlus NuGet 包嵌入管理 API 和控制台静态资源
- 通过 MqttPlus.Server 发行版启动一个自身可管理的 MQTTnet Broker
- 通过 EF Core Identity 管理用户、登录会话和管理 API 权限入口
- 通过 Broker 注册表管理本地、附着和远程 Broker 的连接元数据
- 通过凭证引用和加权 Broker 组管理对接配置和路由选择
- 通过控制台查看 Broker、客户端、会话、保留消息、消息流和运行指标
- 在确认影响范围后执行断开客户端、注入发布和保留消息维护
- 让每个管理动作都具备身份、原因、结果和审计记录
- 对本地 MQTTnet 实例、远程适配器和未来集群能力分别展示真实能力
- 保持 MQTT 3.1、3.1.1 和 MQTT 5 客户端的运行时兼容目标

MQTTPlus 不会伪造 MQTTnet 的集群能力，也不会把 MQTTX 这类客户端工具当作 Broker 控制台。

## 快速开始

需要本机安装 .NET 10 SDK。

~~~powershell
$env:MqttPlus__BootstrapAdminUserName = "admin@example.com"
$env:MqttPlus__BootstrapAdminPassword = "Change-this-local-password-1!"
dotnet run --project src/MqttPlus.Server/MqttPlus.Server.csproj
~~~

服务启动后：

- 管理控制台在 http://localhost:8080
- 健康检查在 http://localhost:8080/healthz
- MQTT TCP 默认端口为 1883
- 登录接口在 /api/auth/login，其他管理 API 使用 Identity Cookie

管理 API 的 Identity 策略和生产部署约束见 AGENTS.md。

## 设计原型

直接打开 design-prototype/index.html，可以离线查看 MQTT+ 控制台的 Overview、实例选择、客户端表格、消息流和操作反馈。

界面规范见 docs/ui-design.md。

## 文档导航

- 竞品分析见 docs/competitive-analysis.md
- 架构和多 Broker 边界见 docs/architecture.md
- NuGet 与发行版说明见 docs/nuget-and-distribution.md
- 界面设计规范见 docs/ui-design.md
- Sonnet.vip 同机部署方案见 docs/deployment-sonnet-vip.md
- 路线图见 ROADMAP.md
- 变更日志见 CHANGELOG.md
- 项目智能体约束见 AGENTS.md

## 代码和发行结构

~~~text
src/MQTTPlus              可打包的 MQTTPlus NuGet 类库，包含管理后端和嵌入式前端
src/MqttPlus.Server       MQTTnet + MQTTPlus 的独立 Broker 发行版宿主
src/MQTTPlus.Client       Vue 3 + TypeScript + Vite 管理控制台源码
design-prototype         无依赖的控制台视觉和交互原型
docs                     竞品、架构、UI 和部署文档
deploy                   容器与 Caddy 配置样例
~~~

## NuGet 和独立发行版

在仓库根目录执行以下命令可以构建管理包：

~~~powershell
dotnet pack src/MQTTPlus/MQTTPlus.csproj --configuration Release --output artifacts/nuget
dotnet publish src/MqttPlus.Server/MqttPlus.Server.csproj --configuration Release --self-contained false
~~~

发布流水线会把 MQTTPlus 包推送到 NuGet，再让 MqttPlus.Server 使用 PackageReference 组合 MQTTnet 与 MQTTPlus。当前本地开发默认使用 ProjectReference，便于同时修改两个项目。

前端构建先在 src/MQTTPlus.Client 执行 npm ci 和 npm run build，产物写入 src/MQTTPlus/wwwroot，再由 MQTTPlus NuGet 项目嵌入 DLL。生产宿主不需要单独运行 Node 服务。

## 许可证

项目代码和文档按 Apache License 2.0 发布。MQTTnet 仍遵循其自身许可证，第三方依赖以各自声明为准。
