# MQTT 平台管理竞品分析

研究日期为 2026-12-29。结论来自竞品官方文档、公开仓库和本地 IoTSharp MQTTnet 代码。页面能力会随版本变化，涉及商业授权、集群和容量的判断应在选型时再次核对。

## 结论摘要

MQTT 管理平台的共同核心已经比较稳定：

1. 先显示集群或 Broker 总览，再下钻到客户端、会话、订阅和保留消息。
2. 把连接、认证、授权、监听器、告警、日志追踪和审计放在一个运维控制面。
3. 对消息注入、断开客户端、修改策略等动作提供确认、权限和结果反馈。
4. 将规则引擎、数据集成、桥接和插件作为扩展面，而不是把所有能力挤进客户端列表。
5. 多 Broker 场景需要明确实例边界、能力矩阵、来源时间和失败状态。

MQTTPlus 的机会在于，MQTTnet 已经给出很好的 .NET Broker 原语，但生态中缺少一个面向 MQTTnet 实例的开箱即用控制台。首版应先把单实例运营做扎实，再接入多个独立实例。

## 竞品对比

| 产品 | 控制面定位 | 公开的强项 | 多实例或集群呈现 | 可借鉴内容 | MQTTPlus 的处理 |
| --- | --- | --- | --- | --- | --- |
| EMQX Dashboard | Broker 内置管理控制台 | 集群概览、连接数、订阅、节点、系统指标、客户端、保留消息、告警、认证、授权、规则和数据集成 | 以集群为主视角，同时允许查看节点和客户端 | 以监控、访问控制、集成、管理、诊断和系统分组导航，功能开关驱动菜单 | 首版采用相近的信息分层，但只展示 MQTTnet 真实提供的能力，并增加能力矩阵 |
| HiveMQ Control Center | 随 Broker 提供的运维控制台 | 客户端活动分析、异常识别、断开指定客户端、访问控制和可扩展监控 | 以 HiveMQ 部署为主，强调在大连接规模下快速定位问题 | 以客户端行为和运维动作组织页面，默认安全绑定本地接口 | 把客户端详情、断开动作、连接健康和审计做成一条完整路径 |
| VerneMQ Live Administration | Broker 的实时管理和 HTTP 控制面 | 会话、保留消息、监听器、动态配置、HTTP API、追踪、Prometheus、健康和状态页 | 原生提供集群与节点管理语义 | 把可运行状态、动态配置和诊断入口拆开，支持机器化管理 | 为每个 Broker 实例定义管理适配器和能力声明，不隐藏远端差异 |
| Mosquitto | 轻量 Broker 核心 | 协议实现稳定，配置和插件边界清晰 | 核心本身不提供完整控制台 | 保持数据面简单，让管理工具通过明确接口附着 | MQTTPlus 通过 MQTTnet 管理适配器承接控制面，避免侵入 Broker 业务 |
| Cedalo Management Center for Mosquitto | Mosquitto 的独立商业管理工具 | 用 Web 控制台管理 Mosquitto 配置、用户、ACL 和运行实例 | 以独立管理中心聚合多个 Mosquitto 实例 | 管理平面与 Broker 平面分离，适合多实例注册和集中运维 | M3 采用独立控制面模型，区分托管、本地附着和远程代理 |
| MQTTX | MQTT 5 客户端工具 | Vue、Element、TypeScript、Electron、CLI 和 Web 客户端，连接、发布、订阅和调试体验成熟 | 它管理的是客户端连接工作区，不是 Broker 集群 | 连接配置、消息检查器、主题测试和开发者反馈 | 复用其客户端调试思路，但不把客户端工具冒充服务端控制台 |
| ThingsBoard 等 IoT 平台 | 设备和业务平台 | 租户、设备、规则链、数据看板和 MQTT 接入 | 关注业务租户和设备实例 | 设备身份、租户隔离、告警和业务视角 | MQTTPlus 保持 Broker 控制面边界，未来通过集成适配业务平台 |

## 对 .NET 和 MQTTnet 生态的观察

### MQTTnet

MQTTnet 官方 README 说明它同时提供 MQTT 客户端和服务器，支持 MQTT 5，并提供 TLS、TCP、WebSocket、连接客户端列表、身份验证扩展、保留消息持久化接口、消息拦截和订阅验证等能力。

当前 MQTTnet Server API 还提供这些可直接支撑首版控制面的原语：

- GetClientsAsync
- GetSessionsAsync
- GetRetainedMessagesAsync
- GetRetainedMessageAsync
- DisconnectClientAsync
- InjectApplicationMessage
- SubscribeAsync 和 UnsubscribeAsync
- ClientConnectedAsync、ClientDisconnectedAsync、ClientSubscribedTopicAsync、ClientUnsubscribedTopicAsync
- InterceptingPublishAsync、InterceptingSubscriptionAsync 和其他数据包拦截事件

