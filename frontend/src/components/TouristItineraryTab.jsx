import { useEffect, useState } from "react";
import ExportButton from "./ExportButton";
import { obtenerMisItinerarios, obtenerMisVisitas, esVisitaCompletada } from "../services/turistaService";
function TouristItineraryTab() {
  const [itinerarios, setItinerarios] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(null);
  const CLASE_ESFUERZO = { Bajo: "low", Medio: "mid", Alto: "high" };
  const TEXTO_ESFUERZO = { Bajo: "Low", Medio: "Medium", Alto: "High" };
  const hora = (t) => (t ? t.slice(0, 5) : "");
  const [visitas, setVisitas] = useState([]);
  useEffect(() => {
    const cargar = async () => {
      try {
        const [misItinerarios, misVisitas] = await Promise.all([
          obtenerMisItinerarios(),
          obtenerMisVisitas(),
        ]);
        setItinerarios(Array.isArray(misItinerarios) ? misItinerarios : []);
        setVisitas(Array.isArray(misVisitas) ? misVisitas : []);
      } catch (err) {
        setError(err.message);
      } finally {
        setLoading(false);
      }
    };
    cargar();
  }, []);

  const estadoVisita = (itinerarioID, paradaID) => {
    const v = visitas.find((x) => x.itinerarioID === itinerarioID && x.paradaID === paradaID);
    if (!v) return null;
    return esVisitaCompletada(v) ? "Completed" : "Abandoned";
  };

  return (
    <section className="itinerary-section" id="itinerario-pdf">
    <h2>
      Today's Activities{" "}
      {itinerarios.length > 0 && <ExportButton elementId="itinerario-pdf" fileName="my-itinerary.pdf" />}
    </h2>
      {loading && <p>Loading your itinerary...</p>}
      {error && <p className="error">{error}</p>}
      {!loading && !error && itinerarios.length === 0 && <p>You have no itineraries assigned yet.</p>}
      {!loading && !error && itinerarios.map((it) => (
        <div key={it.itinerarioID}>
          <h3>{it.nombre} <small>({new Date(it.fechaCreacion).toLocaleDateString()})</small></h3>
          <div className="list-activities">
            {it.paradas.length === 0 ? (
              <p>This itinerary has no stops yet.</p>
            ) : (
              it.paradas.map(({ orden, parada }) => {
                const esActividad = parada.nivelEsfuerzo != null;
                const estado = estadoVisita(it.itinerarioID, parada.paradaID);
                return (
                  <div className="activity-card" key={orden}>
                    <div className="hour">
                      {esActividad
                        ? hora(parada.horaInicio)
                        : parada.horarioApertura
                          ? `${hora(parada.horarioApertura)}–${hora(parada.horarioCierre)}`
                          : `#${orden}`}
                    </div>
                    <div className="details">
                      <h3>{parada.nombre}</h3>
                      {esActividad && (
                        <span className={`effort ${CLASE_ESFUERZO[parada.nivelEsfuerzo] ?? "low"}`}>
                          Effort: {TEXTO_ESFUERZO[parada.nivelEsfuerzo] ?? parada.nivelEsfuerzo}
                        </span>
                      )}
                      {estado && <small style={{ marginLeft: "0.5rem" }}>{estado}</small>}
                    </div>
                  </div>
                );
              })
            )}
          </div>
        </div>
      ))}
    </section >

  );
}
export default TouristItineraryTab;