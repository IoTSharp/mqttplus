<script setup lang="ts">
import { computed } from "vue";
import { useRoute } from "vue-router";
import PageHeader from "@/components/PageHeader.vue";
import StatusPill from "@/components/StatusPill.vue";
import { useBrokerStore } from "@/stores/broker";

const route = useRoute();
const store = useBrokerStore();
const client = computed(() => store.clients.find(item => item.id === route.params.id) ?? store.clients[0]);
</script>

<template>
  <div v-if="client" class="page-container">
    <PageHeader eyebrow="Client detail" :title="client.id" :description="client.username + ' · ' + client.protocol + ' · ' + client.ip">
      <template #actions><el-button type="danger" plain @click="store.disconnectClient(client.id)">Disconnect client</el-button></template>
    </PageHeader>
    <div class="content-grid content-grid--3">
      <section class="panel">
        <div class="panel-heading"><div><h2>Connection</h2><p>LIVE SESSION</p></div><StatusPill :state="client.state === 'online' ? 'online' : client.state === 'slow' ? 'degraded' : 'offline'" /></div>
        <dl class="detail-list">
          <div><dt>Client ID</dt><dd class="signal-mono">{{ client.id }}</dd></div>
          <div><dt>Username</dt><dd>{{ client.username }}</dd></div>
          <div><dt>Protocol</dt><dd class="protocol-text">{{ client.protocol }}</dd></div>
          <div><dt>IP address</dt><dd class="signal-mono">{{ client.ip }}</dd></div>
          <div><dt>Keep alive</dt><dd>{{ client.keepAlive }} seconds</dd></div>
          <div><dt>Connected since</dt><dd>{{ client.connectedSince }}</dd></div>
        </dl>
      </section>
      <section class="panel">
        <div class="panel-heading"><div><h2>Traffic</h2><p>SESSION COUNTERS</p></div></div>
        <div class="traffic-stat"><span>Received</span><strong>{{ client.received.toLocaleString() }}</strong></div>
        <div class="traffic-stat"><span>Sent</span><strong>{{ client.sent.toLocaleString() }}</strong></div>
        <div class="traffic-stat"><span>Subscriptions</span><strong>{{ client.subscriptions }}</strong></div>
        <div class="traffic-stat"><span>Pending</span><strong class="caution-text">0</strong></div>
      </section>
      <section class="panel">
        <div class="panel-heading"><div><h2>Management scope</h2><p>CONTROL SURFACE</p></div></div>
        <el-alert title="Actions are audited" type="warning" :closable="false" show-icon />
        <p class="muted management-copy">Disconnecting this client will close its current MQTT connection. Session cleanup depends on Clean Start and expiry settings.</p>
        <el-button type="danger" plain @click="store.disconnectClient(client.id)">Request disconnect</el-button>
      </section>
    </div>
    <section class="panel panel--tight" style="margin-top: 12px">
      <div class="data-toolbar"><strong>Subscriptions</strong><span class="muted">8 active filters</span></div>
      <el-table :data="[
        { topic: 'telemetry/line1/#', qos: 1, retain: 'send on subscribe', identifier: 12 },
        { topic: 'events/line1/alarm', qos: 2, retain: 'as published', identifier: 15 },
        { topic: 'system/health', qos: 0, retain: 'do not send', identifier: 0 }
      ]"><el-table-column prop="topic" label="Topic filter" min-width="300"><template #default="{ row }"><span class="protocol-text">{{ row.topic }}</span></template></el-table-column><el-table-column prop="qos" label="QoS" width="100" /><el-table-column prop="retain" label="Retain handling" width="220" /><el-table-column prop="identifier" label="Identifier" width="120" /></el-table>
    </section>
  </div>
</template>

<style scoped>
.detail-list { display: grid; gap: 10px; margin: 0; }
.detail-list div { display: flex; justify-content: space-between; gap: 14px; padding-bottom: 8px; border-bottom: 1px solid var(--line); }
.detail-list dt { color: var(--ink-muted); }
.detail-list dd { margin: 0; text-align: right; }
.traffic-stat { display: flex; align-items: center; justify-content: space-between; padding: 15px 0; border-bottom: 1px solid var(--line); color: var(--ink-muted); }
.traffic-stat strong { color: var(--ink); font: 600 22px "IBM Plex Mono", monospace; }
.management-copy { margin: 20px 0; line-height: 1.7; }
</style>
