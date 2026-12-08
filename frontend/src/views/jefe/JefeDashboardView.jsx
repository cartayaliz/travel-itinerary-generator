
import { useState } from "react";
import { cerrarSesion } from "../../services/sessionService";

import DashboardLayout from "../../components/dashboard/DashboardLayout";
import JefeSidebar from "../../components/dashboard/JefeSidebar";

import ValidateItinerariesTab from "../../components/jefe/ValidateItinerariesTab";


/**
 * Compone el panel del jefe de operaciones.
 */
function JefeDashboard() {
  const [activeTab, setActiveTab] = useState("validate");

  /**
 * Cierra la sesión del jefe de operaciones.
 */
  function handleLogout() {
    cerrarSesion();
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
      {activeTab === "validate" && <ValidateItinerariesTab />}
    </DashboardLayout>
  );
}

export default JefeDashboard;
