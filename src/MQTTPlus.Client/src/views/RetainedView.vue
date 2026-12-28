<script setup lang="ts">
import PageHeader from "@/components/PageHeader.vue";
const retained = [
  { topic: "telemetry/line1/temperature", qos: 1, size: "512 B", contentType: "application/json", expires: "23h 11m", updated: "12s ago" },
  { topic: "events/line1/alarm", qos: 2, size: "368 B", contentType: "application/json", expires: "7d", updated: "1m ago" },
  { topic: "system/health", qos: 0, size: "142 B", contentType: "text/plain", expires: "never", updated: "4s ago" }
];
</script>

<template>
  <div class="page-container">
    <PageHeader eyebrow="Diagnose" title="Retained messages" description="Inspect and maintain retained messages with expiry and payload-size context.">
      <template #actions><el-button type="danger" plain>Clear selected</el-button></template>
    </PageHeader>
    <section class="panel panel--tight">
      <div class="data-toolbar"><div class="data-toolbar__filters"><el-input placeholder="Search retained topic" style="width: 300px" /><el-select placeholder="Broker" style="width: 180px"><el-option label="prod-east-01" value="prod-east-01" /></el-select></div><span class="muted">3 retained messages</span></div>
      <el-table :data="retained">
        <el-table-column type="selection" width="50" />
        <el-table-column prop="topic" label="Topic" min-width="330"><template #default="{ row }"><span class="protocol-text">{{ row.topic }}</span></template></el-table-column>
        <el-table-column prop="qos" label="QoS" width="90" />
        <el-table-column prop="size" label="Payload" width="110" />
        <el-table-column prop="contentType" label="Content type" width="180" />
        <el-table-column prop="expires" label="Expiry" width="120" />
        <el-table-column prop="updated" label="Updated" width="120" />
        <el-table-column label="Action" width="160"><template #default><el-button link type="primary">Inspect</el-button><el-button link type="danger">Clear</el-button></template></el-table-column>
      </el-table>
    </section>
  </div>
</template>
