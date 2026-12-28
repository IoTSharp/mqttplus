<script setup lang="ts">
import PageHeader from "@/components/PageHeader.vue";
const roles = [
  { name: "admin", users: 1, scope: "All Brokers", permissions: 13, danger: "Full control" },
  { name: "operator", users: 1, scope: "plant-east", permissions: 8, danger: "Controlled operations" },
  { name: "viewer", users: 1, scope: "All Brokers", permissions: 5, danger: "Read only" },
  { name: "auditor", users: 1, scope: "All Brokers", permissions: 2, danger: "Audit only" }
];
</script>

<template>
  <div class="page-container"><PageHeader eyebrow="Protect" title="Roles and permissions" description="Scoped permissions keep observation, operation, user management and audit responsibilities separate." /><section class="panel panel--tight"><div class="data-toolbar"><strong>Role matrix</strong><el-button type="primary" size="small"><el-icon><Plus /></el-icon> Add role</el-button></div><el-table :data="roles"><el-table-column prop="name" label="Role" width="180"><template #default="{row}"><span class="signal-mono">{{ row.name }}</span></template></el-table-column><el-table-column prop="users" label="Users" width="100" /><el-table-column prop="scope" label="Scope" min-width="220" /><el-table-column prop="permissions" label="Permissions" width="130" /><el-table-column prop="danger" label="Operating posture" min-width="220" /><el-table-column label="Action" width="150"><template #default><el-button link type="primary">Edit</el-button><el-button link type="danger">Delete</el-button></template></el-table-column></el-table></section></div>
</template>
