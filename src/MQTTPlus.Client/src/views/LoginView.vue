<script setup lang="ts">
import { ref } from "vue";
import { useRoute, useRouter } from "vue-router";
import { ElMessage } from "element-plus";
import { useAuthStore } from "@/stores/auth";

const router = useRouter();
const route = useRoute();
const auth = useAuthStore();
const userName = ref("");
const password = ref("");
const loading = ref(false);

async function login() {
  loading.value = true;
  try {
    await auth.login(userName.value, password.value);
    const redirect = typeof route.query.redirect === "string" ? route.query.redirect : "/overview";
    await router.replace(redirect);
  } catch {
    ElMessage.error("Identity 登录失败，请检查用户名、密码或账户状态");
  } finally {
    loading.value = false;
  }
}
</script>

<template>
  <div class="login-page">
    <div class="login-art">
      <div class="login-grid" />
      <div class="login-brand">MQTT<span>+</span></div>
      <div class="login-art-copy"><span>Signal Room</span><h1>Watch the signal.<br><em>Explain the change.</em></h1><p>Identity, Broker, topics and controlled operations in one console.</p></div>
    </div>
    <div class="login-form-wrap">
      <div class="login-form">
        <div class="page-header__eyebrow">Identity access</div>
        <h2>Welcome back.</h2>
        <p class="muted">Sign in to the MQTT+ control plane.</p>
        <el-form label-position="top" @submit.prevent="login">
          <el-form-item label="Username"><el-input v-model="userName" placeholder="operator" /></el-form-item>
          <el-form-item label="Password"><el-input v-model="password" type="password" show-password placeholder="Your Identity password" /></el-form-item>
          <el-button type="primary" native-type="submit" :loading="loading" style="width: 100%">Enter control room</el-button>
        </el-form>
        <p class="login-hint">MqttPlus.Server uses EF Core Identity and an Identity Cookie session.</p>
      </div>
    </div>
  </div>
</template>

<style scoped>
.login-page { display: grid; min-height: 100vh; grid-template-columns: 1.1fr .9fr; }
.login-art { position: relative; display: grid; align-content: space-between; overflow: hidden; padding: 42px; background: radial-gradient(circle at 70% 40%, rgba(200,255,61,.14), transparent 24rem), #0a0e0d; }
.login-grid { position: absolute; inset: 0; opacity: .5; background-image: linear-gradient(rgba(222,244,231,.06) 1px, transparent 1px), linear-gradient(90deg, rgba(222,244,231,.06) 1px, transparent 1px); background-size: 36px 36px; transform: perspective(500px) rotateX(58deg) scale(1.6) translateY(22%); }
.login-brand { position: relative; font-size: 20px; font-weight: 700; letter-spacing: -.04em; }
.login-brand span { color: var(--signal); }
.login-art-copy { position: relative; max-width: 510px; }
.login-art-copy span { color: var(--signal); font: 11px "IBM Plex Mono", monospace; letter-spacing: .12em; text-transform: uppercase; }
.login-art-copy h1 { margin: 14px 0; font-size: clamp(42px, 6vw, 78px); letter-spacing: -.08em; line-height: .93; }
.login-art-copy em { color: var(--signal); font-style: normal; }
.login-art-copy p { max-width: 370px; color: var(--ink-muted); font-size: 16px; }
.login-form-wrap { display: grid; place-items: center; padding: 32px; background: var(--canvas); }
.login-form { width: min(380px, 100%); }
.login-form h2 { margin: 16px 0 6px; font-size: 36px; letter-spacing: -.06em; }
.login-hint { margin-top: 24px; color: var(--ink-faint); font: 11px/1.5 "IBM Plex Mono", monospace; }
@media (max-width: 800px) { .login-page { grid-template-columns: 1fr; } .login-art { min-height: 320px; padding: 28px; } .login-art-copy h1 { font-size: 48px; } }
</style>
