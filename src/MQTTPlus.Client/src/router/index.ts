import { createRouter, createWebHistory } from "vue-router";
import AppShell from "@/layouts/AppShell.vue";
import LoginView from "@/views/LoginView.vue";
import LandingView from "@/views/LandingView.vue";
import RegisterView from "@/views/RegisterView.vue";
import OverviewView from "@/views/OverviewView.vue";
import BrokersView from "@/views/BrokersView.vue";
import BrokerDetailView from "@/views/BrokerDetailView.vue";
import ClientsView from "@/views/ClientsView.vue";
import ClientDetailView from "@/views/ClientDetailView.vue";
import SessionsView from "@/views/SessionsView.vue";
import SubscriptionsView from "@/views/SubscriptionsView.vue";
import TopicsView from "@/views/TopicsView.vue";
import TopicDetailView from "@/views/TopicDetailView.vue";
import MessageTraceView from "@/views/MessageTraceView.vue";
import RetainedView from "@/views/RetainedView.vue";
import UsersView from "@/views/UsersView.vue";
import RolesView from "@/views/RolesView.vue";
import CredentialsView from "@/views/CredentialsView.vue";
import BannedClientsView from "@/views/BannedClientsView.vue";
import AuditView from "@/views/AuditView.vue";
import IntegrationsView from "@/views/IntegrationsView.vue";
import ResourceView from "@/views/ResourceView.vue";
import SettingsView from "@/views/SettingsView.vue";
import NotFoundView from "@/views/NotFoundView.vue";
import { useAuthStore } from "@/stores/auth";

const routes = [
  {
    path: "/welcome",
    component: LandingView
  },
  {
    path: "/register",
    component: RegisterView
  },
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
      { path: "brokers/:id", component: BrokerDetailView, meta: { title: "Broker detail" } },
      { path: "clients", component: ClientsView, meta: { title: "Clients" } },
      { path: "clients/:id", component: ClientDetailView, meta: { title: "Client detail" } },
      { path: "sessions", component: SessionsView, meta: { title: "Sessions" } },
      { path: "subscriptions", component: SubscriptionsView, meta: { title: "Subscriptions" } },
      { path: "topics", component: TopicsView, meta: { title: "Topics" } },
      { path: "topics/:topic", component: TopicDetailView, meta: { title: "Topic detail" } },
      { path: "trace", component: MessageTraceView, meta: { title: "Message trace" } },
      { path: "retained", component: RetainedView, meta: { title: "Retained messages" } },
      { path: "access/users", component: UsersView, meta: { title: "Users" } },
      { path: "access/roles", component: RolesView, meta: { title: "Roles" } },
      { path: "access/credentials", component: CredentialsView, meta: { title: "Credentials" } },
      { path: "access/banned", component: BannedClientsView, meta: { title: "Banned clients" } },
      { path: "audit", component: AuditView, meta: { title: "Audit" } },
      { path: "settings", component: SettingsView, meta: { title: "Settings" } },
      { path: "integrations", component: IntegrationsView, meta: { title: "Integrations" } }
    ]
  },
  {
    path: "/:pathMatch(.*)*",
    component: NotFoundView
  }
];

const router = createRouter({
  history: createWebHistory(),
  routes,
  scrollBehavior: () => ({ top: 0 })
});

router.beforeEach(async to => {
  const auth = useAuthStore();
  await auth.restore();

  if (to.path === "/login") {
    return auth.isAuthenticated ? "/overview" : true;
  }

  if (to.path === "/welcome" || to.path === "/register") {
    return auth.isAuthenticated ? "/overview" : true;
  }

  return auth.isAuthenticated ? true : { path: "/login", query: { redirect: to.fullPath } };
});

export default router;
