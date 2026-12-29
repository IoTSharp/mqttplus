<script setup lang="ts">
import { computed, onMounted, ref } from "vue";
import { useRoute } from "vue-router";
import PageHeader from "@/components/PageHeader.vue";
import { api, type DiagnosticMessage } from "@/api/client";

const route = useRoute();
const topic = computed(() => decodeURIComponent(String(route.params.topic || "telemetry/line1/temperature")));
const messages = ref<DiagnosticMessage[]>([
  { time: "10:24:32.618", topic: "telemetry/line1/temperature", clientId: "sensor-temp-034", direction: "IN", qualityOfService: 1, retained: true, payloadBytes: 512, contentType: "application/json", payload: '{\n  "ts": "2025-01-26T10:24:32.618Z",\n  "line": "line1",\n  "machine": "press-01",\n  "temp": 72.6,\n  "status": "running"\n}', payloadTruncated: false },
  { time: "10:24:31.602", topic: "telemetry/line1/temperature", clientId: "sensor-temp-034", direction: "IN", qualityOfService: 1, retained: true, payloadBytes: 512, contentType: "application/json", payload: '{\n  "ts": "2025-01-26T10:24:31.602Z",\n  "line": "line1",\n  "machine": "press-01",\n  "temp": 72.4\n}', payloadTruncated: false },
  { time: "10:24:30.587", topic: "telemetry/line1/temperature", clientId: "sensor-temp-034", direction: "IN", qualityOfService: 1, retained: true, payloadBytes: 512, contentType: "application/json", payload: '{\n  "ts": "2025-01-26T10:24:30.587Z",\n  "line": "line1",\n  "machine": "press-01",\n  "temp": 72.3\n}', payloadTruncated: false }
]);

onMounted(async () => {
  try {
    const remote = await api.getTopicMessages(topic.value);
    if (remote.length) messages.value = remote;
  } catch {
    // The page keeps the documented fixture when the Broker has no sample yet.
  }
});
</script>

<template>
  <div class="page-container">
    <PageHeader eyebrow="Topic detail" :title="topic" description="Inspect payload content, MQTT 5 properties and short-term message trace for one exact topic.">
      <template #actions><el-button><el-icon><CopyDocument /></el-icon> Copy topic</el-button><el-button type="primary"><el-icon><Promotion /></el-icon> Publish test</el-button></template>
    </PageHeader>
    <div class="topic-badges"><el-tag type="success" effect="dark">QoS 1</el-tag><el-tag type="success" effect="dark">Retained: Yes</el-tag><el-tag type="info" effect="dark">Content type: application/json</el-tag><el-button size="small">Subscribe from MQTTX</el-button></div>
    <section class="content-grid content-grid--2" style="margin-top: 12px">
      <article class="panel panel--tight">
        <div class="data-toolbar"><strong>Messages</strong><span class="muted signal-mono">LAST 60 SECONDS</span></div>
        <el-table :data="messages" highlight-current-row>
          <el-table-column prop="time" label="Time" width="150" />
          <el-table-column label="Size" width="100"><template #default="{ row }">{{ row.payloadBytes }} B</template></el-table-column>
          <el-table-column prop="qualityOfService" label="QoS" width="80" />
          <el-table-column label="Retained" width="100"><template #default="{ row }">{{ row.retained ? 'Yes' : 'No' }}</template></el-table-column>
          <el-table-column label="Payload preview" min-width="280"><template #default="{ row }"><span class="protocol-text">{{ row.payload.split('\\n')[1] }}</span></template></el-table-column>
        </el-table>
      </article>
      <article class="panel">
        <div class="panel-heading"><div><h2>Message content</h2><p>SELECTED 10:24:32.618</p></div><el-button size="small"><el-icon><CopyDocument /></el-icon> Copy</el-button></div>
        <div class="message-meta"><span>Payload size <strong>512 B</strong></span><span>QoS <strong>1</strong></span><span>Retained <strong class="signal-text">Yes</strong></span></div>
        <pre class="code-block">{{ messages[0].payload }}</pre>
      </article>
    </section>
    <section class="content-grid content-grid--3" style="margin-top: 12px">
      <article class="panel"><div class="panel-heading"><div><h2>Statistics</h2><p>WINDOW 15 MIN</p></div></div><div class="big-stat">1,284</div><span class="muted">messages per second</span></article>
      <article class="panel"><div class="panel-heading"><div><h2>Publishers</h2><p>ACTIVE SOURCES</p></div></div><div class="big-stat">8</div><span class="muted">clients publishing this topic</span></article>
      <article class="panel"><div class="panel-heading"><div><h2>Subscribers</h2><p>ACTIVE FILTERS</p></div></div><div class="big-stat">24</div><span class="muted">subscriptions matching the topic</span></article>
    </section>
  </div>
</template>

<style scoped>
.topic-badges { display: flex; flex-wrap: wrap; gap: 8px; align-items: center; }
.message-meta { display: flex; gap: 22px; margin-bottom: 16px; color: var(--ink-muted); font-size: 12px; }
.message-meta strong { margin-left: 5px; color: var(--ink); font-family: "IBM Plex Mono", monospace; }
.big-stat { margin: 22px 0 5px; color: var(--signal); font: 600 36px "IBM Plex Mono", monospace; letter-spacing: -.06em; }
</style>
