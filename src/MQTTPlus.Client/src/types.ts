export type BrokerKind = "managed" | "attached" | "remote" | "cluster";

export interface Broker {
  id: string;
  name: string;
  kind: BrokerKind;
  endpoint: string;
  status: "online" | "degraded" | "offline";
  version: string;
  groupId: string;
  weight: number;
  clients: number;
  messageRate: number;
  lastReadAt: string;
  capabilities: string[];
}

export interface Client {
  id: string;
  username: string;
  state: "online" | "slow" | "offline";
  protocol: "MQTT 5.0" | "MQTT 3.1.1" | "MQTT 3.1";
  ip: string;
  keepAlive: number;
  subscriptions: number;
  received: number;
  sent: number;
  connectedSince: string;
  brokerId: string;
}

export interface Metric {
  label: string;
  value: string;
  delta: string;
  tone: "signal" | "protocol" | "caution" | "danger";
  icon: string;
}

export interface AuditEvent {
  id: string;
  time: string;
  user: string;
  action: string;
  resource: string;
  result: "success" | "warning" | "error";
  context: string;
}

export interface TopicMessage {
  time: string;
  topic: string;
  clientId: string;
  direction: "IN" | "OUT";
  qos: 0 | 1 | 2;
  size: number;
  retained: boolean;
  payload: string;
}
