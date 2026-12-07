
import { useState } from "react";
import { useNavigate } from "react-router-dom";

import DashboardLayout from "../../components/dashboard/DashboardLayout";
import JefeSidebar from "../../components/dashboard/JefeSidebar";

import ValidateItinerariesView from "./ValidateItinerariesView";
import { cerrarSesion } from "../../services/authService";

/**
 * Compone el panel del jefe de operaciones.
 */
function JefeDashboard() {
  const navigate = useNavigate();
  const [activeTab, setActiveTab] = useState("validate");

  /**
   * Cierra la sesión del jefe de operaciones.
   */
  function handleLogout() {
    cerrarSesion();
    navigate("/login", { replace: true });
  }

  return (
    <DashboardLayout
      sidebar={
        <JefeSidebar
          activeTab={activeTab}
          onTabChange={setActiveTab}
          onLogout={handleLogout}
        />
      }
    >
      {activeTab === "validate" && <ValidateItinerariesView />}
    </DashboardLayout>
  );
}

export default JefeDashboard;
