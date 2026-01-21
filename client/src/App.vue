<script setup lang="ts">
import { ref, onMounted, onUnmounted } from 'vue'
import type { StatusResponse } from './types'
import StatusPanel from './components/StatusPanel.vue'

const status = ref<StatusResponse | null>(null)
const error = ref<string | null>(null)
const loading = ref(true)

let intervalId: number | undefined

async function fetchStatus() {
  try {
    const response = await fetch('/api/status')
    if (!response.ok) {
      throw new Error(`HTTP ${response.status}`)
    }
    status.value = await response.json()
    error.value = null
  } catch (e) {
    error.value = e instanceof Error ? e.message : 'Failed to fetch status'
  } finally {
    loading.value = false
  }
}

onMounted(() => {
  fetchStatus()
  intervalId = window.setInterval(fetchStatus, 30000)
})

onUnmounted(() => {
  if (intervalId) {
    clearInterval(intervalId)
  }
})
</script>

<template>
  <div class="min-h-screen p-4">
    <header class="mb-4 mx-[1em]">
      <h1 class="text-2xl font-normal">Home Server Dashboard</h1>
    </header>

    <div v-if="loading" class="text-center p-8">
      Loading...
    </div>

    <div v-else-if="error" class="m-4 p-4 border rounded bg-red-50 text-red-700">
      Error: {{ error }}
    </div>

    <div v-else-if="status" class="flex flex-wrap">
      <StatusPanel
        v-for="(result, name) in status.data"
        :key="name"
        :name="String(name)"
        :result="result"
      />
    </div>

    <footer v-if="status" class="text-sm opacity-60 mt-4 mx-[1em]">
      Server v{{ status.serverVersion }} | Last update: {{ new Date(status.timestamp).toLocaleTimeString() }}
    </footer>
  </div>
</template>
