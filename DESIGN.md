# MQTT+ 前端设计系统

## 设计目标

MQTT+ 是 Broker 控制面。页面首先服务于值班、排障和受控操作，信息密度要高，决策路径要短，危险动作必须有影响范围和回读。

视觉方向命名为 Signal Room。它结合深色工业控制台、冰蓝协议数据和荧光黄绿健康信号，避免营销站式的大面积渐变和空洞卡片。

## 技术栈

- Vue 3
- TypeScript
- Vite
- Vue Router
- Pinia
- Element Plus
- Apache ECharts
- Sass
- Vitest 和 Vue Test Utils
- Playwright 或项目等效浏览器截图验证

Vue 组件使用 Composition API 和 Single-File Components。共享状态只进入 Pinia。后端调用集中在 src/api，页面组件不得直接拼接 fetch URL。

## 语义令牌

### 颜色

| 令牌 | 值 | 用途 |
| --- | --- | --- |
| canvas | #0a0e0d | 全局画布 |
| canvas-soft | #0f1512 | 侧栏和输入背景 |
| panel | #121817 | 卡片 |
| panel-raised | #19211e | 浮层和重点行 |
| ink | #edf4ec | 主文字 |
| ink-muted | #9aaba0 | 次级文字 |
| ink-faint | #607168 | 说明文字 |
| signal | #c8ff3d | 健康、选中和主操作 |
| protocol | #8ce7ff | MQTT 协议、地址和数据 |
| caution | #ffbd6b | 等待、老化和警告 |
| danger | #ff7777 | 错误和破坏性操作 |
| line | rgba(222, 244, 231, .12) | 分隔线 |

### 间距

基础刻度为 4px，组件只使用以下登记值：

4, 8, 12, 16, 20, 24, 32, 40, 48, 64

父布局控制子项间距，组件控制自身内边距。禁止在页面中增加未登记的任意间距。

### 形状和尺寸

| 项目 | 规格 |
| --- | --- |
| 侧栏 | 248px |
| 顶栏 | 72px |
| 页面边距 | 32px，窄屏为 16px |
| 大卡片圆角 | 18px |
| 小控件圆角 | 10px |
| 状态胶囊 | 999px |
| 触控目标 | 最小 40px |
| 表格行 | 64px，诊断密集表为 48px |
| 字体 | IBM Plex Sans、IBM Plex Mono，系统回退仅用于缺字 |

## 页面骨架

桌面采用侧栏、主工作区和上下文面板的三段关系。常用操作固定在顶栏，实例上下文始终可见。

- AppShell
- SidebarNavigation
- TopCommandBar
- BrokerScopeSelector
- PageHeader
- MetricCard
- DataTableToolbar
- DataTable
- DetailDrawer
- ConfirmActionDialog
- AuditTimeline
- EmptyState
- ErrorState

## 响应式断点

| 断点 | 行为 |
| --- | --- |
| 1440px 以上 | 侧栏、主工作区和右侧事件上下文并列 |
| 1080px 到 1439px | 右侧上下文移到主工作区末尾 |
| 720px 到 1079px | 侧栏收缩，指标卡两列 |
| 719px 以下 | 侧栏变为抽屉，指标卡单列，表格横向滚动 |
| 390px | 重点操作保留在视口内，详情改为底部抽屉 |

## 交互不变量

- 任何副作用操作都经过 ConfirmActionDialog
- 对话框显示 Broker、目标、主题、QoS、影响范围和撤销条件
- 操作成功后展示 requestId 和回读结果
- 远端超时显示 UNKNOWN
- 表格搜索只改变展示过滤，不改变主题匹配语义
- 主题、Client ID、用户名和凭证引用使用等宽字体
- 焦点环使用 signal 色，保持 2px 可见边界
- 空状态和错误状态都给出下一步
- 不使用无界自动刷新，默认刷新窗口为 10 秒，可暂停

## 前端目录

~~~text
src/MQTTPlus.Client
  src/api            版本化 API 客户端和 DTO
  src/components     可复用控制台组件
  src/layouts        AppShell 和登录布局
  src/router         路由与权限元数据
  src/stores         Pinia 状态
  src/styles         令牌和 Element Plus 覆盖
  src/views          业务页面
~~~

构建产物输出到 src/MQTTPlus/wwwroot，由 MQTTPlus NuGet 项目作为嵌入资源打包。

## 验收范围

每次改动至少检查：

- Overview
- Brokers
- Clients
- Topics
- Message trace
- Users
- Credentials
- Audit

尺寸至少覆盖 1440×1000、1280×800、1024×768、390×844。每个状态覆盖加载、空、错误、权限不足、数据就绪和副作用操作反馈。
