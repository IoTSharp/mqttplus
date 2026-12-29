<script setup lang="ts">
import { onMounted, ref } from "vue";
import PageHeader from "@/components/PageHeader.vue";
import { api, type DiagnosticMessage } from "@/api/client";

const running = ref(false);
const events = ref([
  { time: "14:59:27.513", type: "PUBLISH", direction: "IN", client: "gw-plant-a", topic: "telemetry/line1/throughput", qos: 1, result: "accepted", latency: "2 ms" },
  { time: "14:59:26.944", type: "PUBLISH", direction: "IN", client: "sensor-temp-034", topic: "telemetry/line1/temperature", qos: 1, result: "accepted", latency: "4 ms" },
  { time: "14:59:26.317", type: "SUBSCRIBE", direction: "IN", client: "plc-line1-002", topic: "telemetry/line1/#", qos: 1, result: "accepted", latency: "1 ms" },
  { time: "14:59:25.902", type: "DISCONNECT", direction: "OUT", client: "sensor-vibes-067", topic: "-", qos: 0, result: "reset", latency: "0 ms" }
]);

async function loadEvents() {
  try {
    const remote = await api.getTraceEvents(100);
    if (remote.length) {
      events.value = remote.map((item: DiagnosticMessage) => ({
        time: item.time,
        type: "PUBLISH",
        direction: item.direction,
        client: item.clientId,
        topic: item.topic,
        qos: item.qualityOfService,
        result: "accepted",
        latency: "readback"
      }));
    }
  } catch {
    // Keep the empty operational fixture when trace is not running.
  }
}

async function toggleTrace() {
  if (running.value) {
    await api.stopTrace();
    running.value = false;
  } else {
    await api.startTrace({ durationSeconds: 60, maxEvents: 10000 });
    running.value = true;
    await loadEvents();
  }
}

onMounted(async () => {
  const state = await api.getTraceState().catch(() => null);
  running.value = state?.active ?? false;
  await loadEvents();
});
</script>

<template>
  <div class="page-container">
    <PageHeader eyebrow="Diagnose" title="Message trace" description="Start a short, bounded trace for a Broker, Client ID or topic filter. Raw payload is disabled by default.">
      <template #actions><el-button :type="running ? 'danger' : 'primary'" @click="toggleTrace">{{ running ? 'Stop trace' : 'Start trace' }}</el-button></template>
    </PageHeader>
    <section class="panel">
      <div class="data-toolbar__filters">
        <el-select placeholder="Broker" style="width: 220px"><el-option label="prod-east-01" value="prod-east-01" /></el-select>
        <el-input placeholder="Client ID" style="width: 200px" />
        <el-input placeholder="Topic filter" style="width: 260px" />
        <el-select placeholder="Window" style="width: 150px"><el-option label="60 seconds" value="60" /><el-option label="15 seconds" value="15" /></el-select>
        <el-switch v-model="running" active-text="Trace active" @change="toggleTrace" />
      </div>
    </section>
    <section class="panel panel--tight" style="margin-top: 12px">
      <div class="data-toolbar"><div><strong>Trace events</strong><span class="muted"> · max 10,000 events</span></div><el-button size="small">Export redacted</el-button></div>
      <el-table :data="events">
        <el-table-column prop="time" label="Time" width="150" />
        <el-table-column prop="type" label="Packet" width="120" />
        <el-table-column prop="direction" label="Direction" width="100" />
        <el-table-column prop="client" label="Client ID" min-width="190"><template #default="{ row }"><span class="signal-mono">{{ row.client }}</span></template></el-table-column>
        <el-table-column prop="topic" label="Topic" min-width="300"><template #default="{ row }"><span class="protocol-text">{{ row.topic }}</span></template></el-table-column>
        <el-table-column prop="qos" label="QoS" width="80" />
        <el-table-column prop="result" label="Result" width="130" />
        <el-table-column prop="latency" label="Latency" width="100" />
      </el-table>
    </section>
  </div>
</template>
