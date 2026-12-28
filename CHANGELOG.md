# 变更日志

本文件记录面向使用者和维护者的可读变化。

## [Unreleased]

暂无未发布的功能说明。

## [0.1.0] - 2026-12-29

### 新增

- 建立 MQTTPlus 项目定位、智能体约束和路线图
- 完成 EMQX、HiveMQ、VerneMQ、Mosquitto 管理工具、MQTTX 和 MQTTnet 生态的竞品研究
- 增加 MQTTnet Broker 最小宿主和管理 API 骨架
- 增加 MQTTPlus NuGet 管理类库，把 API 和静态控制台资源嵌入同一个动态库
- 增加 MqttPlus.Server 独立发行版宿主，组合 MQTTnet 和 MQTTPlus 包
- 增加 EF Core Identity 用户登录、用户管理、Broker 注册、凭证引用和加权 Broker 选择器
- 增加客户端、会话、保留消息、指标、断开和注入发布的控制面契约
- 增加 MQTT+ 控制台静态设计原型
- 增加界面设计令牌、响应式断点和操作反馈规范
- 增加与 sonnet.vip 共用服务器的部署蓝图和 Caddy 配置片段

### 验证边界

- 本地代码构建以仓库实际回读结果为准
- 竞品能力来自官方文档和公开仓库页面
- 生产域名、GitHub 公开仓库和同机部署状态不在本地文档写入前视为已完成
- 远端 Broker 的实际消息代理、跨实例会话迁移和业务负载均衡仍为 NOT_RUN
