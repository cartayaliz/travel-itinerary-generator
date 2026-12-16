import { useState } from "react";
import { cerrarSesion } from "../../services/sessionService";
import DashboardLayout from "../../components/dashboard/DashboardLayout";
import AdminSidebar from "../../components/dashboard/AdminSidebar";

import CreateJefeTab from "../../components/admin/CreateJefeTab";
import CreateGuiaTab from "../../components/admin/CreateGuiaTab";

import "../../styles/guide.css";

/**
 * Compone el panel principal del administrador para provisión de cuentas.
 */
function AdminDashboard() {
  const [activeTab, setActiveTab] = useState("create-jefe");
  const adminNombre = sessionStorage.getItem("nombre") || "Administrador";

  function handleLogout() {
    cerrarSesion();
  }

  return (
    <DashboardLayout
      sidebar={
        <AdminSidebar
          activeTab={activeTab}
          onTabChange={setActiveTab}
          onLogout={handleLogout}
        />
      }
    >
      <header className="main-header">
        <h1>Admin Dashboard</h1>
        <p>Welcome back, {adminNombre}</p>
      </header>

      {activeTab === "create-jefe" && <CreateJefeTab />}

      {activeTab === "create-guia" && <CreateGuiaTab />}
    </DashboardLayout>
  );
}

export default AdminDashboard;