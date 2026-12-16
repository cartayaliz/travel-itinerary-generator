
import { useNavigate, useParams } from "react-router-dom";
import { cerrarSesion } from "../../services/sessionService";
import DashboardLayout from "../../components/dashboard/DashboardLayout";
import GuideSidebar from "../../components/dashboard/GuideSidebar";
import Button from "../../components/ui/Button";
import Alerts from "../../components/ui/Alerts";

import { useGuideItineraryDetail } from "../../hooks/guide/useGuideItineraryDetail";

import "../../styles/guide.css";

/**
 * Formatea una fecha para mostrarla en la pantalla.
 */
function formatDate(date) {
  if (!date) return "—";

  const parsedDate = new Date(date);

  return Number.isNaN(parsedDate.getTime())
    ? "—"
    : parsedDate.toLocaleDateString();
}

/**
 * Formatea una hora recibida desde el backend.
 */
function formatTime(time) {
  return time ? String(time).slice(0, 5) : "—";
}

/**
 * Obtiene el horario correspondiente a una parada.
 */
function getStopSchedule(stop) {
  if (stop.horaInicio) {
    return `Start: ${formatTime(stop.horaInicio)}`;
  }

  if (stop.horarioApertura || stop.horarioCierre) {
    return `Hours: ${formatTime(stop.horarioApertura)} - ${formatTime(stop.horarioCierre)}`;
  }

  return "Schedule not available";
}

/**
 * Presenta los detalles reales de un itinerario y sus paradas.
 */
function ItineraryDetail() {
  const { id } = useParams();
  const navigate = useNavigate();

  const {
    itinerary,
    stops,
    loading,
    error,
  } = useGuideItineraryDetail(id);

  const guideName = itinerary?.nombreGuia
    || `Guide #${itinerary?.guiaID}`;
  function handleLogout() {
    cerrarSesion();
  }

  /**
 * Determinamos si el itinerario requiere ajustes
 */
  const requiereAjustes = itinerary?.estado === "RequiereAjustes" || itinerary?.status === "RequiereAjustes";

  return (
    <DashboardLayout sidebar={<GuideSidebar onLogout={handleLogout}/>}>
      <header className="main-header">
        <h1>{itinerary?.nombre || "Itinerary Details"}</h1>

        {itinerary && (
          <>
            <p>Guide: {guideName}</p>
            <p>Created: {formatDate(itinerary.fechaCreacion)}</p>
                            <p>
                  <strong>Status: </strong>
                  <span className={`status ${
                    itinerary.estado === 'Aprobado' ? 'approved' : 
                    requiereAjustes ? 'pending' : 
                    itinerary.estado === 'Rechazado' ? 'rejected' : ''
                  }`}>
                    {itinerary.estado || itinerary.status || "EnRevision"}
                  </span>
            </p>      
          </>
        )}

        <Button
          texto="← Back"
          onClick={() => navigate(-1)}
        />
      </header>

      {requiereAjustes && itinerary?.observaciones && (
        <div style={{ marginBottom: "2rem", marginTop: "1rem" }}>
          <Alerts 
            mensaje={`El Jefe de Operaciones ha solicitado cambios: "${itinerary.observaciones}"`} 
            tipo="error" 
          />
        </div>
      )}

      <section className="guide-section">
        <h2>Itinerary Activities</h2>

        {loading ? (
          <p>Loading itinerary details...</p>
        ) : error ? (
          <>
            <Alerts mensaje={error} />

            <Button
              texto="Back to Dashboard"
              onClick={() => navigate("/guia/dashboard")}
            />
          </>
        ) : (
          <>
            <p>
              Total activities:{" "}
              {itinerary.cantidadActividades ?? 0}
            </p>

            {stops.length === 0 ? (
              <p>This itinerary has no assigned stops yet.</p>
            ) : (
              <div className="itinerary-list">
                {stops.map((stop, index) => (
                  <article
                    key={stop.paradaID}
                    className="itinerary-card"
                  >
                    <div className="itinerary-info">
                      <span>Stop {index + 1}</span>

                      <h3>{stop.nombre}</h3>

                      <p>{getStopSchedule(stop)}</p>

                      {stop.tipoActividad && (
                        <small>
                          Type: {stop.tipoActividad}
                        </small>
                      )}

                      {stop.nivelEsfuerzo && (
                        <small>
                          {" · "}
                          Effort: {stop.nivelEsfuerzo}
                        </small>
                      )}
                    </div>
                  </article>
                ))}
              </div>
            )}
          </>
        )}
      </section>
    </DashboardLayout>
  );
}

export default ItineraryDetail;
