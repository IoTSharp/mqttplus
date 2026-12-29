# mqtt.plus 与 sonnet.vip 同机部署方案

## 当前证据

当前 sonnet.vip 项目把生产连接目标记录为“迁移目标生产主机”，SSH 端口为 22，用户为 ubuntu，应用目录为 /opt/sub2api。实际主机地址由运维侧凭据和当前连接配置提供，仓库不保存真实 IP。当前 Compose 使用 frontend、backend 和 ai-egress 网络，Caddy 监听 80 和 443。

这些信息来自本地部署记录，只能用于规划和目标核对。部署前必须从运维凭据和服务器实时状态重新确认目标身份、主机指纹、活动 Compose 和 Caddy 配置。

本次创建 MQTTPlus 仓库没有修改 D:\source\sonnet.vip。该目录当前存在其他任务的未提交改动，不能通过覆盖式复制完成部署。

## 旧目标处理

103.120.82.100:22000 属于历史香港过渡入口，已经从 MQTTPlus 的当前部署目标中移除。本文不执行旧服务器资源删除，也不向旧入口发送命令。后续部署只使用 sonnet.vip 项目当前记录的迁移目标生产主机。

发行物由两层组成。MQTTPlus NuGet 包承载管理 API、EF Core Identity 和嵌入式控制台，MqttPlus.Server 发行版再组合 MQTTnet 与 MQTTPlus 包启动 Broker。服务器上只需要部署 MqttPlus.Server 发行物和它的 SQLite 数据目录，不需要单独部署前端站点。

## 推荐入口

| 入口 | 用途 | 方式 |
| --- | --- | --- |
| https://mqtt.plus | MQTTPlus 管理控制台和 API | Caddy 反向代理到 mqttplus:8080 |
| mqtt.plus:1883 | MQTT TCP 明文 | 防火墙和 MQTTnet 监听器单独控制 |
| mqtt.plus:8883 | MQTT TCP TLS | M1 配置证书后开放 |
| wss://mqtt.plus/mqtt | MQTT WebSocket | M1 通过 Caddy HTTPS 升级 |

HTTP 反向代理可以转发 WebSocket。它不会自动转发原始 MQTT TCP，因此 1883 和 8883 不能只改 Caddyfile。

## Compose 设计

新增 mqttplus 服务时保持独立数据和环境变量：

~~~yaml
services:
  mqttplus:
    image: ghcr.io/iotsharp/mqttplus:0.1.0
    restart: unless-stopped
    environment:
      ASPNETCORE_URLS: http://0.0.0.0:8080
      MqttPlus__MqttPort: 1883
      MqttPlus__BootstrapAdminUserName: \${MQTTPLUS_ADMIN_USER:?set MQTTPLUS_ADMIN_USER}
      MqttPlus__BootstrapAdminPassword: \${MQTTPLUS_ADMIN_PASSWORD:?set MQTTPLUS_ADMIN_PASSWORD}
      MqttPlus__ManagementPath: /
      MqttPlus__DatabasePath: /app/data/mqttplus.db
      TZ: \${TZ:-Asia/Shanghai}
    expose:
      - "8080"
    ports:
      - "1883:1883"
    volumes:
      - ./data/mqttplus:/app/data
    networks:
      - frontend
    healthcheck:
      test: ["CMD", "wget", "-q", "-Y", "off", "-T", "5", "-O", "/dev/null", "http://127.0.0.1:8080/healthz"]
      interval: 30s
      timeout: 10s
      retries: 5
      start_period: 20s

networks:
  frontend:
    external: true
    name: sonnet-vip-sub2api_frontend
~~~

实际 Compose 服务名、镜像摘要、网络名称、数据目录和健康命令需要在服务器上以当前有效配置为准。示例不能直接覆盖线上文件。

## Caddy 合并片段

将以下站点块合并到活动 Caddyfile，保留 sonnet.vip、tibo.pw、art.sonnet.vip 和 jekyllnet.help 的现有站点：

~~~caddy
mqtt.plus {
    encode zstd gzip

    header {
        Strict-Transport-Security "max-age=31536000; includeSubDomains"
        X-Content-Type-Options "nosniff"
        X-Frame-Options "DENY"
        Referrer-Policy "strict-origin-when-cross-origin"
    }

    reverse_proxy mqttplus:8080
}
~~~

管理 API 后续应增加独立认证和跨域策略。MVP 不应把公共 CORS 规则复制到 MQTTPlus 管理入口。

## 变更前门禁

1. 核对 DNS、SSH 用户、端口、主机指纹和目标目录
2. 读取服务器活动 Caddy 配置和 Compose 生效配置
3. 记录当前容器 ID、镜像摘要、健康状态、重启次数和最近错误
4. 备份活动 Caddyfile、Compose override、环境变量引用和 MQTTPlus 数据目录
5. 确认 80、443、1883 和未来 8883 的防火墙计划
6. 确认域名证书可以覆盖 mqtt.plus
7. 记录本地提交 SHA 和待部署镜像摘要

## 变更后回读

- 回读 Caddy 活动配置，确认只新增 mqtt.plus 路由
- 回读 Compose 生效配置，确认令牌来自服务器密钥管理
- 回读镜像 ID 或 digest，确认运行容器使用该身份
- 回读容器 running、healthy、重启次数、OOM 和最近错误
- 回读 http://127.0.0.1:8080/healthz 或容器内等价健康入口
- 从公网访问 https://mqtt.plus/healthz
- 使用受控 MQTT 客户端验证 TCP 连接、认证、订阅和发布回环
- 记录回滚配置可读并能恢复
- 将控制台 HTTP 健康和真实 MQTT 业务验收分开记录

## 当前状态

- 方案和配置样例已写入本仓库
- 生产服务器变更为 NOT_RUN
- DNS 和证书变更为 NOT_RUN
- 公网 MQTT TCP、TLS 和 WebSocket 验收为 NOT_RUN
- 2026-12-29 未对当前迁移目标生产主机执行 SSH 登录，等待运维侧提供当前目标的受控连接配置，远程部署保持 BLOCKED
