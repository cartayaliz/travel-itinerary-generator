
import { cerrarSesion } from "../../services/sessionService";
import { obtenerMisItinerarios, obtenerMiPerfil } from "../../services/turistaService";
import DashboardLayout from "../../components/dashboard/DashboardLayout";
import TouristSidebar from "../../components/dashboard/TouristSidebar";
import TouristItineraryTab from "../../components/tourist/TouristItineraryTab";
import Review from "../../components/tourist/TouristReview";
import Request from "../../components/tourist/ModificationRequest";
import { useEffect, useState } from "react";
import "../../styles/tourist.css";

/**
 * Compone el panel del turista y controla la sección visible.
 */
function TouristDashboard() {
  const [activeTab, setActiveTab] = useState("itinerary");

  const touristName = localStorage.getItem("nombre") || "Tourist";
  const [itinerarios, setItinerarios] = useState([]);
  const [perfil, setPerfil] = useState(null);

  useEffect(() => {
    obtenerMisItinerarios()
      .then((data) => setItinerarios(Array.isArray(data) ? data : []))
      .catch(() => setItinerarios([]));
  }, []);

  useEffect(() => {
    obtenerMiPerfil()
      .then((data) => setPerfil(data))
      .catch(() => setPerfil(null));
  }, []);

  const asignado = itinerarios.length > 0;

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
        <p>{asignado ? `My Trip: ${itinerarios[0].nombre}` : "You don't have an itinerary assigned yet"}</p>
        {perfil && (
          <p>
            {perfil.grupoNombre
              ? `Travel group: ${perfil.grupoNombre}`
              : "Travel group: none yet"}
          </p>
        )}
        {!asignado && <p>You are not assigned to any guide yet</p>}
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
