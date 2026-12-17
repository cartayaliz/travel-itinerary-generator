
import Alerts from "../ui/Alerts";
import ExportButton from "../../components/ExportButton"
import { useTouristItinerary } from "../../hooks/tourist/useTouristItinerary";

const EFFORT_CLASSES = {
  Bajo: "low",
  Medio: "mid",
  Alto: "high",
};

const EFFORT_LABELS = {
  Bajo: "Low",
  Medio: "Medium",
  Alto: "High",
};

/**
 * Formatea una hora para mostrarla sin los segundos.
 */
function formatTime(time) {
  return time ? time.slice(0, 5) : "";
}

/**
 * Presenta los itinerarios y las actividades asignadas al turista.
 */
function TouristItineraryTab() {
  const { itineraries, loading, error, getVisitStatus } =
    useTouristItinerary();

  if (loading) return <p>Loading your itinerary...</p>;

  return (
    <section className="itinerary-section" id="itinerario-pdf">
      <h2>
        Today's Activities{" "}
        {itineraries.length > 0 && (
          <ExportButton elementId="itinerario-pdf" fileName="my-itinerary.pdf" />
        )}
      </h2>
      <Alerts mensaje={error} />

      {!error && itineraries.length === 0 && (
        <p>You have no itineraries assigned yet.</p>
      )}

      {!error && itineraries.map((itinerary) => (
        <div key={itinerary.itinerarioID}>
          <h3>
            {itinerary.nombre}{" "}
            <small>
              ({itinerary.fechaCreacion
                ? new Date(itinerary.fechaCreacion).toLocaleDateString()
                : "—"})
            </small>
          </h3>

          <div className="list-activities">
            {!itinerary.paradas?.length ? (
              <p>This itinerary has no stops yet.</p>
            ) : itinerary.paradas.map(({ orden, parada }) => {
              if (!parada) return null;

              const isActivity = parada.nivelEsfuerzo != null;
              const status = getVisitStatus(
                itinerary.itinerarioID,
                parada.paradaID
              );

              const schedule = isActivity
                ? formatTime(parada.horaInicio)
                : parada.horarioApertura
                  ? `${formatTime(parada.horarioApertura)}–${formatTime(parada.horarioCierre)}`
                  : `#${orden}`;

              return (
                <div className="activity-card" key={orden}>
                  <div className="hour">{schedule}</div>

                  <div className="details">
                    <h3>{parada.nombre}</h3>

                    {isActivity && (
                      <span className={`effort ${EFFORT_CLASSES[parada.nivelEsfuerzo] ?? "low"}`}>
                        Effort: {EFFORT_LABELS[parada.nivelEsfuerzo] ?? parada.nivelEsfuerzo}
                      </span>
                    )}

                    {status && (
                      <small style={{ marginLeft: "0.5rem" }}>
                        {status}
                      </small>
                    )}
                  </div>
                </div>
              );
            })}
          </div>
        </div>
      ))}
    </section>
  );
}

export default TouristItineraryTab;
