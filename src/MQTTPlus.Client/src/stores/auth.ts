import { computed, ref } from "vue";
import { defineStore } from "pinia";

export const useAuthStore = defineStore("auth", () => {
  const user = ref({
    userName: "operator",
    displayName: "Ops / MQTT+",
    role: "Operations"
  });
  const isAuthenticated = computed(() => Boolean(user.value));

  function logout() {
    user.value = {
      userName: "operator",
      displayName: "Ops / MQTT+",
      role: "Operations"
    };
  }

  return { user, isAuthenticated, logout };
});
