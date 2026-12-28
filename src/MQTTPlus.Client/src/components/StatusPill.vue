<script setup lang="ts">
defineProps<{
  state: string;
}>();
</script>

<template>
  <span class="status-pill" :class="'status-pill--' + state">{{ state }}</span>
</template>
