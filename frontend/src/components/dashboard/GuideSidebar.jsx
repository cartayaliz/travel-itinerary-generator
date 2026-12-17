
import { useState } from "react";
import { useNavigate, useLocation } from "react-router-dom";
import DashboardSidebar from "./DashboardSidebar";
import Button from "../ui/Button";
import ModificationRequestsPanel from "../guide/ModificationRequestsPanel";
import ItineraryStopsPanel from "../guide/ItineraryStopsPanel";

/**
 * Define la navegación y el cierre de sesión del guía.
 */
function GuideSidebar({ onLogout }) {
  const navigate = useNavigate();
  const location = useLocation();
  const [showModificationRequests, setShowModificationRequests] = useState(false);
  const [showItineraryStops, setShowItineraryStops] = useState(false);

  const isDashboard = location.pathname === "/guia/dashboard";
  const currentTab = location.state?.tab || "My Itineraries";

  const isOtherGuidesSection =
    location.pathname === "/guia/other-guides" ||
    location.pathname.startsWith("/guia/itinerary/");

  const items = [
    {
      id: "my-itineraries",
      label: "My Itineraries",
      active: isDashboard && currentTab === "My Itineraries",
      onClick: () => navigate("/guia/dashboard", {
        state: { tab: "My Itineraries" },
      }),
    },
    {
      id: "create-activity",
      label: "Create Activity",
      active: isDashboard && currentTab === "Create Activity",
      onClick: () => navigate("/guia/dashboard", {
        state: { tab: "Create Activity" },
      }),
    },
    {
      id: "assign-packages",
      label: "Assign Packages",
      active: isDashboard && currentTab === "Assign Packages",
      onClick: () => navigate("/guia/dashboard", {
        state: { tab: "Assign Packages" },
      }),
    },
    {
      id: "assign-tourists",
      label: "Assign Tourists",
      active: isDashboard && currentTab === "Assign Tourists",
      onClick: () => navigate("/guia/dashboard", {
        state: { tab: "Assign Tourists" },
      }),
    },
    {
      id: "unassign-tourists",
      label: "Unassign Tourists",
      active: isDashboard && currentTab === "Unassign Tourists",
      onClick: () => navigate("/guia/dashboard", {
        state: { tab: "Unassign Tourists" },
      }),
    },
    {
      id: "manage-groups",
      label: "Manage Groups",
      active: isDashboard && currentTab === "Manage Groups",
      onClick: () => navigate("/guia/dashboard", {
        state: { tab: "Manage Groups" },
      }),
    },
    {
      id: "profile",
      label: "Profile",
      active: isDashboard && currentTab === "Profile",
      onClick: () => navigate("/guia/dashboard", {
        state: { tab: "Profile" },
      }),
    },
    {
      id: "modification-requests",
      label: "Modification Requests",
      active: showModificationRequests,
      onClick: () => setShowModificationRequests((current) => !current),
    },
    {
      id: "itinerary-stops",
      label: "Itinerary Stops",
      active: showItineraryStops,
      onClick: () => setShowItineraryStops((current) => !current),
    },
    {
      id: "other-guides",
      label: "Other Guides' Itineraries",
      active: isOtherGuidesSection,
      onClick: () => navigate("/guia/other-guides"),
    },
  ];

  return (
    <>
      <DashboardSidebar
        title="Guide Menu"
        items={items}
        footer={
          <Button texto="Logout" onClick={onLogout} />
        }
      />

      {showModificationRequests && (
        <ModificationRequestsPanel
          onClose={() => setShowModificationRequests(false)}
        />
      )}

      {showItineraryStops && (
        <ItineraryStopsPanel onClose={() => setShowItineraryStops(false)} />
      )}
    </>
  );
}

export default GuideSidebar;
