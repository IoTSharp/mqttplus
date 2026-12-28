# MQTT+ 控制台页面需求与竞品提取

研究基线来自 EMQX Dashboard、HiveMQ Control Center、VerneMQ Live Administration、Cedalo Management Center、MQTTX 和 MQTTnet Server API。页面需求按 Broker 控制面的真实职责整理。

## 产品使用角色

| 角色 | 主要任务 | 默认权限 |
| --- | --- | --- |
| Platform Admin | 用户、角色、Broker、凭证和全局设置 | 全部 |
| Operator | 连接、主题、消息、保留消息和诊断 | 运行操作 |
| Observer | 只读监控和审计 | 只读 |
| Auditor | 审计、导出、策略变更记录 | 审计读 |

## 页面地图

### 认证

#### Login

目的在于建立 Identity Cookie 会话。

内容：

- 用户名
- 密码
- 记住本次会话
- 登录失败原因
- 账户锁定提示
- 当前租户或组织上下文

状态：

- 首次部署没有管理员
- 密码错误
- 账户锁定
- Broker 管理 API 未就绪
- 网络断开

### Observe

#### Overview

竞品来源是 EMQX Cluster Overview 和 HiveMQ Control Center 的运行总览。

内容：

- 当前 Broker 实例和实例类型
- Broker 启动时间、版本、监听器和健康
- 在线客户端数
- 活跃会话数
- 订阅数
- 入站、出站和消息速率
- 保留消息数
- 最近告警和事件
- 连接、消息、订阅趋势
- 数据时间和刷新窗口

关键操作：

- 切换 Broker 实例
- 暂停自动刷新
- 打开消息追踪
- 打开最近事件
- 进入客户端、主题和审计

#### Brokers

竞品来源是 EMQX 节点和 VerneMQ 监听器管理。

内容：

- Broker 卡片和列表
- managed、attached、remote、cluster 类型
- 管理端点
- MQTT TCP、TLS、WebSocket 监听器
- 健康、能力、最后回读和最近错误
- 组、权重和启用状态
- 适配器版本
- 凭证引用

关键操作：

- 注册 Broker
- 编辑实例元数据
- 进入 Broker 详情
- 启用或停用实例
- 测试健康和管理连接
- 选择组内目标

约束：

- 没有节点一致性证据时不能显示集群健康
- 权重选择不能替代健康回读

#### Broker Detail

内容：

- 监听器和协议
- 运行指标
- 客户端、会话和订阅摘要
- 适配器能力矩阵
- 远端时间和本地观察时间
- 事件时间线
- 配置版本和回滚点

### Operations

#### Clients

竞品来源是 EMQX Clients、HiveMQ 客户端分析和 MQTTX 连接工作区。

内容：

- Client ID
- 用户名
- 协议版本
- 来源地址
- 连接时间
- 最后收包和发包
- 入站、出站消息数
- 字节数
- 待发送队列
- 连接状态
- Broker 来源

关键操作：

- 打开客户端详情
- 断开客户端
- 加入诊断追踪
- 查看订阅
- 查看最近消息

筛选：

- Client ID
- 用户名
- IP
- 协议版本
- Broker
- 连接状态
- 连接时间范围

#### Client Detail

内容：

- 身份和认证方式
- 当前连接和网络信息
- MQTT 版本、Keep Alive、Clean Start
- 订阅列表
- 最近收发消息
- 字节和包统计
- 待发送队列
- 连接事件和断开原因

危险操作：

- 断开客户端
- 清理会话，需要 MQTT 语义和权限证据

#### Sessions

竞品来源是 VerneMQ Sessions。

内容：

- Client ID
- 会话创建时间
- 断开时间
- 过期时间
- 待发送消息
- Clean Start
- 会话来源 Broker

操作：

- 查看会话详情
- 终止会话
- 导出脱敏摘要

#### Subscriptions

竞品来源是 EMQX Subscriptions 和 VerneMQ 会话管理。

内容：

- 客户端
- 主题过滤器
- QoS
- No Local
- Retain As Published
- Retain Handling
- Subscription Identifier
- Broker 来源

操作：

- 查看客户端
- 查看主题
- 订阅追踪
- 在有权限时解除订阅

### Diagnose

#### Topics

这是 MQTT+ 的核心差异页。它把主题作为运行信号查看。

内容：

- 精确主题和过滤器搜索
- 主题层级树
- 最近消息时间
- 发布速率
- 发布者数量
- 订阅者数量
- QoS 分布
- 保留状态
- Broker 来源
- 主题属性和用户属性

交互：

- 加号和井号过滤器说明
- 主题路径复制
- 进入 Topic Detail
- 只读消息采样
- 打开短期追踪

约束：

- 主题大小写保持原样
- 搜索框不能把 MQTT 通配符改变成 SQL 模糊匹配

#### Topic Detail

内容：

- 主题路径
- 速率趋势
- 最近发布消息
- 发布者和订阅者
- QoS、Retain、Payload Format
- Response Topic 和 Correlation Data
- User Properties
- 保留消息摘要

消息内容查看：

- JSON 格式化
- 文本原文
- 十六进制
- Base64
- 二进制大小
- Content Type
- 截断提示
- 脱敏提示

操作：

- 复制主题
- 复制消息
- 在权限允许时发布测试消息
- 启动短时 trace

#### Message Trace

竞品来源是 EMQX 诊断和 VerneMQ Tracing。

内容：

