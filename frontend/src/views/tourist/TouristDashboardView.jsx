
import { useState } from "react";

import { cerrarSesion } from "../../services/sessionService";

import DashboardLayout from "../../components/dashboard/DashboardLayout";
import TouristSidebar from "../../components/dashboard/TouristSidebar";
import TouristItineraryTab from "../../components/tourist/TouristItineraryTab";
import Review from "../../components/tourist/TouristReview";
import Request from "../../components/tourist/ModificationRequest";

import "../../styles/tourist.css";

/**
 * Compone el panel del turista y controla la sección visible.
 */
function TouristDashboard() {
  const [activeTab, setActiveTab] = useState("itinerary");
  const touristName = localStorage.getItem("nombre") || "Tourist";

  return (
    <DashboardLayout
      sidebar={
        <TouristSidebar
          activeTab={activeTab}
          onTabChange={setActiveTab}
          onLogout={cerrarSesion}
        />
      }
    >
      <header className="main-header">
        <h1>Tourist Dashboard</h1>
        <p>Welcome back, {touristName}</p>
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
