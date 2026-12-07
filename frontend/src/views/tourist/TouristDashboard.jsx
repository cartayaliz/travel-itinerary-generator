
import { useState } from "react";
import { cerrarSesion } from "../../services/sessionService";
import DashboardLayout from "../../components/dashboard/DashboardLayout";
import TouristSidebar from "../../components/dashboard/TouristSidebar";
import TouristItineraryTab from "../../components/tourist/TouristItineraryTab";
import Review from "../../components/Review";
import Request from "../../components/Request";
import "./TouristDashboard.css";

/**
 * Compone el panel del turista y controla la sección visible.
 */
function TouristDashboard() {
  const [activeTab, setActiveTab] = useState("itinerary");
  /**
  * Cierra la sesión del turista.
  */
  function handleLogout() {
    cerrarSesion();
  }

  return (
    <DashboardLayout
      sidebar={
        <TouristSidebar
          activeTab={activeTab}
          onTabChange={setActiveTab}
          onLogout={handleLogout}
        />
      }
    >
      <header className="main-header">
        <h1>My Trip: Havana Colonial</h1>
        <p>Assigned Guide: René Díaz</p>
      </header>

      {activeTab === "itinerary" && <TouristItineraryTab />}

      {activeTab === "reviews" && (
        <section>
          <h2>Rate your experience</h2>
          <Review onCancel={() => setActiveTab("itinerary")} />
        </section>
      )}

      {activeTab === "requests" && (
        <section>
          <h2>Request a modification</h2>
          <Request onCancel={() => setActiveTab("itinerary")} />
        </section>
      )}
    </DashboardLayout>
  );
}

export default TouristDashboard;
