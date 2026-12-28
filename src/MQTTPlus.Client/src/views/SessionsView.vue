<script setup lang="ts">
import PageHeader from "@/components/PageHeader.vue";
const rows = [
  { id: "plc-line1-001", created: "12d 04:21:03", disconnected: "-", expiry: "24h", pending: 0, clean: "false" },
  { id: "sensor-temp-034", created: "12d 04:18:22", disconnected: "10:21:12", expiry: "24h", pending: 3842, clean: "false" },
  { id: "warehouse-reader-04", created: "01:42:11", disconnected: "10:18:02", expiry: "30m", pending: 18, clean: "true" }
];
</script>

<template>
  <div class="page-container"><PageHeader eyebrow="Operations" title="Sessions" description="Persistent MQTT sessions, expiry windows and pending deliveries." /><section class="panel panel--tight"><div class="data-toolbar"><div class="data-toolbar__filters"><el-input placeholder="Search Client ID" style="width:240px" /><el-select placeholder="Pending" style="width:150px"><el-option label="All sessions" value="all" /><el-option label="Has pending" value="pending" /></el-select></div><span class="muted">{{ rows.length }} sessions</span></div><el-table :data="rows"><el-table-column prop="id" label="Client ID" min-width="220"><template #default="{row}"><span class="signal-mono">{{ row.id }}</span></template></el-table-column><el-table-column prop="created" label="Created" width="160" /><el-table-column prop="disconnected" label="Disconnected" width="160" /><el-table-column prop="expiry" label="Expiry" width="120" /><el-table-column prop="pending" label="Pending" width="120"><template #default="{row}"><span :class="row.pending ? 'caution-text' : 'signal-text'">{{ row.pending }}</span></template></el-table-column><el-table-column prop="clean" label="Clean start" width="120" /></el-table></section></div>
</template>
