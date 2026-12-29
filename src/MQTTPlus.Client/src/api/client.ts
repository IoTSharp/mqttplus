import type { Broker, Client, TopicMessage } from "@/types";

export interface AuthUser {
  id: string;
  userName: string;
  email?: string;
  displayName?: string;
}

const basePath = import.meta.env.VITE_API_BASE ?? "/api";

async function request<T>(path: string, init?: RequestInit): Promise<T> {
  const response = await fetch(basePath + path, {
    credentials: "include",
    headers: {
      "Content-Type": "application/json",
      ...(init?.headers ?? {})
    },
    ...init
  });

  if (!response.ok) {
    throw new Error("MQTT+ API request failed: " + response.status);
  }

  return response.json() as Promise<T>;
}

export const api = {
  login: (userName: string, password: string) =>
    request<AuthUser>("/auth/login", {
      method: "POST",
      body: JSON.stringify({ userName, password })
    }),
  logout: () =>
    request<void>("/auth/logout", {
      method: "POST"
    }),
  me: () => request<AuthUser>("/auth/me"),
  getOverview: () => request<Record<string, unknown>>("/overview"),
  getBrokers: () => request<Broker[]>("/brokers"),
  getClients: () => request<Client[]>("/clients"),
  disconnectClient: (id: string) =>
    request<Record<string, unknown>>("/clients/" + encodeURIComponent(id) + "/disconnect", {
      method: "POST"
    }),
  getTopicMessages: (topic: string) =>
    request<TopicMessage[]>("/topics/" + encodeURIComponent(topic) + "/messages"),
  publish: (payload: Record<string, unknown>) =>
    request<Record<string, unknown>>("/messages/publish", {
      method: "POST",
      body: JSON.stringify(payload)
    })
};

export const mock = {
  brokers(): Broker[] {
    return [
      {
        id: "prod-east-01",
        name: "prod-east-01",
        kind: "managed",
        endpoint: "0.0.0.0:1883",
        status: "online",
        version: "MQTTnet 5.2.0",
        groupId: "plant-east",
        weight: 5,
        clients: 4892,
        messageRate: 6240000,
        lastReadAt: "10:51:42",
        capabilities: ["client.list", "client.disconnect", "message.inject", "retained.list", "metrics.read"]
      },
      {
        id: "prod-east-02",
        name: "prod-east-02",
        kind: "remote",
        endpoint: "https://broker-east-02.example/api",
        status: "degraded",
        version: "EMQX adapter",
        groupId: "plant-east",
        weight: 3,
        clients: 1312,
        messageRate: 1880000,
        lastReadAt: "10:51:38",
        capabilities: ["client.list", "metrics.read"]
      },
      {
        id: "lab-local",
        name: "lab-local",
        kind: "managed",
        endpoint: "127.0.0.1:1883",
        status: "online",
        version: "MQTTnet 5.2.0",
        groupId: "lab",
        weight: 1,
        clients: 42,
        messageRate: 1284,
        lastReadAt: "10:51:42",
        capabilities: ["client.list", "client.disconnect", "message.inject", "retained.list", "metrics.read"]
      }
    ];
  },
  clients(): Client[] {
    return [
      { id: "plc-line1-001", username: "line1-gw", state: "online", protocol: "MQTT 5.0", ip: "10.42.1.101", keepAlive: 60, subscriptions: 24, received: 12940, sent: 12876, connectedSince: "12d 04:21:03", brokerId: "prod-east-01" },
      { id: "plc-line1-002", username: "line1-gw", state: "online", protocol: "MQTT 5.0", ip: "10.42.1.102", keepAlive: 60, subscriptions: 24, received: 12887, sent: 12903, connectedSince: "12d 04:19:27", brokerId: "prod-east-01" },
      { id: "sensor-temp-034", username: "sensor-34", state: "slow", protocol: "MQTT 3.1.1", ip: "10.42.2.34", keepAlive: 120, subscriptions: 8, received: 1301, sent: 1297, connectedSince: "12d 04:18:22", brokerId: "prod-east-01" },
      { id: "sensor-press-017", username: "sensor-17", state: "online", protocol: "MQTT 3.1.1", ip: "10.42.2.17", keepAlive: 120, subscriptions: 8, received: 1294, sent: 1289, connectedSince: "12d 04:17:40", brokerId: "prod-east-01" },
      { id: "gw-plant-a", username: "plant-gateway", state: "online", protocol: "MQTT 5.0", ip: "10.42.10.11", keepAlive: 60, subscriptions: 142, received: 98341, sent: 98088, connectedSince: "12d 04:11:08", brokerId: "prod-east-01" },
      { id: "warehouse-reader-04", username: "warehouse", state: "offline", protocol: "MQTT 5.0", ip: "10.42.6.14", keepAlive: 60, subscriptions: 12, received: 812, sent: 789, connectedSince: "01:42:11", brokerId: "prod-east-02" }
    ];
  }
};
