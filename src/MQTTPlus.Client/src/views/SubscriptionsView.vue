<script setup lang="ts">
import PageHeader from "@/components/PageHeader.vue";
const rows = [
  { client: "plc-line1-001", filter: "telemetry/line1/#", qos: 1, noLocal: "false", retain: "as published", broker: "prod-east-01" },
  { client: "gw-plant-a", filter: "events/+/alarm", qos: 2, noLocal: "true", retain: "send on subscribe", broker: "prod-east-01" },
  { client: "sensor-temp-034", filter: "system/health", qos: 0, noLocal: "false", retain: "do not send", broker: "prod-east-01" }
];
</script>

<template>
  <div class="page-container"><PageHeader eyebrow="Operations" title="Subscriptions" description="Client filters, QoS and MQTT 5 retain handling across the selected Broker." /><section class="panel panel--tight"><div class="data-toolbar"><div class="data-toolbar__filters"><el-input placeholder="Topic filter or Client ID" style="width:280px" /><el-select placeholder="QoS" style="width:120px"><el-option label="All QoS" value="all" /><el-option label="QoS 0" value="0" /><el-option label="QoS 1" value="1" /><el-option label="QoS 2" value="2" /></el-select></div><span class="muted">{{ rows.length }} active subscriptions</span></div><el-table :data="rows"><el-table-column prop="client" label="Client ID" min-width="180" /><el-table-column prop="filter" label="Topic filter" min-width="300"><template #default="{row}"><span class="protocol-text">{{ row.filter }}</span></template></el-table-column><el-table-column prop="qos" label="QoS" width="90" /><el-table-column prop="noLocal" label="No Local" width="110" /><el-table-column prop="retain" label="Retain handling" width="190" /><el-table-column prop="broker" label="Broker" width="160" /></el-table></section></div>
</template>
