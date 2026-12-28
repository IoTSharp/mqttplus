<script setup lang="ts">
import { onMounted, onBeforeUnmount, ref } from "vue";
import * as echarts from "echarts";
import PageHeader from "@/components/PageHeader.vue";
import MetricCard from "@/components/MetricCard.vue";
import StatusPill from "@/components/StatusPill.vue";
import { useBrokerStore } from "@/stores/broker";
import type { Metric } from "@/types";

const brokerStore = useBrokerStore();
const chartElement = ref<HTMLDivElement>();
let chart: echarts.ECharts | undefined;

const metrics: Metric[] = [
  { label: "Connected clients", value: "4,892", delta: "+0.7% · 1h", tone: "signal", icon: "↑" },
  { label: "Messages in", value: "6.24M", delta: "+3.1% · msg/min", tone: "protocol", icon: "↗" },
  { label: "Messages out", value: "6.20M", delta: "+3.0% · msg/min", tone: "protocol", icon: "↗" },
  { label: "Broker load", value: "42%", delta: "steady · 5 min", tone: "signal", icon: "→" },
  { label: "Memory", value: "1.84 GB", delta: "46% of limit", tone: "caution", icon: "!" },
  { label: "Storage retained", value: "12.6 GB", delta: "+2.4% · 24h", tone: "caution", icon: "↑" }
];

const events = [
  { time: "14:59:27.513", level: "INFO", event: "PUBLISH", detail: "clientId=gw-plant-a topic=telemetry/line1/throughput qos=1 size=3128", tone: "signal" },
  { time: "14:59:26.944", level: "WARN", event: "SLOW_CONSUMER", detail: "clientId=sensor-temp-034 pending=3,842 threshold=3,000", tone: "caution" },
  { time: "14:59:26.317", level: "INFO", event: "SUBSCRIBE", detail: "clientId=plc-line1-002 topics=telemetry/line1/# qos=1", tone: "signal" },
  { time: "14:59:25.902", level: "ERROR", event: "DISCONNECT", detail: "clientId=sensor-vibes-067 reason=Connection reset", tone: "danger" },
  { time: "14:59:24.771", level: "INFO", event: "PUBLISH", detail: "clientId=gw-plant-a topic=events/line1/alarm qos=1 size=1768", tone: "signal" }
];

function renderChart() {
  if (!chartElement.value) return;
  chart = echarts.init(chartElement.value);
  const labels = ["14:45", "14:46", "14:47", "14:48", "14:49", "14:50", "14:51", "14:52", "14:53", "14:54", "14:55", "14:56", "14:57", "14:58", "14:59"];
  chart.setOption({
    animation: true,
    grid: { left: 36, right: 12, top: 20, bottom: 28 },
    tooltip: { trigger: "axis" },
    xAxis: { type: "category", data: labels, axisLabel: { color: "#607168", fontFamily: "IBM Plex Mono" }, axisLine: { lineStyle: { color: "#26332d" } } },
    yAxis: { type: "value", splitLine: { lineStyle: { color: "rgba(222,244,231,.08)" } }, axisLabel: { color: "#607168" } },
    series: [
      { name: "In", type: "line", smooth: true, symbol: "none", data: [5.4, 5.6, 5.7, 5.9, 5.8, 6.0, 6.1, 5.9, 5.7, 5.8, 5.9, 6.0, 6.1, 6.15, 6.24], lineStyle: { color: "#8ce7ff", width: 2 }, areaStyle: { color: "rgba(140,231,255,.09)" } },
      { name: "Out", type: "line", smooth: true, symbol: "none", data: [5.3, 5.5, 5.65, 5.8, 5.7, 5.9, 6.0, 5.8, 5.6, 5.7, 5.8, 5.9, 6.0, 6.1, 6.2], lineStyle: { color: "#c8ff3d", width: 2 }, areaStyle: { color: "rgba(200,255,61,.08)" } }
    ]
  });
}

function resizeChart() {
  chart?.resize();
}

onMounted(() => {
  renderChart();
  window.addEventListener("resize", resizeChart);
});

onBeforeUnmount(() => {
  chart?.dispose();
  window.removeEventListener("resize", resizeChart);
});
</script>

