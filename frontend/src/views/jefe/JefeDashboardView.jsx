
import { useState } from "react";
import { cerrarSesion } from "../../services/sessionService";
import DashboardLayout from "../../components/dashboard/DashboardLayout";
import JefeSidebar from "../../components/dashboard/JefeSidebar";

import ValidateItinerariesTab from "../../components/jefe/ValidateItinerariesTab";
import AuthorizeGuidesTab from "../../components/jefe/AuthorizeGuidesTab";
import CreateItineraryTab from "../../components/jefe/CreateItineraryTab";
import PackageTab from "../../components/jefe/PackageTab";
import CategoryTab from "../../components/jefe/CategoryTab";
import ManageGroupsTab from "../../components/groups/ManageGroupsTab";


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
      {activeTab === "authorize" && <AuthorizeGuidesTab />}
      {activeTab === "create-itinerary" && <CreateItineraryTab />}
      {activeTab === "package" && <PackageTab />}
      {activeTab === "category" && <CategoryTab />}
      {activeTab === "manage-groups" && <ManageGroupsTab />}
    </DashboardLayout>
  );
}

export default JefeDashboard;
