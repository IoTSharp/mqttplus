<script setup lang="ts">
import PageHeader from "@/components/PageHeader.vue";

const credentials = [
  { name: "prod-east-management", scheme: "OIDC", username: "mqttplus-ops", reference: "vault://mqttplus/prod-east-management", broker: "prod-east-02", verified: "12s ago", state: "online" },
  { name: "plant-east-tcp", scheme: "UsernamePassword", username: "plant-operator", reference: "secret://mqttplus/plant-east-tcp", broker: "prod-east-01", verified: "3m ago", state: "online" },
  { name: "lab-local", scheme: "Local", username: "identity-cookie", reference: "local://identity", broker: "lab-local", verified: "now", state: "online" }
];
</script>

<template>
  <div class="page-container">
    <PageHeader eyebrow="Protect" title="Credentials" description="Manage credential references without exposing secrets in the console or database.">
      <template #actions><el-button type="primary"><el-icon><Plus /></el-icon> Add credential reference</el-button></template>
    </PageHeader>
    <el-alert title="Secret values never appear here" description="MQTT+ stores the scheme, purpose and external reference. The actual secret remains with the configured secret manager." type="info" show-icon :closable="false" />
    <section class="panel panel--tight" style="margin-top: 12px">
      <div class="data-toolbar"><div class="data-toolbar__filters"><el-input placeholder="Search reference or Broker" style="width: 300px" /><el-select placeholder="Scheme" style="width: 160px"><el-option label="All schemes" value="all" /><el-option label="OIDC" value="oidc" /></el-select></div><span class="muted">{{ credentials.length }} references</span></div>
      <el-table :data="credentials">
        <el-table-column prop="name" label="Name" min-width="210"><template #default="{ row }"><span class="signal-mono">{{ row.name }}</span></template></el-table-column>
        <el-table-column prop="scheme" label="Scheme" width="160" />
        <el-table-column prop="username" label="Username" width="190" />
        <el-table-column prop="reference" label="Secret reference" min-width="320"><template #default="{ row }"><span class="protocol-text">{{ row.reference }}</span></template></el-table-column>
        <el-table-column prop="broker" label="Broker" width="160" />
        <el-table-column prop="verified" label="Last verified" width="130" />
        <el-table-column label="Action" width="170"><template #default><el-button link type="primary">Rotate</el-button><el-button link type="danger">Delete</el-button></template></el-table-column>
      </el-table>
    </section>
  </div>
</template>
