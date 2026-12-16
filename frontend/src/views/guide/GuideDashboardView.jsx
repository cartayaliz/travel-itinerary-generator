import { useEffect } from "react";
import { useLocation } from "react-router-dom";
import { cerrarSesion } from "../../services/sessionService";
import DashboardLayout from "../../components/dashboard/DashboardLayout";
import GuideSidebar from "../../components/dashboard/GuideSidebar";

import MyItinerariesTab from "../../components/guide/MyItinerariesTab";
import CreateActivityTab from "../../components/guide/CreateActivityTab";
import ProfileTab from "../../components/guide/ProfileTab";
import AssignTouristPackageForm from "../../components/guide/AssignTouristPackageForm";
import AssignItineraryTouristForm from "../../components/guide/AssignItineraryTouristForm";
import UnassignItineraryTouristForm from "../../components/guide/UnassignItineraryTouristForm";
import ManageGroupsTab from "../../components/groups/ManageGroupsTab";
import Alerts from "../../components/ui/Alerts";
import { useGuideItineraries } from "../../hooks/guide/useGuideItineraries";

import "../../styles/guide.css";

/**
 * Compone el panel principal del guía turístico.
 */
function GuideDashboard() {
  const location = useLocation();

  const activeTab = location.state?.tab || "My Itineraries";
  const guiaNombre = sessionStorage.getItem("nombre");

  const {
    itineraries,
    loading,
    saving,
    error,
    success,
    selectedItinerary,
    assignedStops,
    detailLoading,
    createItinerary,
    viewItineraryDetails,
    closeItineraryDetails,
    assignStopsToItinerary,
  } = useGuideItineraries();

  useEffect(() => {
    if (activeTab !== "My Itineraries" && selectedItinerary) {
      closeItineraryDetails();
    }
  }, [activeTab, selectedItinerary, closeItineraryDetails]);

  /**
   * Cierra la sesión del guía.
   */
  function handleLogout() {
    cerrarSesion();
  }

  return (
    <DashboardLayout
      sidebar={<GuideSidebar onLogout={handleLogout} />}
    >
      <header className="main-header">
        <h1>Guide Dashboard</h1>
        <p>Welcome back, {guiaNombre}</p>
      </header>

      <Alerts mensaje={error || success} />

      {activeTab === "My Itineraries" && (
        <MyItinerariesTab
          itineraries={itineraries}
          loading={loading}
          saving={saving}
          selectedItinerary={selectedItinerary}
          assignedStops={assignedStops}
          detailLoading={detailLoading}
          onCreateItinerary={createItinerary}
          onViewDetails={viewItineraryDetails}
          onCloseDetails={closeItineraryDetails}
          onAssignStops={assignStopsToItinerary}
        />
      )}

      {activeTab === "Create Activity" && <CreateActivityTab />}

      {activeTab === "Profile" && <ProfileTab />}

      {activeTab === "Assign Packages" && <AssignTouristPackageForm />}

      {activeTab === "Assign Tourists" && (
        <AssignItineraryTouristForm itineraries={itineraries} />
      )}

      {activeTab === "Unassign Tourists" && (
        <UnassignItineraryTouristForm itineraries={itineraries} />
      )}

      {activeTab === "Manage Groups" && <ManageGroupsTab />}
    </DashboardLayout>
  );
}

export default GuideDashboard;