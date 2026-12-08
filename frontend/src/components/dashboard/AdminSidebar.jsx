import DashboardSidebar from "./DashboardSidebar";
import Button from "../ui/Button";

/**
 * Define la navegación y el cierre de sesión del administrador.
 */
function AdminSidebar({ activeTab, onTabChange, onLogout }) {
    const items = [
        {
            id: "create-jefe",
            label: "Create Jefe de Operaciones",
            active: activeTab === "create-jefe",
            onClick: () => onTabChange("create-jefe"),
        },
        {
            id: "create-guia",
            label: "Create Guia Turistico",
            active: activeTab === "create-guia",
            onClick: () => onTabChange("create-guia"),
        },
    ];

    return (
        <DashboardSidebar
            title="Admin Menu"
            items={items}
            footer={
                <Button texto="Logout" onClick={onLogout} />
            }
        />
    );
}

export default AdminSidebar;