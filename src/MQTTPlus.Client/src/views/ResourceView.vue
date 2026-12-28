<script setup lang="ts">
import PageHeader from "@/components/PageHeader.vue";

withDefaults(defineProps<{
  resource: string;
  description: string;
}>(), {
  resource: "Resource",
  description: "Operational resource management."
});
</script>

<template>
  <div class="page-container">
    <PageHeader eyebrow="Operations" :title="resource" :description="description">
      <template #actions><el-button type="primary"><el-icon><Plus /></el-icon> Add {{ resource }}</el-button></template>
    </PageHeader>
    <section class="panel panel--tight">
      <div class="data-toolbar"><div class="data-toolbar__filters"><el-input placeholder="Search current resource" style="width: 290px" /><el-select placeholder="Status" style="width: 150px"><el-option label="All status" value="all" /><el-option label="Active" value="active" /></el-select></div><span class="muted">Controlled resource view</span></div>
      <div class="empty-state"><div><el-icon size="36"><DataAnalysis /></el-icon><h3>{{ resource }} is ready for the next adapter</h3><p class="muted">The page shell, permissions and operation feedback are in place. Runtime data will come from the versioned management API.</p></div></div>
    </section>
  </div>
</template>
