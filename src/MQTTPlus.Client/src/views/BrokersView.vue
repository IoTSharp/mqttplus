<script setup lang="ts">
import PageHeader from "@/components/PageHeader.vue";
import StatusPill from "@/components/StatusPill.vue";
import { useBrokerStore } from "@/stores/broker";

const store = useBrokerStore();
</script>

<template>
  <div class="page-container">
    <PageHeader eyebrow="Fleet control" title="Brokers" description="Register, inspect and route across MQTTnet and compatible Broker adapters.">
      <template #actions><el-button type="primary"><el-icon><Plus /></el-icon> Register Broker</el-button></template>
    </PageHeader>

    <div class="content-grid content-grid--3">
      <article v-for="broker in store.brokers" :key="broker.id" class="panel broker-card">
        <div class="broker-card__top">
          <div>
            <span class="eyebrow-mini">{{ broker.kind }}</span>
            <h2>{{ broker.name }}</h2>
          </div>
          <StatusPill :state="broker.status === 'online' ? 'online' : 'degraded'" />
        </div>
        <div class="broker-card__endpoint signal-mono">{{ broker.endpoint }}</div>
        <dl class="broker-facts">
          <div><dt>Version</dt><dd>{{ broker.version }}</dd></div>
          <div><dt>Clients</dt><dd>{{ broker.clients.toLocaleString() }}</dd></div>
          <div><dt>Rate</dt><dd>{{ (broker.messageRate / 1000).toFixed(1) }}k msg/min</dd></div>
          <div><dt>Group / weight</dt><dd>{{ broker.groupId }} / {{ broker.weight }}</dd></div>
        </dl>
        <div class="capability-list">
          <el-tag v-for="capability in broker.capabilities" :key="capability" size="small" effect="dark">{{ capability }}</el-tag>
        </div>
        <div class="broker-card__actions">
          <el-button size="small" @click="$router.push('/brokers/' + broker.id)">Detail</el-button>
          <el-button size="small">Health check</el-button>
        </div>
      </article>
    </div>

    <section class="panel panel--tight" style="margin-top: 12px">
      <div class="data-toolbar">
        <div><strong>Registered instances</strong><span class="muted"> · {{ store.brokers.length }} total</span></div>
        <el-input placeholder="Search instance, endpoint or group" style="width: 300px" />
      </div>
      <el-table :data="store.brokers">
        <el-table-column prop="name" label="Instance" min-width="180" />
        <el-table-column prop="kind" label="Kind" width="120" />
        <el-table-column prop="endpoint" label="Management endpoint" min-width="260" />
        <el-table-column prop="groupId" label="Group" width="140" />
        <el-table-column prop="weight" label="Weight" width="100" />
        <el-table-column label="Status" width="130"><template #default="{ row }"><StatusPill :state="row.status === 'online' ? 'online' : 'degraded'" /></template></el-table-column>
        <el-table-column label="Action" width="160"><template #default="{ row }"><el-button link type="primary" @click="$router.push('/brokers/' + row.id)">Open detail</el-button></template></el-table-column>
      </el-table>
    </section>
  </div>
</template>

<style scoped lang="scss">
.broker-card { min-height: 300px; }
.broker-card__top { display: flex; justify-content: space-between; gap: 12px; }
.eyebrow-mini { color: var(--signal); font: 10px "IBM Plex Mono", monospace; letter-spacing: .12em; text-transform: uppercase; }
.broker-card h2 { margin: 8px 0 0; font-size: 20px; }
.broker-card__endpoint { margin: 20px 0; color: var(--protocol); font-size: 12px; }
.broker-facts { display: grid; gap: 8px; margin: 0; }
.broker-facts div { display: flex; justify-content: space-between; border-bottom: 1px solid var(--line); padding-bottom: 7px; }
.broker-facts dt { color: var(--ink-muted); }
.broker-facts dd { margin: 0; text-align: right; }
.capability-list { display: flex; flex-wrap: wrap; gap: 6px; margin-top: 16px; }
.broker-card__actions { display: flex; gap: 8px; margin-top: 20px; }
</style>
