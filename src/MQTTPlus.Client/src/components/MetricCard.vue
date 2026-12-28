<script setup lang="ts">
import type { Metric } from "@/types";

defineProps<{
  metric: Metric;
  index: number;
}>();
</script>

<template>
  <div class="panel metric-card" :class="'metric-card--' + metric.tone">
    <div class="metric-card__top">
      <span>{{ metric.label }}</span>
      <span class="metric-card__key">{{ String(index + 1).padStart(2, "0") }}</span>
    </div>
    <div class="metric-card__value">{{ metric.value }}</div>
    <div class="metric-card__delta">{{ metric.icon }} {{ metric.delta }}</div>
  </div>
</template>
