import { createBrowserRouter } from "react-router";
import { RootLayout } from "../components/RootLayout";
import { Dashboard } from "../components/Dashboard";
import { LoginPage } from "../components/LoginPage";
import { DeliveryDashboard } from "../components/DeliveryDashboard";
import { DevOpsDashboard } from "../components/DevOpsDashboard";
import { AdminDashboard } from "../components/AdminDashboard";
import { CreateTicket } from "../components/CreateTicket";
import { TicketDetail } from "../components/TicketDetail";
import { TicketHistory } from "../components/TicketHistory";
import { SettingsPage } from "../components/SettingsPage";
import { AdminSectionPage } from "../components/AdminSectionPage";
import { NotFound } from "../components/NotFound";
import { appStore } from "../lib/appStore";

// Auto-login as delivery team member if no user is logged in
const ensureLoggedIn = () => {
  const existingUser = appStore.currentUser;

  if (existingUser) {
    console.log('[Auto-Login] User already logged in:', existingUser.name, existingUser.role);
    return;
  }

  console.log('[Auto-Login] No existing user, logging in as delivery team member');
  const deliveryUser = appStore.users.find(u => u.role === 'delivery');
  if (deliveryUser) {
    appStore.setCurrentUser(deliveryUser);
    console.log('[Auto-Login] Logged in as:', deliveryUser.name);
  }
};

// Execute auto-login
ensureLoggedIn();

export const router = createBrowserRouter([
  {
    path: "/",
    Component: RootLayout,
    children: [
      { index: true, Component: Dashboard }, // Router component that redirects based on role
      { path: "delivery", Component: DeliveryDashboard },
      { path: "delivery/create", Component: CreateTicket },
      { path: "delivery/ticket/:id", Component: TicketDetail },
      { path: "delivery/history", Component: TicketHistory },
      { path: "devops", Component: DevOpsDashboard },
      { path: "devops/ticket/:id", Component: TicketDetail },
      { path: "devops/history", Component: TicketHistory },
      { path: "admin", Component: AdminDashboard },
      { path: "admin/section/:section", Component: AdminSectionPage },
      { path: "admin/history", Component: TicketHistory },
      { path: "admin/settings", Component: SettingsPage },
      { path: "login", Component: LoginPage },
      { path: "*", Component: NotFound },
    ],
  },
]);