<script setup lang="ts">
import PageHeader from "@/components/PageHeader.vue";
const events = [
  { time: "10:18:42", user: "ops", action: "Viewed client detail", resource: "sensor-temp-034", broker: "prod-east-01", result: "success", request: "req_01JH9M2" },
  { time: "10:12:03", user: "ops", action: "Sign in", resource: "Identity Cookie", broker: "-", result: "success", request: "req_01JH9K0" },
  { time: "09:58:11", user: "admin", action: "Updated user roles", resource: "ops", broker: "-", result: "success", request: "req_01JH9H2" },
  { time: "09:47:19", user: "viewer", action: "Open credentials page", resource: "credentials", broker: "prod-east-01", result: "warning", request: "req_01JH9F1" },
  { time: "09:41:06", user: "ops", action: "Started message trace", resource: "telemetry/line1/#", broker: "prod-east-01", result: "success", request: "req_01JH9C8" }
];
</script>

<template>
  <div class="page-container">
    <PageHeader eyebrow="System" title="Audit" description="Every management action keeps actor, target, Broker, requestId, result and reason.">
      <template #actions><el-button><el-icon><Download /></el-icon> Export redacted</el-button></template>
    </PageHeader>
    <section class="panel panel--tight">
      <div class="data-toolbar"><div class="data-toolbar__filters"><el-input placeholder="Search user, resource or requestId" style="width: 300px" /><el-select placeholder="Result" style="width: 150px"><el-option label="All results" value="all" /><el-option label="Success" value="success" /><el-option label="Warning" value="warning" /></el-select><el-date-picker type="daterange" start-placeholder="From" end-placeholder="To" /></div><span class="muted">Retention 90 days</span></div>
      <el-table :data="events">
        <el-table-column prop="time" label="Time" width="110" />
        <el-table-column prop="user" label="User" width="120" />
        <el-table-column prop="action" label="Action" min-width="230" />
        <el-table-column prop="resource" label="Resource" min-width="220"><template #default="{ row }"><span class="protocol-text">{{ row.resource }}</span></template></el-table-column>
        <el-table-column prop="broker" label="Broker" width="160" />
        <el-table-column prop="request" label="requestId" width="155"><template #default="{ row }"><span class="signal-mono">{{ row.request }}</span></template></el-table-column>
        <el-table-column label="Result" width="120"><template #default="{ row }"><span :class="row.result === 'success' ? 'signal-text' : 'caution-text'">{{ row.result }}</span></template></el-table-column>
      </el-table>
    </section>
  </div>
</template>
