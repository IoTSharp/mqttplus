import { computed, ref } from "vue";
import { defineStore } from "pinia";
import { api, mock } from "@/api/client";
import type { Broker, Client } from "@/types";

export const useBrokerStore = defineStore("broker", () => {
  const brokers = ref<Broker[]>(mock.brokers());
  const clients = ref<Client[]>(mock.clients());
  const currentBrokerId = ref("prod-east-01");
  const loading = ref(false);
  const usingMockData = ref(true);
  const lastUpdated = ref("10:51:42");

  const currentBroker = computed(() =>
    brokers.value.find(item => item.id === currentBrokerId.value) ?? brokers.value[0]
  );

  const currentClients = computed(() =>
    clients.value.filter(item => item.brokerId === currentBrokerId.value)
  );

  async function refresh() {
    loading.value = true;
    try {
      const [remoteBrokers, remoteClients] = await Promise.all([
        api.getBrokers(),
        api.getClients()
      ]);
      if (remoteBrokers.length) {
        brokers.value = remoteBrokers;
        usingMockData.value = false;
      }
      if (remoteClients.length) {
        clients.value = remoteClients;
        usingMockData.value = false;
      }
    } catch {
      usingMockData.value = true;
    } finally {
      lastUpdated.value = new Date().toLocaleTimeString("zh-CN", { hour12: false });
      loading.value = false;
    }
  }

  function selectBroker(id: string) {
    currentBrokerId.value = id;
  }

  async function disconnectClient(id: string) {
    if (usingMockData.value) {
      clients.value = clients.value.map(client =>
        client.id === id ? { ...client, state: "offline" } : client
      );
      return;
    }
    await api.disconnectClient(id);
    await refresh();
  }

  return {
    brokers,
    clients,
    currentBrokerId,
    currentBroker,
    currentClients,
    loading,
    usingMockData,
    lastUpdated,
    refresh,
    selectBroker,
    disconnectClient
  };
});
