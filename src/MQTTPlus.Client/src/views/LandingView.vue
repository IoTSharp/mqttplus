<script setup lang="ts">
import { useRouter } from "vue-router";

const router = useRouter();
const capabilities = [
  { tag: "01", title: "Observe", text: "Broker、客户端、会话、订阅、主题和消息速率集中回读。" },
  { tag: "02", title: "Diagnose", text: "Topic 内容、MQTT 属性、消息追踪和保留消息都在同一工作台。" },
  { tag: "03", title: "Control", text: "断开客户端、发布测试消息、管理凭证和权限，每个动作都有审计。" }
];
</script>

<template>
  <div class="landing-page">
    <header class="landing-nav">
      <div class="landing-brand">MQTT<span>+</span><small>signal room</small></div>
      <div class="landing-nav__actions">
        <el-button @click="router.push('/login')">Sign in</el-button>
        <el-button type="primary" @click="router.push('/register')">Start free</el-button>
      </div>
    </header>

    <main>
      <section class="landing-hero">
        <div class="landing-grid" />
        <div class="landing-hero__copy">
          <div class="page-header__eyebrow">MQTTnet Broker control plane</div>
          <h1>See the signal.<br /><em>Control the Broker.</em></h1>
          <p>MQTT+ 把 MQTTnet Broker、客户端、主题、消息诊断和 Identity 权限管理收进一个可嵌入、可独立部署的控制面。</p>
          <div class="landing-hero__actions">
            <el-button type="primary" size="large" @click="router.push('/register')">免费注册 · 10 MB</el-button>
            <el-button size="large" @click="router.push('/login')">进入控制台</el-button>
          </div>
          <div class="landing-free"><span class="scope-dot" /> 新用户注册即送 10 MB 试用流量 · 用完即停</div>
        </div>
        <div class="landing-console">
          <div class="console-top"><span>MQTT+</span><span class="console-online">● ONLINE</span><span>prod-east-01 · MQTTnet</span></div>
          <div class="console-metrics"><strong>4,892<small>connected clients</small></strong><strong>6.24M<small>messages / min</small></strong><strong>42%<small>Broker load</small></strong></div>
          <div class="console-chart"><i v-for="n in 28" :key="n" :style="{ height: 18 + ((n * 17) % 60) + '%' }" /></div>
          <div class="console-table"><span>CLIENT ID</span><span>STATE</span><span>TOPIC</span><span>MESSAGE</span><b>sensor-temp-034</b><b class="console-online">ONLINE</b><b>telemetry/line1/temperature</b><b>23.8 °C</b><b>gw-plant-a</b><b class="console-online">ONLINE</b><b>events/line1/alarm</b><b>accepted</b></div>
        </div>
      </section>

      <section class="landing-capabilities">
        <div v-for="item in capabilities" :key="item.tag" class="landing-capability">
          <span>{{ item.tag }}</span><h2>{{ item.title }}</h2><p>{{ item.text }}</p>
        </div>
      </section>

      <section class="landing-cta">
        <div><div class="page-header__eyebrow">Free trial lane</div><h2>Start with 10 MB.<br /><em>Bring the rest when you are ready.</em></h2><p>购买流量功能正在接入支付适配器，当前页面显示敬请期待。</p></div>
        <el-button type="primary" size="large" @click="router.push('/register')">创建 MQTT+ 账户</el-button>
      </section>
    </main>

    <footer class="landing-footer"><span>MQTT+ · IoTSharp</span><span>Built for MQTTnet operations</span></footer>
  </div>
</template>

