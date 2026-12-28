<script setup lang="ts">
import { computed } from "vue";
import { useRoute } from "vue-router";
import PageHeader from "@/components/PageHeader.vue";
import StatusPill from "@/components/StatusPill.vue";
import { useBrokerStore } from "@/stores/broker";

const route = useRoute();
const store = useBrokerStore();
const broker = computed(() => store.brokers.find(item => item.id === route.params.id) ?? store.brokers[0]);
</script>

<template>
  <div v-if="broker" class="page-container">
    <PageHeader eyebrow="Broker detail" :title="broker.name" :description="broker.version + ' · ' + broker.endpoint">
      <template #actions><el-button>Health check</el-button><el-button type="primary">Edit registration</el-button></template>
    </PageHeader>
    <div class="content-grid content-grid--4">
      <div class="panel metric-card"><div class="metric-card__top"><span>Clients</span><StatusPill :state="broker.status === 'online' ? 'online' : 'degraded'" /></div><div class="metric-card__value">{{ broker.clients.toLocaleString() }}</div><div class="metric-card__delta signal-text">Live readback</div></div>
      <div class="panel metric-card"><div class="metric-card__top"><span>Message rate</span><span class="protocol-text">IN</span></div><div class="metric-card__value">{{ (broker.messageRate / 1000).toFixed(1) }}k</div><div class="metric-card__delta protocol-text">msg/min</div></div>
      <div class="panel metric-card"><div class="metric-card__top"><span>Group weight</span><span class="faint">ROUTE</span></div><div class="metric-card__value">{{ broker.weight }}</div><div class="metric-card__delta signal-text">{{ broker.groupId }}</div></div>
      <div class="panel metric-card"><div class="metric-card__top"><span>Last read</span><span class="faint">UTC+8</span></div><div class="metric-card__value" style="font-size: 22px">{{ broker.lastReadAt }}</div><div class="metric-card__delta signal-text">Healthy window</div></div>
    </div>
    <div class="content-grid content-grid--2" style="margin-top: 12px">
      <section class="panel"><div class="panel-heading"><div><h2>Capability matrix</h2><p>ADAPTER CONTRACT</p></div></div><div class="capability-grid"><div v-for="cap in broker.capabilities" :key="cap" class="capability-row"><span class="signal-text">●</span><span>{{ cap }}</span><span class="faint">supported</span></div><div class="capability-row"><span class="caution-text">●</span><span>cluster.nodes</span><span class="faint">not provided</span></div></div></section>
      <section class="panel"><div class="panel-heading"><div><h2>Listener context</h2><p>DATA PLANE</p></div></div><dl class="detail-list"><div><dt>Kind</dt><dd>{{ broker.kind }}</dd></div><div><dt>Endpoint</dt><dd class="protocol-text">{{ broker.endpoint }}</dd></div><div><dt>MQTT TCP</dt><dd class="signal-text">Running</dd></div><div><dt>MQTT TLS</dt><dd class="caution-text">M1 planned</dd></div><div><dt>WebSocket</dt><dd class="caution-text">M1 planned</dd></div></dl></section>
    </div>
    <section class="panel panel--tight" style="margin-top:12px"><div class="data-toolbar"><strong>Recent Broker events</strong><span class="muted">source: {{ broker.id }}</span></div><el-table :data="[{time:'10:51:42', event:'HEALTH_READ', result:'success'}, {time:'10:51:38', event:'CLIENT_LIST', result:'success'}, {time:'10:50:19', event:'METRIC_SAMPLE', result:'success'}]"><el-table-column prop="time" label="Time" width="140" /><el-table-column prop="event" label="Event" /><el-table-column prop="result" label="Result" width="140" /></el-table></section>
  </div>
</template>

<style scoped>
.capability-grid { display: grid; gap: 9px; }
.capability-row { display: grid; grid-template-columns: 18px 1fr auto; gap: 8px; align-items: center; padding-bottom: 9px; border-bottom: 1px solid var(--line); font-size: 12px; }
.detail-list { display: grid; gap: 10px; margin: 0; }
.detail-list div { display:flex; justify-content:space-between; gap:12px; padding-bottom:8px; border-bottom:1px solid var(--line); }
.detail-list dt { color:var(--ink-muted); }
.detail-list dd { margin:0; text-align:right; }
</style>
