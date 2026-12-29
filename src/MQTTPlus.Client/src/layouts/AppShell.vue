<script setup lang="ts">
import { computed, ref } from "vue";
import { RouterLink, RouterView, useRoute } from "vue-router";
import { useBrokerStore } from "@/stores/broker";
import { useAuthStore } from "@/stores/auth";

const route = useRoute();
const brokerStore = useBrokerStore();
const authStore = useAuthStore();
const mobileOpen = ref(false);

const navGroups = [
  {
    label: "Observe",
    items: [
      { label: "Overview", path: "/overview", icon: "DataLine" },
      { label: "Brokers", path: "/brokers", icon: "Connection" },
      { label: "Clients", path: "/clients", icon: "User" },
      { label: "Sessions", path: "/sessions", icon: "Timer" },
      { label: "Subscriptions", path: "/subscriptions", icon: "Tickets" }
    ]
  },
  {
    label: "Diagnose",
    items: [
      { label: "Topics", path: "/topics", icon: "Files" },
      { label: "Message trace", path: "/trace", icon: "TrendCharts" },
      { label: "Retained messages", path: "/retained", icon: "Box" }
    ]
  },
  {
    label: "Protect",
    items: [
      { label: "Users", path: "/access/users", icon: "UserFilled" },
      { label: "Roles", path: "/access/roles", icon: "Lock" },
      { label: "Credentials", path: "/access/credentials", icon: "Key" },
      { label: "Banned clients", path: "/access/banned", icon: "Warning" }
    ]
  },
  {
    label: "System",
    items: [
      { label: "Audit", path: "/audit", icon: "List" },
      { label: "Settings", path: "/settings", icon: "Setting" },
      { label: "Integrations", path: "/integrations", icon: "Share" }
    ]
  }
];

const pageTitle = computed(() => String(route.meta.title ?? "Overview"));
const isActive = (path: string) => route.path === path || route.path.startsWith(path + "/");

function toggleMobile() {
  mobileOpen.value = !mobileOpen.value;
}

function selectBroker(id: string) {
  brokerStore.selectBroker(id);
}

function closeMobile() {
  mobileOpen.value = false;
}
</script>

<template>
  <div class="mqtt-app">
    <aside class="app-sidebar" :class="{ 'is-open': mobileOpen }">
      <div class="brand-lockup">
        <div class="brand-mark">M<span>+</span></div>
        <div>
          <strong>MQTT<span>+</span></strong>
          <small>broker control room</small>
        </div>
      </div>

      <div class="scope-card">
        <span class="scope-dot" />
        <div class="scope-copy">
          <span>{{ brokerStore.currentBroker?.name }}</span>
          <small>{{ brokerStore.currentBroker?.kind }} · {{ brokerStore.currentBroker?.endpoint }}</small>
        </div>
        <el-icon><ArrowDown /></el-icon>
      </div>

      <nav class="sidebar-nav">
        <div v-for="group in navGroups" :key="group.label" class="nav-group">
          <div class="nav-group__label">{{ group.label }}</div>
          <RouterLink
            v-for="item in group.items"
            :key="item.path"
            :to="item.path"
            class="nav-link"
            :class="{ active: isActive(item.path) }"
            @click="closeMobile"
          >
            <el-icon><component :is="item.icon" /></el-icon>
            <span>{{ item.label }}</span>
          </RouterLink>
        </div>
      </nav>

      <div class="sidebar-footer">
        <div class="runtime-state">
          <span class="scope-dot" />
          <span>Runtime healthy</span>
          <span class="signal-mono">00:18:42</span>
        </div>
        <div class="sidebar-user">
          <div class="avatar">OP</div>
          <div>
            <strong>{{ authStore.user?.displayName ?? authStore.user?.userName ?? "Identity" }}</strong>
            <small>Identity session</small>
          </div>
        </div>
      </div>
    </aside>

    <div v-if="mobileOpen" class="sidebar-scrim" @click="closeMobile" />

    <section class="app-main">
      <header class="top-command-bar">
        <div class="top-command-bar__left">
          <button class="mobile-menu" aria-label="Open navigation" @click="toggleMobile">
            <el-icon><Menu /></el-icon>
          </button>
          <span class="breadcrumb">Operations</span>
          <span class="breadcrumb-separator">/</span>
          <strong>{{ pageTitle }}</strong>
        </div>

        <div class="top-command-bar__right">
          <el-select
            :model-value="brokerStore.currentBrokerId"
            size="small"
            class="broker-select"
            @update:model-value="selectBroker"
          >
            <el-option
              v-for="broker in brokerStore.brokers"
              :key="broker.id"
              :label="broker.name + ' · ' + broker.kind"
              :value="broker.id"
            />
          </el-select>
          <el-tag type="success" effect="dark">ONLINE</el-tag>
          <button class="command-button" @click="brokerStore.refresh">
            <el-icon><Refresh /></el-icon>
            Refresh
          </button>
          <button class="command-button command-button--primary" @click="$router.push('/trace')">
            <el-icon><Plus /></el-icon>
            Publish
          </button>
        </div>
      </header>

      <main class="route-view">
        <RouterView />
      </main>
    </section>
  </div>
</template>

<style scoped lang="scss">
.app-sidebar {
  position: fixed;
  z-index: 10;
  inset: 0 auto 0 0;
  display: flex;
  width: 248px;
  flex-direction: column;
  padding: 22px 16px;
  border-right: 1px solid var(--line);
  background: rgba(10, 14, 13, .92);
  backdrop-filter: blur(22px);
}

.brand-lockup {
  display: flex;
  align-items: center;
  gap: 10px;
  padding: 4px 8px 24px;
}