<style scoped>
.landing-page { min-height:100vh; padding:0 6vw; overflow:hidden; background:radial-gradient(circle at 72% 25%,rgba(200,255,61,.12),transparent 26rem),var(--canvas); }
.landing-nav { position:relative; z-index:1; display:flex; align-items:center; justify-content:space-between; max-width:1500px; margin:auto; padding:28px 0; border-bottom:1px solid var(--line); }
.landing-brand { display:flex; align-items:baseline; gap:8px; font-size:22px; font-weight:700; letter-spacing:-.05em; }
.landing-brand span,.landing-hero em,.landing-cta em { color:var(--signal); font-style:normal; }
.landing-brand small { color:var(--ink-faint); font:10px "IBM Plex Mono",monospace; letter-spacing:.1em; text-transform:uppercase; }
.landing-nav__actions { display:flex; gap:8px; }
.landing-hero { position:relative; display:grid; grid-template-columns:1fr 1fr; gap:6vw; align-items:center; max-width:1500px; min-height:680px; margin:auto; }
.landing-grid { position:absolute; inset:10% 0 -20%; opacity:.3; pointer-events:none; background-image:linear-gradient(rgba(222,244,231,.05) 1px,transparent 1px),linear-gradient(90deg,rgba(222,244,231,.05) 1px,transparent 1px); background-size:48px 48px; transform:perspective(700px) rotateX(55deg) scale(1.4); }
.landing-hero__copy,.landing-console { position:relative; z-index:1; }
.landing-hero h1 { margin:20px 0 18px; font-size:clamp(48px,7vw,100px); line-height:.9; letter-spacing:-.09em; }
.landing-hero__copy p { max-width:520px; color:var(--ink-muted); font-size:18px; line-height:1.7; }
.landing-hero__actions { display:flex; gap:10px; margin-top:28px; }
.landing-free { display:flex; align-items:center; gap:8px; margin-top:20px; color:var(--ink-muted); font:11px "IBM Plex Mono",monospace; }
.landing-console { padding:14px; border:1px solid var(--line-strong); border-radius:18px; background:rgba(18,24,23,.85); box-shadow:0 40px 120px rgba(0,0,0,.35); transform:rotate(1.5deg); }
.console-top { display:flex; justify-content:space-between; gap:12px; padding:8px 10px 15px; border-bottom:1px solid var(--line); color:var(--ink-muted); font:11px "IBM Plex Mono",monospace; }
.console-online { color:var(--signal); }
.console-metrics { display:grid; grid-template-columns:repeat(3,1fr); gap:8px; padding:20px 10px; }
.console-metrics strong { font:600 26px "IBM Plex Mono",monospace; }
.console-metrics small { display:block; margin-top:5px; color:var(--ink-faint); font:10px "IBM Plex Sans",sans-serif; }
.console-chart { display:flex; align-items:end; gap:3px; height:170px; padding:15px; border-top:1px solid var(--line); border-bottom:1px solid var(--line); background:linear-gradient(rgba(140,231,255,.08) 1px,transparent 1px); background-size:100% 25%; }
.console-chart i { flex:1; min-height:12px; border-radius:3px 3px 0 0; background:linear-gradient(var(--signal),rgba(200,255,61,.15)); }
.console-table { display:grid; grid-template-columns:1.3fr .7fr 1.8fr .8fr; gap:10px; padding:16px 10px 8px; color:var(--ink-muted); font:10px "IBM Plex Mono",monospace; }
.console-table b { color:var(--ink); font-weight:400; }
.landing-capabilities { display:grid; grid-template-columns:repeat(3,1fr); gap:12px; max-width:1500px; margin:0 auto; }
.landing-capability { padding:25px; border:1px solid var(--line); border-radius:18px; background:var(--panel); }
.landing-capability span { color:var(--signal); font:11px "IBM Plex Mono",monospace; }
.landing-capability h2 { margin:14px 0 8px; font-size:24px; }
.landing-capability p { margin:0; color:var(--ink-muted); line-height:1.6; }
.landing-cta { display:flex; align-items:center; justify-content:space-between; gap:24px; max-width:1500px; margin:80px auto; padding:44px; border:1px solid var(--line); border-radius:20px; background:linear-gradient(130deg,var(--signal-soft),transparent 60%),var(--panel); }
.landing-cta h2 { margin:16px 0 10px; font-size:clamp(30px,4vw,52px); line-height:.98; letter-spacing:-.06em; }
.landing-cta p { margin:0; color:var(--ink-muted); }
.landing-footer { display:flex; justify-content:space-between; max-width:1500px; margin:auto; padding:24px 0; color:var(--ink-faint); font:10px "IBM Plex Mono",monospace; text-transform:uppercase; }
@media(max-width:900px){.landing-hero{grid-template-columns:1fr; padding:70px 0;}.landing-console{transform:none}.landing-capabilities{grid-template-columns:1fr}.landing-cta{align-items:flex-start; flex-direction:column}}
@media(max-width:600px){.landing-page{padding:0 16px}.landing-nav{padding:18px 0}.landing-nav__actions .el-button:first-child{display:none}.landing-hero h1{font-size:54px}.landing-hero__copy p{font-size:15px}.landing-hero__actions{flex-wrap:wrap}.landing-console{overflow:auto}.console-top{min-width:520px}.console-metrics,.console-chart,.console-table{min-width:520px}.landing-cta{margin:48px 0;padding:26px}.landing-footer{gap:12px;flex-direction:column}}
</style>
