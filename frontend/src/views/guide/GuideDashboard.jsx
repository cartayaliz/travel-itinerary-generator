import { useLocation } from "react-router-dom";

import DashboardLayout from "../../components/dashboard/DashboardLayout";
import GuideSidebar from "../../components/dashboard/GuideSidebar";

import MyItinerariesTab from "../../components/guide/MyItinerariesTab";
import CreateActivityTab from "../../components/guide/CreateActivityTab";
import ProfileTab from "../../components/guide/ProfileTab";

import "./GuideDashboard.css";

/**
 * Compone el panel principal del guía.
 * La navegación se determina mediante el estado de React Router.
 */
function GuideDashboard() {
  const location = useLocation();

  const activeTab = location.state?.tab || "My Itineraries";
  const guiaNombre = localStorage.getItem("nombre");

  return (
    <DashboardLayout sidebar={<GuideSidebar />}>
      <header className="main-header">
        <h1>Guide Dashboard</h1>
        <p>Welcome back, {guiaNombre}</p>
      </header>

      {activeTab === "My Itineraries" && <MyItinerariesTab />}

      {activeTab === "Create Activity" && <CreateActivityTab />}

      {activeTab === "Profile" && <ProfileTab />}
    </DashboardLayout>
  );
}

export default GuideDashboard;