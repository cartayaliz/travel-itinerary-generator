import { useEffect, useState } from "react";
import { obtenerMisItinerarios } from "../services/turistaService";

function TouristItineraryTab() {
  const [itinerarios, setItinerarios] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(null);

  useEffect(() => {
    const cargar = async () => {
      try {
        const data = await obtenerMisItinerarios();
        setItinerarios(Array.isArray(data) ? data : []);
      } catch (err) {
        setError(err.message);
      } finally {
        setLoading(false);
      }
    };
    cargar();
  }, []);
  //por ahora esto va a klistar itinerario, faltan paradas
  return (
    <section className="itinerary-section">
      <h2>Today's Activities</h2>
      {loading && <p>Loading itineraries...</p>}
      {error && <p style={{ color: "#b91c1c" }}>Error: {error}</p>}

      {!loading && !error && (
        <div className="list-activities">
          {itinerarios.length === 0 ? (
            <p>You have no itineraries assigned yet.</p>
          ) : (
            itinerarios.map((it) => (
              <div className="activity-card" key={it.itinerarioID}>
                <div className="hour">{new Date(it.fechaCreacion).toLocaleDateString()}</div>
                <div className="details">
                  <h3>{it.nombre}</h3>
                </div>
              </div>
            ))
          )}
        </div>
      )}
    </section >

  );
}
export default TouristItineraryTab;