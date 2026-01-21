<script setup lang="ts">
import type { CommandResult } from '../types'

defineProps<{
  name: string
  result: CommandResult
}>()
</script>

<template>
  <div :class="['panel', { 'panel-failed': !result.success }]">
    <div class="flex items-center justify-between mb-2">
      <h2 class="text-lg font-normal capitalize">{{ name }}</h2>
      <span class="text-sm">
        {{ result.success ? '✅' : '❌' }}
      </span>
    </div>
    <code class="block whitespace-pre-wrap break-all text-xs leading-relaxed">{{ result.output || result.error }}</code>
  </div>
</template>

<style scoped>
.panel {
  @apply m-4 p-4 border rounded bg-white;
  width: calc(100% - 2rem);
}

.panel-failed {
  @apply bg-red-50;
}

@media (min-width: 600px) {
  .panel {
    width: calc(50% - 2rem);
  }
}

code {
  font-family: ui-monospace, monospace;
  font-size: 0.75rem;
}
</style>
