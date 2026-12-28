# MQTTPlus

MQTTPlus 又名 MQTT+，是 IoTSharp 组织为 MQTTnet Broker 设计的服务端控制面。

项目站点规划为 https://mqtt.plus。首版目标是把 MQTTnet 已经提供的运行时能力组织成可观测、可审计、可扩展的管理工作台，并为多个 Broker 实例建立统一入口。

## 当前状态

当前仓库包含可运行的 MQTTnet Broker 最小骨架、管理 API 契约、竞品分析、架构路线图和可直接打开的控制台设计原型。多 Broker 聚合、持久化权限模型、TLS 证书工作流和生产部署仍按路线图推进。

## 产品承诺

- 通过控制台查看 Broker、客户端、会话、保留消息、消息流和运行指标
- 在确认影响范围后执行断开客户端、注入发布和保留消息维护
- 让每个管理动作都具备身份、原因、结果和审计记录
- 对本地 MQTTnet 实例、远程适配器和未来集群能力分别展示真实能力
- 保持 MQTT 3.1、3.1.1 和 MQTT 5 客户端的运行时兼容目标

MQTTPlus 不会伪造 MQTTnet 的集群能力，也不会把 MQTTX 这类客户端工具当作 Broker 控制台。

## 快速开始

需要本机安装 .NET 10 SDK。

~~~powershell
$env:MqttPlus__AdminToken = "change-this-local-token"
dotnet run --project src/MqttPlus.Server/MqttPlus.Server.csproj
~~~

服务启动后：

- 管理控制台在 http://localhost:8080
- 健康检查在 http://localhost:8080/healthz
- MQTT TCP 默认端口为 1883
- 管理 API 通过 Authorization: Bearer <token> 或 X-MqttPlus-Admin-Token 访问

管理 API 的完整令牌策略和生产部署约束见 AGENTS.md。

## 设计原型

直接打开 design-prototype/index.html，可以离线查看 MQTT+ 控制台的 Overview、实例选择、客户端表格、消息流和操作反馈。

界面规范见 docs/ui-design.md。

## 文档导航

- 竞品分析见 docs/competitive-analysis.md
- 架构和多 Broker 边界见 docs/architecture.md
- 界面设计规范见 docs/ui-design.md
- Sonnet.vip 同机部署方案见 docs/deployment-sonnet-vip.md
- 路线图见 ROADMAP.md
- 变更日志见 CHANGELOG.md
- 项目智能体约束见 AGENTS.md

## 目录结构

~~~text
src/MqttPlus.Server      ASP.NET Core 管理 API 与 MQTTnet Broker 宿主
design-prototype         无依赖的控制台视觉和交互原型
docs                     竞品、架构、UI 和部署文档
deploy                   容器与 Caddy 配置样例
~~~

## 许可证

项目代码和文档按 Apache License 2.0 发布。MQTTnet 仍遵循其自身许可证，第三方依赖以各自声明为准。
