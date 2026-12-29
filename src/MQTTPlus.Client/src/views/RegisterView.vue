<script setup lang="ts">
import { ref } from "vue";
import { useRouter } from "vue-router";
import { ElMessage } from "element-plus";
import { useAuthStore } from "@/stores/auth";
import { api } from "@/api/client";

const router=useRouter();
const auth=useAuthStore();
const userName=ref("");
const email=ref("");
const displayName=ref("");
const password=ref("");
const loading=ref(false);

async function register(){
 loading.value=true;
 try{
  const result=await api.register({userName:userName.value,email:email.value,password:password.value,displayName:displayName.value});
  auth.setUser(result);
  ElMessage.success("账户已创建，10 MB 试用流量已到账");
  await router.replace("/overview");
  return result;
 }catch(error){
  const message=error instanceof Error?error.message:"注册失败，请检查信息";
  ElMessage.error(message);
 }finally{loading.value=false;}
}
</script>

<template>
  <div class="register-page">
    <div class="register-side"><div class="landing-brand">MQTT<span>+</span></div><div><div class="page-header__eyebrow">Free trial lane</div><h1>Build a signal<br /><em>you can trust.</em></h1><p>注册即获得 10 MB 试用流量，使用 MQTT+ 控制 Broker、主题和消息诊断。</p></div><div class="register-side__note">购买流量 · 敬请期待</div></div>
    <div class="register-form-wrap"><div class="register-form"><div class="page-header__eyebrow">Create account</div><h2>Start your first Broker lane.</h2><p class="muted">Identity 注册后自动登录 MQTT+ 控制台。</p><el-form label-position="top" @submit.prevent="register"><el-form-item label="Username"><el-input v-model="userName" placeholder="ops@example" /></el-form-item><el-form-item label="Email"><el-input v-model="email" type="email" placeholder="you@example.com" /></el-form-item><el-form-item label="Display name"><el-input v-model="displayName" placeholder="Operations" /></el-form-item><el-form-item label="Password"><el-input v-model="password" type="password" show-password placeholder="12+ characters" /></el-form-item><el-button type="primary" native-type="submit" :loading="loading" style="width:100%">Create account</el-button></el-form><div class="quota-note"><span class="scope-dot" /> 10 MB free traffic · exhausted means paused</div><el-button link @click="router.push('/login')">Already have an account? Sign in</el-button></div></div>
  </div>
</template>

<style scoped>
.register-page{display:grid;grid-template-columns:1fr .8fr;min-height:100vh;background:var(--canvas)}
.register-side{display:flex;flex-direction:column;justify-content:space-between;padding:42px 6vw;background:radial-gradient(circle at 70% 40%,rgba(200,255,61,.14),transparent 25rem),#0a0e0d}
.register-side h1{margin:22px 0 16px;font-size:clamp(48px,6vw,84px);line-height:.92;letter-spacing:-.08em}
.register-side em{color:var(--signal);font-style:normal}
.register-side p{max-width:400px;color:var(--ink-muted);font-size:16px;line-height:1.7}
.register-side__note{color:var(--caution);font:12px "IBM Plex Mono",monospace}
.register-form-wrap{display:grid;place-items:center;padding:32px}
.register-form{width:min(410px,100%)}
.register-form h2{margin:16px 0 6px;font-size:34px;line-height:1;letter-spacing:-.06em}
.quota-note{display:flex;align-items:center;gap:8px;margin:20px 0;color:var(--ink-muted);font:11px "IBM Plex Mono",monospace}
@media(max-width:800px){.register-page{grid-template-columns:1fr}.register-side{min-height:320px;padding:28px}.register-side h1{font-size:54px}.register-form-wrap{padding:28px 20px}}
</style>
