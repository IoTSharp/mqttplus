<script setup lang="ts">
import PageHeader from "@/components/PageHeader.vue";
const bans = [
  { identity: "sensor-vibes-067", type: "Client ID", reason: "Repeated connection reset", created: "10:41:02", expires: "11:41:02", state: "active" },
  { identity: "10.42.9.99", type: "IP", reason: "Flapping detect", created: "09:12:44", expires: "09:42:44", state: "active" }
];
</script>

<template>
  <div class="page-container"><PageHeader eyebrow="Protect" title="Banned clients" description="Temporary client and address bans with flapping-detection context." /><section class="panel panel--tight"><div class="data-toolbar"><div class="data-toolbar__filters"><el-input placeholder="Client ID, username or IP" style="width:280px" /><el-select placeholder="State" style="width:130px"><el-option label="Active" value="active" /><el-option label="Expired" value="expired" /></el-select></div><el-button type="danger" plain>Ban client</el-button></div><el-table :data="bans"><el-table-column prop="identity" label="Identity" min-width="220"><template #default="{row}"><span class="signal-mono">{{ row.identity }}</span></template></el-table-column><el-table-column prop="type" label="Type" width="120" /><el-table-column prop="reason" label="Reason" min-width="260" /><el-table-column prop="created" label="Created" width="130" /><el-table-column prop="expires" label="Expires" width="130" /><el-table-column prop="state" label="State" width="120"><template #default><span class="danger-text">● active</span></template></el-table-column><el-table-column label="Action" width="140"><template #default><el-button link type="primary">Unban</el-button></template></el-table-column></el-table></section></div>
</template>