- Broker
- Client ID
- 用户名
- 主题过滤器
- 时间窗口
- QoS
- Retain
- 方向
- 结果
- 延迟
- 协议包类型
- 脱敏 payload

操作：

- 开启追踪，默认最多 60 秒
- 暂停和结束追踪
- 过滤事件
- 导出脱敏结果

约束：

- 追踪一定有最大持续时间和最大事件数
- 原始 payload 默认不写审计
- 远端 trace 失败标记 UNKNOWN

#### Retained Messages

竞品来源是 EMQX Retained Messages 和 VerneMQ Retained Store。

内容：

- 主题
- QoS
- Payload 大小
- Content Type
- Message Expiry Interval
- 更新时间
- Broker 来源

操作：

- 查看消息内容
- 发布替换
- 清除保留消息
- 批量清除必须有上限和确认

### Security

#### Users

内容：

- 用户名
- 邮箱
- 显示名
- 角色
- 创建时间
- 最近登录
- 账户状态
- 锁定时间

操作：

- 创建用户
- 重置密码
- 启用或停用
- 解锁
- 分配角色
- 查看用户审计

#### Roles and Permissions

权限资源：

- overview.read
- broker.read
- broker.manage
- client.read
- client.disconnect
- topic.read
- message.trace
- message.publish
- retained.manage
- credential.manage
- user.manage
- audit.read
- settings.manage

权限范围：

- 全部 Broker
- 指定 Broker
- Broker 组
- 主题前缀
- 客户端组

#### Credentials

内容：

- 名称
- Scheme
- 用户名
- Secret Reference
- 用途
- 关联 Broker
- 最近验证
- 状态
- 创建人
- 轮换时间

约束：

- 页面永远不显示秘密值
- 只显示引用、状态和最后四位或安全摘要
- 凭证删除要显示影响的 Broker

#### Access Control

内容：

- 认证链
- 授权策略
- Client ID、用户名、IP 和主题条件
- Allow、Deny 和命中规则
- 策略草稿、差异、生效版本和回滚

#### Banned Clients

竞品来源是 EMQX Banned Clients 和 Flapping Detect。

内容：

- Client ID
- 用户名
- IP
- 原因
- 创建人
- 过期时间
- 当前状态

操作：

- 临时封禁
- 永久封禁
- 解除封禁
- 查看命中事件

### System

#### Audit

内容：

- 时间
- 用户
- 动作
- 资源
- Broker
- requestId
- 结果
- 原因
- 远端回执
- 变更前后差异

筛选：

- 用户
- Broker
- 动作
- 结果
- 时间
- 资源 ID

#### Settings

内容：

- 管理路径
- 刷新窗口
- 数据保留策略
- MQTT 监听器
- TLS 证书引用
- 日志级别
- 导出限制
- 主题追踪限制

配置变更：

- 草稿
- 差异
- 预检
- 发布
- 回滚
- 审计

#### Integrations

来源是 EMQX Integrations 和规则集成的运维部分。

MVP 内容：

- Prometheus
- Webhook
- OpenTelemetry
- 日志输出
- 健康检查
- SonnetDB 可选适配器

## 竞品能力和 MQTT+ 取舍

| 竞品能力 | MQTT+ 首版 |
| --- | --- |
| EMQX 集群监控 | 只展示 MQTT+ managed 实例和适配器真实能力 |
| EMQX 认证、授权和封禁 | 进入 M1 和 M2，先做 Identity、凭证引用和权限模型 |
| EMQX 规则和 Flow Editor | M4 只读集成观察，不提前复制规则引擎 |
| HiveMQ 客户端活动分析 | M1 做客户端详情、断开、趋势和诊断 |
| VerneMQ 会话、保留、监听器和 trace | M1 做真实状态回读和有上限的 trace |
| Cedalo 多实例控制中心 | M3 做 Broker 注册、适配器、凭证引用和组权重 |
| MQTTX 消息检查器 | Topic Detail 和 Message Trace 复用其调试体验 |
| ThingsBoard 租户设备模型 | 保持 Broker 控制面边界，未来通过集成接入 |

## 受控操作统一模板

每一个副作用按钮都显示：

1. 目标 Broker
2. 目标资源
3. 主题或 Client ID
4. 操作参数
5. 预计影响
6. 当前操作者
7. 认证方式
8. 是否支持撤销
9. requestId
10. 完成后的回读内容

## 页面验证矩阵

| 页面 | 加载 | 空 | 错误 | 无权限 | 就绪 | 危险操作 |
| --- | --- | --- | --- | --- | --- | --- |
| Overview | 是 | 是 | 是 | 是 | 是 | 否 |
| Brokers | 是 | 是 | 是 | 是 | 是 | 启停和删除 |
| Clients | 是 | 是 | 是 | 是 | 是 | 断开 |
| Client Detail | 是 | 是 | 是 | 是 | 是 | 断开和会话终止 |
| Topics | 是 | 是 | 是 | 是 | 是 | 否 |
| Topic Detail | 是 | 是 | 是 | 是 | 是 | 发布测试消息 |
| Message Trace | 是 | 是 | 是 | 是 | 是 | 开启追踪 |
| Retained | 是 | 是 | 是 | 是 | 是 | 清除和替换 |
| Users | 是 | 是 | 是 | 是 | 是 | 停用和重置 |
| Credentials | 是 | 是 | 是 | 是 | 是 | 轮换和删除 |
| Audit | 是 | 是 | 是 | 是 | 是 | 否 |
