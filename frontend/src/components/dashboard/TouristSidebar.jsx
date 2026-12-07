import DashboardSidebar from "./DashboardSidebar";

/**
 * Define las opciones de navegación disponibles para el turista.
 * Delega la representación del menú en DashboardSidebar.
 */
function TouristSidebar({ activeTab, onTabChange }) {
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
        />
    );
}

export default TouristSidebar;