import { useNavigate } from "react-router-dom";

import DashboardSidebar from "./DashboardSidebar";
import Button from "../ui/Button";

/**
 * Define la navegación y las acciones del panel del jefe.
 * La representación visual del menú se delega en DashboardSidebar.
 */
function JefeSidebar({ activeTab, onTabChange, onLogout }) {
    const navigate = useNavigate();

    const items = [
        {
            id: "create-itinerary",
            label: "Create Itinerary",
            active: activeTab === "create-itinerary",
            onClick: () => onTabChange("create-itinerary"),
        },
        {
            id: "validate",
            label: "Validate Itineraries",
            active: activeTab === "validate",
            onClick: () => onTabChange("validate"),
        },
        {
            id: "authorize",
            label: "Authorize Guides",
            active: activeTab === "authorize",
            onClick: () => onTabChange("authorize"),
        },
        
        {
            id: "reports",
            label: "Reports",
            active: false,
            onClick: () => navigate("/reports"),
        },

        {
            id: "create-package",
            label: "Create Package",
            active: activeTab === "create-package",
            onClick: () => onTabChange("create-package"),
        },

        {
            id: "create-category",
            label: "Create Category",
            active: activeTab === "create-category",
            onClick: () => onTabChange("create-category"),
        },

        {
            id: "manage-groups",
            label: "Manage Groups",
            active: activeTab === "manage-groups",
            onClick: () => onTabChange("manage-groups"),
        },
        
    ];

    return (
        <DashboardSidebar
            title="Chief Operations"
            items={items}
            footer={
                <Button
                    texto="Logout"
                    onClick={onLogout}
                />
            }
        />
    );
}

export default JefeSidebar;