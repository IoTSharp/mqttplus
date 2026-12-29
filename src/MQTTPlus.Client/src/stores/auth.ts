import { computed, ref } from "vue";
import { defineStore } from "pinia";
import { api, type AuthUser } from "@/api/client";

export const useAuthStore = defineStore("auth", () => {
  const user = ref<AuthUser | null>(null);
  const loading = ref(false);
  const restored = ref(false);
  const isAuthenticated = computed(() => user.value !== null);

  async function restore() {
    if (restored.value) {
      return user.value;
    }

    restored.value = true;
    try {
      user.value = await api.me();
    } catch {
      user.value = null;
    }

    return user.value;
  }

  async function login(userName: string, password: string) {
    loading.value = true;
    try {
      user.value = await api.login(userName, password);
      restored.value = true;
      return user.value;
    } finally {
      loading.value = false;
    }
  }

  function setUser(value: AuthUser) {
    user.value = value;
    restored.value = true;
  }

  async function logout() {
    try {
      await api.logout();
    } finally {
      user.value = null;
      restored.value = true;
    }
  }

  return {
    user,
    loading,
    restored,
    isAuthenticated,
    restore,
    login,
    setUser,
    logout
  };
});
