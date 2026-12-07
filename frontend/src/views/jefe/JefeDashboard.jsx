import { useState } from "react";
import { useNavigate } from "react-router-dom";

import DashboardLayout from "../../components/dashboard/DashboardLayout";
import JefeSidebar from "../../components/dashboard/JefeSidebar";

import ValidateItinerariesView from "./ValidateItinerariesView";

/**
 * Compone el panel del jefe de operaciones.
 * Controla la sección activa y las acciones propias de su sesión.
 */
function JefeDashboard() {
  const navigate = useNavigate();
  const [activeTab, setActiveTab] = useState("validate");

  /**
   * Cierra la sesión y regresa al formulario de acceso.
   */
  const handleLogout = () => {
    localStorage.removeItem("token");
    localStorage.removeItem("usuarioID");
    localStorage.removeItem("userName");

    navigate("/login");
  };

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