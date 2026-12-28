# MQTTPlus NuGet 与发行版说明

## 交付物

| 交付物 | 作用 | 内容 |
| --- | --- | --- |
| MQTTPlus NuGet | 嵌入已有 ASP.NET Core 应用 | MQTTnet 管理封装、管理 API、EF Core Identity 模型、Broker 注册表、加权选择器、嵌入式控制台 |
| MqttPlus.Server | 独立 Broker 发行版 | MQTTnet + MQTTPlus 包、SQLite Identity 数据库、管理页面、MQTT TCP 监听器 |
| MQTT+ 控制台资源 | 管理界面 | 随 MQTTPlus DLL 的嵌入资源发布，不需要单独部署 Node 静态站点 |

控制台源码在 src/MQTTPlus.Client。Vue 3 构建输出到 src/MQTTPlus/wwwroot，MQTTPlus NuGet 项目再把这些文件编入 DLL。

## NuGet 包宿主集成

宿主需要注册自己的 EF Core 数据库或使用 MQTTPlus 提供的 SQLite 便捷重载：

~~~csharp
builder.Services.AddMqttPlusManagement(
    "Data Source=data/mqttplus.db",
    options =>
    {
        options.InstanceId = "embedded-broker";
        options.InstanceName = "Embedded MQTTnet";
        options.MqttPort = 1883;
        options.ManagementPath = "/mqttplus";
    });

var app = builder.Build();

app.UseAuthentication();
app.UseAuthorization();
app.UseMqttPlusManagement();
app.MapMqttPlusManagement();
~~~

MQTTPlus 使用 EF Core Identity 管理用户和会话。管理 API 的登录路径为管理路径下的 api/auth/login。登录成功后使用 Identity Cookie 访问其他管理接口。

## 独立发行版

MqttPlus.Server 默认从配置中读取：

- MqttPlus:InstanceId
- MqttPlus:InstanceName
- MqttPlus:MqttPort
- MqttPlus:ManagementPath
- MqttPlus:DatabasePath
- MqttPlus:BootstrapAdminUserName
- MqttPlus:BootstrapAdminPassword

首次启动时，如果两个 Bootstrap 字段都有值且用户不存在，发行版创建首个用户。生产环境应该从密钥管理系统注入密码，启动后应按轮换流程替换或清空引导配置。

## 发行构建

本地源码联调默认使用 ProjectReference：

~~~powershell
dotnet build src/MqttPlus.Server/MqttPlus.Server.csproj --configuration Release
~~~

前端先执行：

~~~powershell
cd src/MQTTPlus.Client
npm ci --ignore-scripts
npm run build
~~~

发行包使用 PackageReference：

~~~powershell
dotnet pack src/MQTTPlus/MQTTPlus.csproj --configuration Release --output artifacts/nuget
dotnet restore src/MqttPlus.Server/MqttPlus.Server.csproj -p:UseMqttPlusProjectReference=false --source "artifacts/nuget;https://api.nuget.org/v3/index.json"
dotnet publish src/MqttPlus.Server/MqttPlus.Server.csproj --configuration Release --no-restore --no-self-contained -p:UseMqttPlusProjectReference=false
~~~

发行验证必须确认：

- MQTTPlus nupkg 存在且版本正确
- MqttPlus.Server 关闭 ProjectReference 后仍能恢复
- MQTTPlus DLL 中包含嵌入式控制台资源
- 管理 API、Identity 数据库和 MQTT TCP 监听器在同一发行物中启动
- 运行镜像或目录不包含源代码副本作为隐藏依赖

## Broker 对接与负载模型

控制面支持登记：

- managed 代表 MQTTPlus 自己托管的 MQTTnet Broker
- attached 代表同机附着的已有 Broker
- remote 代表通过管理适配器接入的远端 Broker
- cluster 代表有节点和一致性证据的集群适配器

登记的凭证只保存 SecretReference。实际秘密来自外部密钥管理。

Broker group 使用 GroupId 和 Weight 表达候选节点。MQTTPlus 包提供 weighted-round-robin 选择器。当前选择器只返回控制面路由建议，实际跨 Broker 转发需要后续适配器实现：

- 健康检查和故障摘除
- MQTT 连接或管理 API 的认证
- 发布、订阅和断开操作
- 超时、取消和幂等
- 远端结果回读
- 会话和消息语义的兼容矩阵

没有上述证据时，不把 Broker group 描述成透明代理或高可用集群。

## 版本策略

- MQTTPlus NuGet 与 MqttPlus.Server 使用同一主版本线
- MQTTnet 升级先在包项目运行 API、Broker、Identity 和嵌入资源验证
- 发行版的 MQTTnet 版本与 MQTTPlus 包版本写入构建收据
- 生产镜像使用不可变版本或 digest，不使用只含 latest 的验收记录