.brand-mark {
  display: grid;
  width: 36px;
  height: 36px;
  place-items: center;
  border-radius: 12px;
  color: #0a0e0d;
  background: var(--signal);
  font: 600 14px "IBM Plex Mono", monospace;
}

.brand-mark span,
.brand-lockup strong span {
  color: var(--signal);
}

.brand-lockup strong {
  display: block;
  font-size: 18px;
  letter-spacing: -.04em;
}

.brand-lockup small {
  display: block;
  margin-top: 2px;
  color: var(--ink-faint);
  font: 10px "IBM Plex Mono", monospace;
  letter-spacing: .08em;
  text-transform: uppercase;
}

.scope-card {
  display: flex;
  align-items: center;
  gap: 9px;
  padding: 11px;
  border: 1px solid var(--line);
  border-radius: 12px;
  background: var(--panel);
}

.scope-dot {
  width: 9px;
  height: 9px;
  flex: 0 0 auto;
  border-radius: 50%;
  background: var(--signal);
  box-shadow: 0 0 0 5px var(--signal-soft);
}

.scope-copy {
  min-width: 0;
  flex: 1;
}

.scope-copy span,
.scope-copy small {
  display: block;
  overflow: hidden;
  text-overflow: ellipsis;
  white-space: nowrap;
}

.scope-copy span {
  font-size: 12px;
  font-weight: 600;
}

.scope-copy small {
  margin-top: 3px;
  color: var(--ink-faint);
  font: 10px "IBM Plex Mono", monospace;
}

.sidebar-nav {
  flex: 1;
  padding-top: 18px;
  overflow: auto;
}

.nav-group {
  margin-bottom: 18px;
}

.nav-group__label {
  margin: 0 10px 7px;
  color: var(--ink-faint);
  font: 10px "IBM Plex Mono", monospace;
  letter-spacing: .12em;
  text-transform: uppercase;
}

.nav-link {
  display: flex;
  align-items: center;
  gap: 11px;
  min-height: 40px;
  margin: 2px 0;
  padding: 0 11px;
  border-radius: 10px;
  color: var(--ink-muted);
  font-size: 13px;
  transition: .2s ease;
}

.nav-link:hover {
  color: var(--ink);
  background: var(--panel-hover);
}

.nav-link.active {
  color: var(--ink);
  background: var(--signal-soft);
  box-shadow: inset 3px 0 0 var(--signal);
}

.nav-link .el-icon {
  color: currentColor;
  font-size: 16px;
}

.sidebar-footer {
  display: grid;
  gap: 14px;
}

.runtime-state {
  display: flex;
  align-items: center;
  gap: 8px;
  padding: 12px;
  border: 1px solid var(--line);
  border-radius: 12px;
  color: var(--ink-muted);
  font-size: 11px;
}

.runtime-state .signal-mono {
  margin-left: auto;
  color: var(--ink-faint);
  font-size: 10px;
}

.sidebar-user {
  display: flex;
  align-items: center;
  gap: 10px;
  padding: 0 7px;
}

.avatar {
  display: grid;
  width: 30px;
  height: 30px;
  place-items: center;
  border-radius: 9px;
  color: var(--signal);
  background: var(--signal-soft);
  font: 600 10px "IBM Plex Mono", monospace;
}

.sidebar-user strong,
.sidebar-user small {
  display: block;
}

.sidebar-user strong { font-size: 12px; }
.sidebar-user small {
  margin-top: 2px;
  color: var(--ink-faint);
  font-size: 10px;
}

.app-main {
  min-height: 100vh;
  margin-left: 248px;
}

.top-command-bar {
  position: sticky;
  z-index: 5;
  top: 0;
  display: flex;
  min-height: 72px;
  align-items: center;
  justify-content: space-between;
  gap: 16px;
  padding: 0 32px;
  border-bottom: 1px solid var(--line);
  background: rgba(10, 14, 13, .78);
  backdrop-filter: blur(18px);
}

.top-command-bar__left,
.top-command-bar__right {
  display: flex;
  align-items: center;
  gap: 10px;
}

.breadcrumb {
  color: var(--ink-muted);
  font-size: 13px;
}

.breadcrumb-separator {
  color: var(--ink-faint);
  font-family: "IBM Plex Mono", monospace;
}

.top-command-bar strong {
  font-size: 13px;
}

.broker-select { width: 190px; }

.command-button,
.mobile-menu {
  display: inline-flex;
  align-items: center;
  gap: 7px;
  min-height: 36px;
  padding: 0 11px;
  border: 1px solid var(--line);
  border-radius: 10px;
  color: var(--ink-muted);
  background: var(--panel);
  font-size: 12px;
}

.command-button:hover,
.mobile-menu:hover {
  border-color: var(--line-strong);
  color: var(--ink);
  background: var(--panel-hover);
}

.command-button--primary {
  border-color: var(--signal);
  color: #0a0e0d;
  background: var(--signal);
  font-weight: 700;
}

.mobile-menu { display: none; }

@media (max-width: 900px) {
  .app-sidebar { transform: translateX(-100%); transition: transform .25s ease; }
  .app-sidebar.is-open { transform: translateX(0); }
  .sidebar-scrim {
    position: fixed;
    z-index: 9;
    inset: 0;
    background: rgba(0, 0, 0, .5);
  }
  .app-main { margin-left: 0; }
  .top-command-bar { padding: 0 20px; }
  .mobile-menu { display: inline-flex; }
  .breadcrumb,
  .breadcrumb-separator { display: none; }
}

@media (max-width: 640px) {
  .top-command-bar { min-height: 60px; padding: 0 16px; }
  .top-command-bar__right { gap: 6px; }
  .broker-select,
  .top-command-bar .el-tag { display: none; }
  .command-button { padding: 0 8px; }
}
</style>
