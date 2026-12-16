import { useEffect, useState } from "react";
import { cerrarSesion } from "../../services/sessionService";
import { obtenerMisItinerarios, obtenerMiPerfil } from "../../services/turistaService";
import DashboardLayout from "../../components/dashboard/DashboardLayout";
import TouristSidebar from "../../components/dashboard/TouristSidebar";
import TouristItineraryTab from "../../components/tourist/TouristItineraryTab";
import TouristGroupTab from "../../components/tourist/TouristGroupTab";
import Review from "../../components/tourist/TouristReview";
import Request from "../../components/tourist/ModificationRequest";
import "../../styles/tourist.css";

/** Compone el panel del turista y carga el perfil que alimenta la pestaña de grupo. */
function TouristDashboard() {
  const [activeTab, setActiveTab] = useState("itinerary");
  const [itinerarios, setItinerarios] = useState([]);
  const [perfil, setPerfil] = useState(null);
  const [profileLoading, setProfileLoading] = useState(true);
  const [profileError, setProfileError] = useState("");
  const touristName = sessionStorage.getItem("nombre") || "Tourist";

  useEffect(() => {
    obtenerMisItinerarios()
      .then((data) => setItinerarios(Array.isArray(data) ? data : []))
      .catch(() => setItinerarios([]));
  }, []);

  useEffect(() => {
    let active = true;
    obtenerMiPerfil()
      .then((data) => { if (active) setPerfil(data); })
      .catch((error) => { if (active) setProfileError(error.message || "Could not load your profile."); })
      .finally(() => { if (active) setProfileLoading(false); });
    return () => { active = false; };
  }, []);

  const assigned = itinerarios.length > 0;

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
        <p>{assigned ? `My Trip: ${itinerarios[0].nombre}` : "You don't have an itinerary assigned yet"}</p>
        {!assigned && <p>You are not assigned to any guide yet</p>}
      </header>

      {activeTab === "itinerary" && <TouristItineraryTab />}
      {activeTab === "group" && (
        <TouristGroupTab profile={perfil} loading={profileLoading} error={profileError} />
      )}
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
