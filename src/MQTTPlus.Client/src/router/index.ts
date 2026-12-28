import { createRouter, createWebHistory } from "vue-router";
import AppShell from "@/layouts/AppShell.vue";
import LoginView from "@/views/LoginView.vue";
import OverviewView from "@/views/OverviewView.vue";
import BrokersView from "@/views/BrokersView.vue";
import ClientsView from "@/views/ClientsView.vue";
import ClientDetailView from "@/views/ClientDetailView.vue";
import TopicsView from "@/views/TopicsView.vue";
import TopicDetailView from "@/views/TopicDetailView.vue";
import MessageTraceView from "@/views/MessageTraceView.vue";
import RetainedView from "@/views/RetainedView.vue";
import UsersView from "@/views/UsersView.vue";
import CredentialsView from "@/views/CredentialsView.vue";
import AuditView from "@/views/AuditView.vue";
import ResourceView from "@/views/ResourceView.vue";
import SettingsView from "@/views/SettingsView.vue";
import NotFoundView from "@/views/NotFoundView.vue";

const routes = [
  {
    path: "/login",
    component: LoginView
  },
  {
    path: "/",
    component: AppShell,
    children: [
      { path: "", redirect: "/overview" },
      { path: "overview", component: OverviewView, meta: { title: "Overview" } },
      { path: "brokers", component: BrokersView, meta: { title: "Brokers" } },
      { path: "clients", component: ClientsView, meta: { title: "Clients" } },
      { path: "clients/:id", component: ClientDetailView, meta: { title: "Client detail" } },
      { path: "sessions", component: ResourceView, props: { resource: "Sessions", description: "Persistent MQTT sessions and pending deliveries." }, meta: { title: "Sessions" } },
      { path: "subscriptions", component: ResourceView, props: { resource: "Subscriptions", description: "Client subscriptions, QoS and retain handling." }, meta: { title: "Subscriptions" } },
      { path: "topics", component: TopicsView, meta: { title: "Topics" } },
      { path: "topics/:topic", component: TopicDetailView, meta: { title: "Topic detail" } },
      { path: "trace", component: MessageTraceView, meta: { title: "Message trace" } },
      { path: "retained", component: RetainedView, meta: { title: "Retained messages" } },
      { path: "access/users", component: UsersView, meta: { title: "Users" } },
      { path: "access/roles", component: ResourceView, props: { resource: "Roles and permissions", description: "Identity roles and scoped operational permissions." }, meta: { title: "Roles" } },
      { path: "access/credentials", component: CredentialsView, meta: { title: "Credentials" } },
      { path: "access/banned", component: ResourceView, props: { resource: "Banned clients", description: "Client identifiers, addresses and flapping detection state." }, meta: { title: "Banned clients" } },
      { path: "audit", component: AuditView, meta: { title: "Audit" } },
      { path: "settings", component: SettingsView, meta: { title: "Settings" } },
      { path: "integrations", component: ResourceView, props: { resource: "Integrations", description: "Prometheus, Webhook, OpenTelemetry and SonnetDB adapters." }, meta: { title: "Integrations" } }
    ]
  },
  {
    path: "/:pathMatch(.*)*",
    component: NotFoundView
  }
];

export default createRouter({
  history: createWebHistory(),
  routes,
  scrollBehavior: () => ({ top: 0 })
});
