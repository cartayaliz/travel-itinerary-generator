
import { useLocation, useNavigate } from "react-router-dom";

import DashboardLayout from "../../components/dashboard/DashboardLayout";
import GuideSidebar from "../../components/dashboard/GuideSidebar";

import MyItinerariesTab from "../../components/guide/MyItinerariesTab";
import CreateActivityTab from "../../components/guide/CreateActivityTab";
import ProfileTab from "../../components/guide/ProfileTab";

import { cerrarSesion } from "../../services/authService";
import "./GuideDashboard.css";

/**
 * Compone el panel principal del guía.
 */
function GuideDashboard() {
  const location = useLocation();
  const navigate = useNavigate();

  const activeTab = location.state?.tab || "My Itineraries";
  const guiaNombre = localStorage.getItem("nombre");

  /**
   * Cierra la sesión del guía.
   */
  function handleLogout() {
    cerrarSesion();
    navigate("/login", { replace: true });
  }

  return (
    <DashboardLayout
      sidebar={<GuideSidebar onLogout={handleLogout} />}
    >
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
