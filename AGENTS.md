# MQTTPlus Agent Guide

## 项目定位

MQTTPlus 又名 MQTT+，是 IoTSharp 组织面向 MQTTnet Broker 的控制面项目。产品站点规划为 https://mqtt.plus。

本仓库的首要用户是负责 Broker 运行、故障诊断、权限配置和发布维护的工程师。控制台需要让运维人员在确认影响范围后完成操作，并保留审计证据。

## 事实来源和范围

- 本仓库是 MQTTPlus 的唯一开发基线。不要把 D:\GitHub\IoTSharp、D:\source\SonnetDB 或 D:\source\sonnet.vip 作为 MQTTPlus 的源码基线。
- MQTTPlus 首版只承诺管理 MQTTPlus 自己托管的 MQTTnet 实例。远程 Broker 通过适配器接入，多实例健康状态与能力差异必须显式展示。
- 任何页面、API 或文档都不能把多个独立实例描述成 MQTTnet 原生集群。集群能力必须有运行时和协议证据。
- docs/competitive-analysis.md 记录竞品证据，docs/architecture.md 记录当前架构边界，docs/ui-design.md 记录视觉和交互规范，ROADMAP.md 记录排期基线。

## 技术基线

- 后端使用 C#、ASP.NET Core 和 .NET 10。
- Broker 内核使用 MQTTnet 5.2.0.1603，后续升级必须先核对 API 变化、兼容矩阵和性能回归。
- 前端静态资源和管理后端打包在 MQTTPlus NuGet 动态库中，资源使用嵌入文件提供器发布。生产前端工程仍以 Vue 3、TypeScript 和可审计的 API 客户端层为演进目标。
- MqttPlus.Server 是独立发行版宿主，它组合 MQTTnet NuGet 包和 MQTTPlus NuGet 包，启动一个自身可管理的 MQTT Broker。
- 默认身份体系使用 EF Core Identity。发行版首版使用独立 SQLite 控制面数据库，后续可切换到其他 EF Core provider。
- 单实例首版使用本地控制面存储。不得直接复用 sonnet.vip 的业务数据库、密钥或运行目录。
- MQTT TCP、MQTT over TLS、WebSocket 和管理 API 是不同的入口，不能把 HTTP 反向代理当成原始 MQTT TCP 代理。

## 安全不变量

- 管理 API 默认需要 EF Core Identity 认证。开发环境可以通过显式 BootstrapAdminUserName 和 BootstrapAdminPassword 建立首个管理员，生产环境必须使用 HTTPS、强密码策略和后续的 OIDC 或等价企业身份接入。
- 凭据、私钥、证书内容、管理员令牌和真实生产数据不得进入仓库、截图、日志、测试夹具或命令行。
- 断开客户端、删除保留消息、修改监听器、发布消息和变更权限都属于有副作用操作。必须有明确的 API、确认状态、审计事件和失败回读。
- Broker 凭证只保存引用、用途和状态，秘密值由外部密钥管理提供。禁止把远端 Broker 密码当作普通配置入库。
- 不允许使用客户端自报的 Client ID 作为管理身份。认证身份、Broker 实例身份和客户端展示名称必须分开。
- 主题名的大小写和 MQTT 通配符语义必须保持协议原样。展示层可以增加搜索，但不能静默改变匹配规则。
- 批量操作必须有明确的最大条数、截止时间、取消路径和单批审计摘要。禁止无界轮询、无界重试和无限制导出。

## 开发流程

1. 修改前检查当前分支、HEAD、工作树、适用 AGENTS.md 和已有未提交改动。
2. 先改契约和测试，再改实现。跨模块改动说明控制面、数据面、存储和部署影响。
3. 每次写入后重新读取关键文件。提交前检查 git diff --check、精确 diff 和 git status。
4. 只提交本任务拥有的文件。不要使用宽泛 git add，不要 reset、clean 或覆盖其他任务的文件。
5. 推送后独立回读远端分支 SHA。SHA 一致只证明 Git 引用一致，不能证明构建、部署或业务验收。
6. 生产部署按 docs/deployment-sonnet-vip.md 执行。先记录源码 SHA、镜像摘要、有效 Compose 和当前容器状态，再变更并分层回读。

## 验证要求

- 后端改动至少运行 Release 构建、NuGet pack 和相关测试。
- Broker 行为要覆盖认证、连接、订阅、发布、断开、保留消息、超时和取消路径。
- 管理 API 要覆盖未认证、错误令牌、空输入、极值输入、运行时未就绪和重复操作。
- UI 改动必须按 docs/ui-design.md 检查桌面、平板和手机尺寸，并实际打开截图检查对齐、滚动、焦点、对比度和错误状态。
- 验证结果分为 PASS、FAIL、UNKNOWN、NOT_RUN 和 BLOCKED。成功退出码不能单独证明 Broker、远程服务或现场行为成功。
- 不使用 Graphify 或任何 Graphify 相关服务、插件、钩子、查询和产物。

## NuGet 与发行版边界

- MQTTPlus NuGet 包是可嵌入控制面。它包含管理 API、EF Core Identity 模型、Broker 适配器契约、嵌入式控制台资源和 MQTTnet 运行时封装。
- MqttPlus.Server 是发行版宿主。开发构建可以通过 ProjectReference 使用同一仓库源码，发行构建必须能切换到 PackageReference 并从 MQTTnet 与 MQTTPlus 包恢复。
- 远端 Broker 管理和加权选择器属于控制面能力。没有远端协议、健康回读和实际消息路径证据时，不得宣称已经完成跨 Broker 代理或业务级负载均衡。
- 用户、凭证引用、Broker 注册和组权重使用 EF Core 持久化。凭证秘密和真实连接数据不能写入测试夹具、文档或截图。

## 部署边界

- 规划入口是 https://mqtt.plus。控制台走 HTTPS，WebSocket 走 HTTPS 升级，原始 MQTT TCP/TLS 端口单独暴露并由防火墙控制。
- 规划与 sonnet.vip 共用服务器和 Caddy，但使用独立 Compose 服务、网络、数据目录、环境变量和备份目录。
- 未确认目标主机、DNS、证书、端口和当前活动 Caddy 配置前，不得覆盖整份 Caddyfile。
- 部署、重启和回滚之后都必须核对有效配置、镜像身份、容器身份、健康状态、日志和公网回读。仅出现 HTTP 200 不能证明 MQTT 业务可用。
