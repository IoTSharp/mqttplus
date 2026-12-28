# MQTTPlus 架构说明

## 目标

MQTTPlus 将 MQTTnet 的 Broker 运行时能力包装成一个可审计的管理控制面。控制面负责身份、实例注册、操作确认、指标查询和审计。数据面负责 MQTT 协议连接、会话、订阅、消息分发和保留消息。

## 两种交付形态

### MQTTPlus NuGet 包

MQTTPlus NuGet 是可嵌入的动态库。它把管理后端和前端静态资源作为同一个包发布：

- MQTTnet Broker 运行时封装和状态 API
- ASP.NET Core 管理路由和认证入口
- EF Core Identity 用户模型、登录和用户管理 API
- Broker 注册、凭证引用、组权重和加权选择器
- 通过 EmbeddedFileProvider 提供的管理控制台静态文件

宿主应用只需注册 EF Core DbContext、调用 AddMqttPlusManagement、启用认证中间件并映射管理端点，就可以把控制面嵌入既有 ASP.NET Core 应用。

### MqttPlus.Server 发行版

MqttPlus.Server 是面向部署的独立宿主。它组合 MQTTnet NuGet 和 MQTTPlus NuGet，默认启动一个 MQTTnet Broker，同时托管管理 API、嵌入式控制台和 SQLite Identity 数据库。

开发构建通过 ProjectReference 使用仓库内的 MQTTPlus 源码。发行构建切换到 PackageReference，先恢复 MQTTnet 与 MQTTPlus 包，再发布可运行的服务器版本。

## 首版部署形态

~~~text
浏览器
   |
   | HTTPS
   v
Caddy / mqtt.plus
   |
   v
MQTTPlus Server
   |-- ASP.NET Core 管理 API
   |-- MQTT+ 控制台静态资源
   |-- MQTTnet Server
   |-- 运行时指标和审计事件
   |
   |-- MQTT TCP 1883
   |-- MQTT TLS 8883，M1
   |-- MQTT WebSocket，M1
~~~

首版单进程内托管一个 MQTTnet Server。它的目的在于验证 Broker 生命周期、控制面权限和基础运维体验。

## 多 Broker 模型

多 Broker 不是把多个对象放在一个下拉框里。每个 Broker 实例都必须有独立身份、连接方式、能力声明、健康状态、时间来源和失败原因。

### 实例类型

| 类型 | 含义 | 控制能力 | 首次实现 |
| --- | --- | --- | --- |
| managed | MQTTPlus 进程创建并托管 MQTTnet Server | 读状态、断开、发布、保留消息、配置和审计 | M1 |
| attached | 同一主机上已有 MQTTnet 进程，通过受控管理端口附着 | 取决于适配器 | M3 |
| remote | 远端 Broker 通过 HTTP、插件或 Agent 接入 | 取决于远端契约 | M3 |
| cluster | Broker 自己提供节点和一致性语义 | 取决于集群适配器 | M5 |

控制台必须把类型显示在实例详情中。没有集群协议的 managed 实例只能显示单实例。

### 对接和负载均衡边界

MQTTPlus 先提供 Broker 注册和选择模型。注册记录保存 Broker 类型、管理端点、凭证引用、组标识、权重和启用状态。加权选择器只从启用且权重大于零的节点中选择，默认使用加权轮询。

真实远端管理需要实现适配器。适配器必须提供健康回读、客户端查询、发布、断开、超时和取消语义。没有这些证据时，选择器只能作为控制面路由建议，不能宣称已经完成跨 Broker 消息代理、会话迁移或业务级负载均衡。

### 能力矩阵

建议每个实例返回以下能力：

- client.list
- client.disconnect
- session.list
- subscription.list
- retained.list
- retained.delete
- message.inject
- auth.configure
- listener.configure
- metrics.read
- logs.trace
- cluster.nodes
- cluster.rebalance

UI 对不支持的能力显示原因和适配器版本，不使用灰掉按钮来掩盖不确定性。

