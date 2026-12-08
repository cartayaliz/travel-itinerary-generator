import { useState } from "react";
import TouristItineraryTab from "../components/TouristItineraryTab";
import Review from "../components/Review";
import Request from "../components/Request";
import TouristSidebar from "../components/TouristSidebar";
import "./TuristDashboard.css";

function TuristDashboard() {
  const [activeTab, setActiveTab] = useState("itinerary");
  const [itinerarios, setItinerarios] = useState([]);

  useEffect(() => {
    obtenerMisItinerarios()
      .then((data) => setItinerarios(Array.isArray(data) ? data : []))
      .catch(() => setItinerarios([]));
  }, []);

  const asignado = itinerarios.length > 0;
  return (
    <div className="turist-layout">
     <TouristSidebar activeTab={activeTab} setActiveTab={setActiveTab} />
    
      <main className="main-content">
        <header className="main-header">
        <h1>{asignado ? `My Trip: ${itinerarios[0].nombre}` : "You don't have an itinerary assigned yet"}</h1>
        <p>{asignado ? `Assigned Guide ID: ${itinerarios[0].guiaID}` : "You are not assigned to any guide yet"}</p>
        </header>
        
        {activeTab === "itinerary" && < TouristItineraryTab /> }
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

      </main>
    </div>
  );
}

export default TuristDashboard;