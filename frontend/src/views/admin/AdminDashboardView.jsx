import { useState } from "react";
import { cerrarSesion } from "../../services/sessionService";
import DashboardLayout from "../../components/dashboard/DashboardLayout";
import AdminSidebar from "../../components/dashboard/AdminSidebar";
import UserTab from "../../components/admin/UserTab";

import "../../styles/guide.css";

function AdminDashboard() {
  const [activeTab, setActiveTab] = useState("users");
  const adminNombre = localStorage.getItem("nombre") || "Administrador";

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

      {activeTab === "users" && <UserTab />}
    </DashboardLayout>
  );
}

export default AdminDashboard;