## 运行时模块

### MqttBrokerRuntime

职责包括：

- 创建和持有 MQTTnet Server
- 读取在线客户端、会话和保留消息
- 执行断开客户端和 Broker 注入发布
- 订阅 MQTTnet 事件并更新内存指标
- 暴露安全的控制面 DTO

它不负责登录、角色和持久化权限策略。

### Admin API

首版提供以下最小入口：

| 方法 | 路径 | 用途 |
| --- | --- | --- |
| GET | /healthz | 进程和 Broker 状态探针 |
| GET | /api/overview | 实例、在线客户端、会话、保留消息和计数器 |
| GET | /api/clients | 在线客户端状态 |
| POST | /api/clients/{clientId}/disconnect | 断开一个客户端 |
| GET | /api/retained | 保留消息摘要 |
| POST | /api/messages/publish | 通过 Broker 注入消息 |

所有 API 都要在后续版本增加版本前缀、请求 ID、权限检查和审计上下文。MVP 的管理令牌只是本地骨架，不能作为生产身份体系。

### 事件模型

Broker 事件记录：

- eventId
- instanceId
- occurredAt
- actor
- clientId
- topic
- action
- result
- reason
- correlationId
- source

原始 payload 默认不进审计日志。需要诊断时使用短期、脱敏、限时的消息追踪。

## 数据存储决策

M0 和 M1 使用 EF Core SQLite，存储以下控制面数据：

- BrokerInstance
- Listener
- AdminUser
- Role
- Permission
- AccessPolicy
- AuditEvent
- CertificateReference
- IntegrationEndpoint

消息 payload、会话队列和 MQTTnet 内部状态不写入控制面数据库。保留消息持久化需要单独的 Broker 存储适配器和恢复测试。

SonnetDB 在 M4 作为可选指标与审计存储适配器评估。MQTTPlus 不直接共享 sonnet.vip 的业务数据库。

## 安全模型

### M0

- 管理 API 使用 EF Core Identity Cookie 会话
- 发行版通过显式 BootstrapAdminUserName 和 BootstrapAdminPassword 建立首个管理员
- 健康探针不返回敏感数据
- 控制台不内置默认生产凭据
- 所有管理请求使用 HTTPS 和认证会话

### M1

- 用户、角色和权限
- HTTPS 和 MQTT TLS
- 证书引用而不是证书内容入库
- 令牌轮换和过期
- 管理动作二次确认
- 审计事件不可由普通用户删除

### M2

- Broker、租户、主题和客户端组的授权范围
- OIDC 或 ASP.NET Core Identity
- 只读观察者与运维执行者分离
- 高风险动作的审批和双人确认

## 失败边界

| 场景 | 控制面行为 |
| --- | --- |
| Broker 未启动 | API 返回明确未就绪状态，不能显示伪造的零指标 |
| 断开目标不存在 | 返回可区分的 not_found，不能当成成功 |
| 远程调用超时 | 标记 UNKNOWN，保留请求 ID，禁止自动重试副作用操作 |
| 令牌错误 | 401，响应中不泄露令牌配置 |
| 主题为空或包含非法通配符 | 400，发布 API 不修改输入 |
| 多实例部分失败 | 按实例返回结果和失败原因，不把整体标记为成功 |
| 进程重启 | 运行指标归零并标记窗口起点，持久化对象另行恢复 |

## 版本和兼容矩阵

首版基线为：

| 组件 | 版本 |
| --- | --- |
| .NET | 10 |
| ASP.NET Core | 10 |
| MQTTnet | 5.2.0.1603 |
| MQTT | 3.1、3.1.1、5.0 目标 |
| 管理 API | 0.1 内部骨架 |

升级 MQTTnet 时必须重新验证：

- Server API 编译
- 认证和授权回调
- 客户端列表和会话状态
- 保留消息读写
- 断开与注入发布
- TCP、TLS、WebSocket
- 长连接和取消行为
