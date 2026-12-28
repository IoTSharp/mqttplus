<script setup lang="ts">
import { useRouter } from "vue-router";
const router = useRouter();
</script>

<template>
  <div class="page-shell"><div class="page-container"><div class="empty-state"><div><div class="page-header__eyebrow">404 signal lost</div><h1>Route not found.</h1><p class="muted">The control room path does not exist.</p><el-button type="primary" @click="router.push('/overview')">Back to Overview</el-button></div></div></div></div>
</template>
