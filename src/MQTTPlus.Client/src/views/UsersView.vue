<script setup lang="ts">
import PageHeader from "@/components/PageHeader.vue";

const users = [
  { userName: "admin", name: "System Administrator", roles: ["admin"], credentials: 2, login: "2025-01-26 09:58:11", state: "online" },
  { userName: "ops", name: "Operations Engineer", roles: ["operator"], credentials: 1, login: "2025-01-26 10:12:03", state: "online" },
  { userName: "viewer", name: "Read-only User", roles: ["viewer"], credentials: 1, login: "2025-01-26 08:46:17", state: "online" },
  { userName: "svc-collector", name: "Data Collector", roles: ["service"], credentials: 1, login: "2025-01-26 10:03:21", state: "online" },
  { userName: "auditor", name: "Audit Reviewer", roles: ["auditor"], credentials: 1, login: "2025-01-25 09:41:05", state: "online" }
];
</script>

<template>
  <div class="page-container">
    <PageHeader eyebrow="Protect" title="Users" description="EF Core Identity users, roles, credential references and recent access context.">
      <template #actions><el-button type="primary"><el-icon><Plus /></el-icon> Add user</el-button></template>
    </PageHeader>
    <section class="panel panel--tight">
      <div class="data-toolbar"><div class="data-toolbar__filters"><el-input placeholder="Search username or name" style="width: 260px" /><el-select placeholder="Role" style="width: 150px"><el-option label="All roles" value="all" /><el-option label="Operator" value="operator" /></el-select></div><span class="muted">{{ users.length }} users</span></div>
      <el-table :data="users">
        <el-table-column prop="userName" label="Username" min-width="170"><template #default="{ row }"><span class="signal-mono">{{ row.userName }}</span></template></el-table-column>
        <el-table-column prop="name" label="Full name" min-width="220" />
        <el-table-column label="Roles" min-width="180"><template #default="{ row }"><el-tag v-for="role in row.roles" :key="role" size="small" effect="dark">{{ role }}</el-tag></template></el-table-column>
        <el-table-column prop="credentials" label="Credentials" width="120" />
        <el-table-column prop="login" label="Last login" width="180" />
        <el-table-column label="Status" width="130"><template #default><span class="signal-text">● Active</span></template></el-table-column>
        <el-table-column label="Action" width="170"><template #default><el-button link type="primary">Edit</el-button><el-button link type="danger">Disable</el-button></template></el-table-column>
      </el-table>
    </section>
    <div class="content-grid content-grid--2" style="margin-top: 12px">
      <section class="panel"><div class="panel-heading"><div><h2>Identity policy</h2><p>EF CORE IDENTITY</p></div></div><ul class="policy-list"><li>Minimum password length <strong>12</strong></li><li>Require upper, lower, digit and symbol <strong>yes</strong></li><li>Lockout on failed sign-in <strong>enabled</strong></li><li>Session scheme <strong>Identity Cookie</strong></li></ul></section>
      <section class="panel"><div class="panel-heading"><div><h2>Recent access</h2><p>LAST 24 HOURS</p></div></div><ul class="policy-list"><li><span class="signal-text">09:58</span> admin signed in from 10.42.1.10</li><li><span class="signal-text">10:12</span> ops viewed Client detail</li><li><span class="caution-text">10:18</span> viewer attempted credentials page</li></ul></section>
    </div>
  </div>
</template>

<style scoped>
.policy-list { display: grid; gap: 13px; margin: 0; padding: 0; color: var(--ink-muted); list-style: none; }
.policy-list li { display: flex; justify-content: space-between; gap: 12px; padding-bottom: 10px; border-bottom: 1px solid var(--line); }
.policy-list strong { color: var(--ink); font-family: "IBM Plex Mono", monospace; font-weight: 500; }
</style>