这些接口适合做单实例状态和操作 API。它们没有替代多节点注册、远程连接凭据、跨实例审计、持久化权限策略和统一告警的控制面。

### IoTSharp 现有 MQTT 代码

本地 IoTSharp 代码已经使用 MQTTnet 5.2.0.1603，并通过 MQTTnet.AspNetCore.Routing 提供路由控制器。现有实现可以参考的部分包括：

- 通过 MQTTnet Server 事件接入连接校验、订阅授权、发布授权和出站投递
- 在测试中使用真实 TCP Broker 与 MQTT 客户端验证隔离和回包
- 在服务端注入消息时使用 InjectApplicationMessage，而不是直接操作内部客户端队列
- 把身份、设备、主题权限和业务数据库查询放在 Broker 事件边界

MQTTPlus 会复用这些可证实的工程经验，但不直接依赖 IoTSharp 的业务数据库结构。

## 能力优先级

| 能力 | M0 | M1 | M2 | M3 | 说明 |
| --- | --- | --- | --- | --- | --- |
| Broker 健康和版本 | 原型 | 真实回读 | 告警 | 多实例 | 先区分运行状态和版本身份 |
| 在线客户端 | 原型 | 真实列表 | 搜索、分组、诊断 | 聚合 | 不能只显示客户端自报名称 |
| 会话和订阅 | 原型 | 真实回读 | 授权分析 | 聚合 | 保留来源实例 |
| 消息注入 | 假数据 | 受保护 API | 审计和限流 | 远程超时 | 发布前展示主题、QoS 和目标 |
| 保留消息 | 假数据 | 真实回读 | 清理确认 | 适配器 | 清除操作必须可回读 |
| 认证授权 | 设计 | 基本令牌 | 用户、角色、ACL | 统一身份 | 默认拒绝 |
| 规则和数据集成 | 研究 | 不做 | 只读观察 | 适配器 | 避免早期堆叠复杂功能 |
| 集群和高可用 | 研究 | 不做 | 状态模型 | 明确适配 | 不能从 MQTTnet 单实例推断 |

## 产品决策

### 交付形态决策

MQTTPlus 采用可嵌入控制面与独立发行版分层的方式。可嵌入包对标独立管理中心的部署便利性，把管理 API 和前端静态资源放在同一个 NuGet 包中。独立发行版对标内置 Dashboard，把 MQTTnet Broker、Identity、控制台和运行状态作为一个可部署单元。

这种分层保留了两种使用方式。IoTSharp 或其他 ASP.NET Core 应用可以只引用管理包并接入自己的 Broker，运维服务器可以直接运行 MqttPlus.Server。远端 Broker 的连接和加权路由仍通过适配器提供，不能因为控制台可以登记节点就推断跨 Broker 数据面已经完成。

### 首版应该学习的内容

- 学习 EMQX 的导航分层和能力开关
- 学习 HiveMQ 的客户端运营和问题定位
- 学习 VerneMQ 的实时管理、健康、追踪和 HTTP 控制面
- 学习 Cedalo 的独立管理中心模式
- 学习 MQTTX 的连接调试和消息检查体验
- 学习 IoTSharp 现有 MQTT 代码的事件边界、授权时机和真实 TCP 测试方式

### 首版应该主动避免的内容

- 直接复制 EMQX 的规则引擎和数据集成范围
- 把静态指标卡当作真实监控系统
- 把 MQTTX 的客户端操作当作 Broker 管理
- 用一个公共 Token 代替角色、审计和实例隔离
- 先承诺集群扩展，再寻找 MQTTnet 的底层证据
- 直接依赖 sonnet.vip 的业务库或运行时密钥

## 研究来源

- MQTTnet 官方 README
  https://github.com/dotnet/MQTTnet
- MQTTnet Server API 源码
  https://raw.githubusercontent.com/dotnet/MQTTnet/master/Source/MQTTnet.Server/MqttServer.cs
- MQTTnet Server 示例
  https://raw.githubusercontent.com/dotnet/MQTTnet/master/Samples/Server/Server_Simple_Samples.cs
- EMQX Dashboard 概览
  https://docs.emqx.com/en/emqx/latest/dashboard/introduction.html
- EMQX Monitoring
  https://docs.emqx.com/en/emqx/latest/dashboard/monitoring.html
- EMQX Access Control
  https://docs.emqx.com/en/emqx/latest/dashboard/acloverview.html
- HiveMQ Control Center
  https://docs.hivemq.com/hivemq/latest/control-center/introduction.html
- VerneMQ 文档索引
  https://docs.vernemq.com/sitemap.md
- MQTTX 仓库和技术栈说明
  https://github.com/emqx/MQTTX
- IoTSharp MQTTnet.AspNetCore.Routing 本地仓库
  D:\GitHub\MQTTnet.AspNetCore.Routing
