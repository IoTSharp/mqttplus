<script setup lang="ts">
import { computed, ref } from "vue";
import PageHeader from "@/components/PageHeader.vue";
import StatusPill from "@/components/StatusPill.vue";
import { useBrokerStore } from "@/stores/broker";

const store = useBrokerStore();
const query = ref("");
const stateFilter = ref("all");
const clients = computed(() => store.clients.filter(client => {
  const matchesQuery = [client.id, client.username, client.ip].join(" ").toLowerCase().includes(query.value.toLowerCase());
  const matchesState = stateFilter.value === "all" || client.state === stateFilter.value;
  return matchesQuery && matchesState;
}));
</script>

<template>
  <div class="page-container">
    <PageHeader eyebrow="Operations" title="Clients" description="Inspect live MQTT sessions, traffic, subscriptions and controlled disconnect actions." />
    <section class="panel panel--tight">
      <div class="data-toolbar">
        <div class="data-toolbar__filters">
          <el-input v-model="query" placeholder="Search Client ID, username, IP" style="width: 290px"><template #prefix><el-icon><Search /></el-icon></template></el-input>
          <el-select v-model="stateFilter" placeholder="State" style="width: 130px">
            <el-option label="All states" value="all" />
            <el-option label="Online" value="online" />
            <el-option label="Slow" value="slow" />
            <el-option label="Offline" value="offline" />
          </el-select>
        </div>
        <span class="muted signal-mono">{{ clients.length }} visible / {{ store.clients.length }} total</span>
      </div>
      <el-table :data="clients" size="small">
        <el-table-column prop="id" label="Client ID" min-width="190"><template #default="{ row }"><span class="signal-mono">{{ row.id }}</span><small class="table-sub">{{ row.username }}</small></template></el-table-column>
        <el-table-column label="State" width="120"><template #default="{ row }"><StatusPill :state="row.state === 'online' ? 'online' : row.state === 'slow' ? 'degraded' : 'offline'" /></template></el-table-column>
        <el-table-column prop="ip" label="IP address" width="140" />
        <el-table-column prop="protocol" label="Protocol" width="120" />
        <el-table-column prop="keepAlive" label="Keep alive" width="105"><template #default="{ row }">{{ row.keepAlive }} s</template></el-table-column>
        <el-table-column prop="subscriptions" label="Subscriptions" width="120" />
        <el-table-column prop="connectedSince" label="Connected" width="140" />
        <el-table-column label="Action" width="180"><template #default="{ row }"><el-button link type="primary" @click="$router.push('/clients/' + row.id)">Detail</el-button><el-button link type="danger" @click="store.disconnectClient(row.id)">Disconnect</el-button></template></el-table-column>
      </el-table>
      <div class="table-footer"><span>Last read {{ store.lastUpdated }}</span><span>MQTT topics preserve case and wildcard semantics</span></div>
    </section>
  </div>
</template>

<style scoped>
.table-sub { display: block; margin-top: 3px; color: var(--ink-faint); font: 10px "IBM Plex Mono", monospace; }
</style>