<template>
  <div class="page-container">
    <PageHeader eyebrow="Live broker overview" title="The room is quiet. The Broker is not." description="A focused control surface for MQTTnet. Watch the signal, inspect the client, and make a change you can explain.">
      <template #actions>
        <el-button @click="brokerStore.refresh"><el-icon><Refresh /></el-icon> Refresh</el-button>
        <el-button type="primary" @click="$router.push('/trace')"><el-icon><Plus /></el-icon> Publish message</el-button>
      </template>
    </PageHeader>

    <div class="content-grid content-grid--3">
      <MetricCard v-for="(metric, index) in metrics" :key="metric.label" :metric="metric" :index="index" />
    </div>

    <div class="content-grid content-grid--2" style="margin-top: 12px">
      <section class="panel panel--chart">
        <div class="panel-heading">
          <div>
            <h2>Message flow</h2>
            <p>LAST 15 MIN · MESSAGES PER SECOND</p>
          </div>
          <el-tag type="success" effect="dark">Auto · 5s</el-tag>
        </div>
        <div ref="chartElement" class="chart-canvas" />
      </section>

      <section class="panel incident-panel">
        <div class="panel-heading">
          <div>
            <h2>Incident context</h2>
            <p>ACTIVE SIGNAL</p>
          </div>
          <StatusPill state="degraded" />
        </div>
        <div class="incident-title"><el-icon><WarningFilled /></el-icon> Slow consumer detected</div>
        <p class="muted">Client backlog exceeds the configured threshold.</p>
        <dl class="incident-facts">
          <div><dt>Client ID</dt><dd class="protocol-text">sensor-temp-034</dd></div>
          <div><dt>Pending messages</dt><dd class="caution-text">3,842</dd></div>
          <div><dt>Threshold</dt><dd>3,000</dd></div>
          <div><dt>Retained topic</dt><dd class="protocol-text">telemetry/line1/temperature</dd></div>
        </dl>
        <div class="kpi-bar"><div class="kpi-bar__fill" style="width: 84%; background: var(--caution)" /></div>
        <div class="incident-actions">
          <el-button type="warning" plain>Pause client</el-button>
          <el-button type="danger" plain>Disconnect</el-button>
          <el-button @click="$router.push('/clients/sensor-temp-034')">View client</el-button>
        </div>
      </section>
    </div>

    <section class="panel panel--tight" style="margin-top: 12px">
      <div class="data-toolbar">
        <div>
          <div class="panel-heading" style="margin: 0">
            <div>
              <h2>Connected clients</h2>
              <p>{{ brokerStore.currentClients.length }} ACTIVE CLIENTS · READ {{ brokerStore.lastUpdated }}</p>
            </div>
          </div>
        </div>
        <div class="page-actions">
          <el-button size="small" @click="$router.push('/clients')">View all</el-button>
        </div>
      </div>
      <el-table :data="brokerStore.currentClients.slice(0, 5)" size="small">
        <el-table-column prop="id" label="Client ID" min-width="190">
          <template #default="{ row }"><span class="signal-mono">{{ row.id }}</span></template>
        </el-table-column>
        <el-table-column label="State" width="120"><template #default="{ row }"><StatusPill :state="row.state === 'online' ? 'online' : row.state === 'slow' ? 'degraded' : 'offline'" /></template></el-table-column>
        <el-table-column prop="protocol" label="Protocol" width="120" />
        <el-table-column prop="subscriptions" label="Subscriptions" width="120" />
        <el-table-column prop="ip" label="IP address" min-width="140" />
        <el-table-column label="Action" width="120"><template #default="{ row }"><el-button link type="primary" @click="$router.push('/clients/' + row.id)">Detail</el-button></template></el-table-column>
      </el-table>
    </section>

    <section class="panel panel--tight" style="margin-top: 12px">
      <div class="data-toolbar">
        <div>
          <div class="panel-heading" style="margin: 0">
            <div>
              <h2>Live stream</h2>
              <p>RECENT BROKER EVENTS</p>
            </div>
          </div>
        </div>
        <el-tag type="info" effect="dark">5 events</el-tag>
      </div>
      <div class="event-stream">
        <div v-for="event in events" :key="event.time" class="event-row">
          <span class="event-time signal-mono">{{ event.time }}</span>
          <span class="event-dot" :class="'event-dot--' + event.tone" />
          <strong :class="event.tone + '-text'">{{ event.level }}</strong>
          <span class="signal-mono">{{ event.event }}</span>
          <span class="muted">{{ event.detail }}</span>
        </div>
      </div>
    </section>
  </div>
</template>

<style scoped lang="scss">
.panel--chart { min-height: 350px; }
.chart-canvas { width: 100%; height: 270px; }
.incident-panel { min-height: 350px; }
.incident-title { display: flex; align-items: center; gap: 8px; font-size: 18px; font-weight: 700; }
.incident-title .el-icon { color: var(--caution); }
.incident-facts { display: grid; gap: 10px; margin: 22px 0; }
.incident-facts div { display: flex; justify-content: space-between; gap: 12px; border-bottom: 1px solid var(--line); padding-bottom: 8px; }
.incident-facts dt { color: var(--ink-muted); }
.incident-facts dd { margin: 0; text-align: right; }
.incident-actions { display: flex; flex-wrap: wrap; gap: 8px; margin-top: 18px; }
.event-stream { padding: 0 18px; }
.event-row { display: grid; grid-template-columns: 120px 10px 70px 130px 1fr; gap: 10px; align-items: center; min-height: 48px; border-bottom: 1px solid var(--line); font-size: 12px; }
.event-dot { width: 7px; height: 7px; border-radius: 50%; background: var(--signal); }
.event-dot--caution { background: var(--caution); }
.event-dot--danger { background: var(--danger); }
@media (max-width: 900px) {
  .event-row { grid-template-columns: 100px 10px 60px 100px 1fr; }
}
@media (max-width: 640px) {
  .event-row { grid-template-columns: 90px 10px 1fr; padding: 10px 0; }
  .event-row .signal-mono:nth-of-type(2), .event-row .muted { grid-column: 3; }
}
</style>
