<script setup lang="ts">
import PageHeader from "@/components/PageHeader.vue";
const integrations = [
  { name: "Prometheus metrics", type: "Prometheus", endpoint: "/metrics", state: "online", last: "12s ago" },
  { name: "Ops webhook", type: "Webhook", endpoint: "https://ops.example/hook", state: "online", last: "1m ago" },
  { name: "OpenTelemetry", type: "OTLP", endpoint: "http://otel-collector:4318", state: "disabled", last: "-" },
  { name: "SonnetDB audit adapter", type: "SonnetDB", endpoint: "sonnetdb+http://sonnetdb:5081/mqttplus", state: "planned", last: "-" }
];
</script>

<template>
  <div class="page-container"><PageHeader eyebrow="System" title="Integrations" description="Operational exports and event sinks with health, scope and last delivery." /><div class="content-grid content-grid--2"><article v-for="item in integrations" :key="item.name" class="panel"><div class="panel-heading"><div><h2>{{ item.name }}</h2><p>{{ item.type }}</p></div><span :class="item.state === 'online' ? 'signal-text' : 'caution-text'">● {{ item.state }}</span></div><div class="protocol-text">{{ item.endpoint }}</div><p class="muted">Last delivery {{ item.last }}</p><div class="page-actions"><el-button size="small">Test</el-button><el-button size="small">Edit</el-button></div></article></div></div>
</template>
