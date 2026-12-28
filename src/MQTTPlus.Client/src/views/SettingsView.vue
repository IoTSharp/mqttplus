<script setup lang="ts">
import PageHeader from "@/components/PageHeader.vue";
</script>

<template>
  <div class="page-container">
    <PageHeader eyebrow="System" title="Settings" description="Listener, trace, refresh and data-retention configuration with draft, diff and rollback.">
      <template #actions><el-button>Discard draft</el-button><el-button type="primary">Save draft</el-button></template>
    </PageHeader>
    <div class="content-grid content-grid--2">
      <section class="panel">
        <div class="panel-heading"><div><h2>Runtime</h2><p>MQTTPLUS SERVER</p></div></div>
        <el-form label-position="top">
          <el-form-item label="Instance name"><el-input model-value="Local MQTTnet" /></el-form-item>
          <el-form-item label="Management path"><el-input model-value="/" /></el-form-item>
          <el-form-item label="Refresh window"><el-select model-value="10"><el-option label="5 seconds" value="5" /><el-option label="10 seconds" value="10" /><el-option label="30 seconds" value="30" /></el-select></el-form-item>
        </el-form>
      </section>
      <section class="panel">
        <div class="panel-heading"><div><h2>Trace limits</h2><p>CONTROLLED DIAGNOSTICS</p></div></div>
        <el-form label-position="top">
          <el-form-item label="Maximum duration"><el-input model-value="60" /></el-form-item>
          <el-form-item label="Maximum events"><el-input model-value="10000" /></el-form-item>
          <el-form-item label="Payload capture"><el-switch active-text="Redacted by default" /></el-form-item>
        </el-form>
      </section>
    </div>
    <section class="panel" style="margin-top: 12px"><div class="panel-heading"><div><h2>Change preview</h2><p>NO ACTIVE DIFF</p></div></div><el-alert title="Settings are currently in read-only preview mode" description="Publishing configuration changes will require permission and create an audit event." type="info" :closable="false" show-icon /></section>
  </div>
</template>
