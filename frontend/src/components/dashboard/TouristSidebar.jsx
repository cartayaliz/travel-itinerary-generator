
import DashboardSidebar from "./DashboardSidebar";
import Button from "../ui/Button";

/**
 * Define la navegación y el cierre de sesión del turista.
 */
function TouristSidebar({ activeTab, onTabChange, onLogout }) {
    const items = [
        {
            id: "itinerary",
            label: "My Itinerary",
            active: activeTab === "itinerary",
            onClick: () => onTabChange("itinerary"),
        },
        {
            id: "reviews",
            label: "My Reviews",
            active: activeTab === "reviews",
            onClick: () => onTabChange("reviews"),
        },
        {
            id: "requests",
            label: "Requests",
            active: activeTab === "requests",
            onClick: () => onTabChange("requests"),
        },
    ];

    return (
        <DashboardSidebar
            title="Tourist Menu"
            items={items}
            footer={
                <Button texto="Logout" onClick={onLogout} />
            }
        />
    );
}

export default TouristSidebar;
