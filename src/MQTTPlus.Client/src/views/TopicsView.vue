<script setup lang="ts">
import { computed, onMounted, ref } from "vue";
import PageHeader from "@/components/PageHeader.vue";
import { api, type TopicSummary } from "@/api/client";

const query = ref("");
const topics = ref<TopicSummary[]>([
  { topic: "telemetry/line1/temperature", publishedMessages: 1284, payloadBytes: 512, publishers: 8, subscribers: 24, qualityOfService: "1", retained: true, lastMessageAt: "12s ago", brokerId: "prod-east-01" },
  { topic: "telemetry/line1/pressure", publishedMessages: 1284, payloadBytes: 512, publishers: 8, subscribers: 24, qualityOfService: "1", retained: false, lastMessageAt: "12s ago", brokerId: "prod-east-01" },
  { topic: "events/line1/alarm", publishedMessages: 32, payloadBytes: 368, publishers: 3, subscribers: 18, qualityOfService: "2", retained: true, lastMessageAt: "1m ago", brokerId: "prod-east-01" },
  { topic: "system/health", publishedMessages: 8, payloadBytes: 142, publishers: 1, subscribers: 42, qualityOfService: "0", retained: false, lastMessageAt: "4s ago", brokerId: "prod-east-01" },
  { topic: "warehouse/+/reader/status", publishedMessages: 421, payloadBytes: 140, publishers: 12, subscribers: 6, qualityOfService: "1", retained: true, lastMessageAt: "35s ago", brokerId: "prod-east-01" }
]);
const loading = ref(false);
const filteredTopics = computed(() => topics.value.filter(item => item.topic.includes(query.value)));

onMounted(async () => {
  loading.value = true;
  try {
    const remote = await api.getTopics();
    if (remote.length) topics.value = remote;
  } finally {
    loading.value = false;
  }
});
</script>

<template>
  <div class="page-container">
    <PageHeader eyebrow="Diagnose" title="Topics" description="Treat topics as signals. Inspect rates, publishers, subscribers and retained state without changing MQTT matching semantics.">
      <template #actions><el-button type="primary" @click="$router.push('/trace')"><el-icon><TrendCharts /></el-icon> Start trace</el-button></template>
    </PageHeader>
    <section class="content-grid content-grid--2">
      <article class="panel topic-tree">
        <div class="panel-heading"><div><h2>Topic tree</h2><p>FILTER PRESERVES CASE</p></div><el-button size="small">Expand all</el-button></div>
        <el-input placeholder="Exact topic or MQTT filter" style="margin-bottom: 16px"><template #prefix><el-icon><Search /></el-icon></template></el-input>
        <el-tree :data="[
          { label: 'telemetry', children: [{ label: 'line1', children: [{ label: 'temperature' }, { label: 'pressure' }, { label: 'status' }] }, { label: 'line2', children: [{ label: 'temperature' }] }] },
          { label: 'events', children: [{ label: 'line1', children: [{ label: 'alarm' }] }] },
          { label: 'system', children: [{ label: 'health' }] }
        ]" node-key="label" />
      </article>
      <article class="panel">
        <div class="panel-heading"><div><h2>Topic signals</h2><p>TOP 5 BY CURRENT RATE</p></div><el-tag type="info" effect="dark">Live</el-tag></div>
        <div v-for="topic in topics.slice(0, 4)" :key="topic.topic" class="topic-signal">
          <div class="topic-signal__head"><span class="protocol-text">{{ topic.topic }}</span><span class="signal-text">{{ topic.publishedMessages.toLocaleString() }} msgs</span></div>
          <div class="kpi-bar"><div class="kpi-bar__fill" :style="{ width: Math.min(100, topic.publishedMessages / 20) + '%' }" /></div>
          <div class="topic-signal__meta"><span>{{ topic.publishers }} publishers</span><span>{{ topic.subscribers }} subscribers</span><span>QoS {{ topic.qualityOfService }}</span></div>
        </div>
      </article>
    </section>
    <section class="panel panel--tight" style="margin-top: 12px">
      <div class="data-toolbar"><el-input v-model="query" placeholder="Filter topic paths" style="width: 290px" /><span class="muted signal-mono">{{ topics.length }} topics sampled</span></div>
      <el-table v-loading="loading" :data="filteredTopics">
        <el-table-column prop="topic" label="Topic" min-width="320"><template #default="{ row }"><el-button link type="primary" @click="$router.push('/topics/' + encodeURIComponent(row.topic))"><span class="protocol-text">{{ row.topic }}</span></el-button></template></el-table-column>
        <el-table-column prop="publishedMessages" label="Messages" width="120" />
        <el-table-column prop="publishers" label="Publishers" width="120" />
        <el-table-column prop="subscribers" label="Subscribers" width="120" />
        <el-table-column prop="qualityOfService" label="QoS" width="90" />
        <el-table-column label="Retained" width="110"><template #default="{ row }"><span :class="row.retained ? 'signal-text' : 'faint'">{{ row.retained ? 'Yes' : 'No' }}</span></template></el-table-column>
        <el-table-column prop="lastMessageAt" label="Last message" width="190" />
      </el-table>
    </section>
  </div>
</template>

<style scoped>
.topic-tree { min-height: 390px; }
.topic-signal { padding: 14px 0; border-bottom: 1px solid var(--line); }
.topic-signal:last-child { border-bottom: 0; }
.topic-signal__head, .topic-signal__meta { display: flex; justify-content: space-between; gap: 12px; }
.topic-signal__meta { margin-top: 8px; color: var(--ink-faint); font: 10px "IBM Plex Mono", monospace; }
.topic-signal .kpi-bar { margin-top: 10px; }
</style>
