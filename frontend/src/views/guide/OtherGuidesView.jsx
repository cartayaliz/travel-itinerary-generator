import { useState, useEffect } from "react";
import { useNavigate } from "react-router-dom";

import DashboardLayout from "../../components/dashboard/DashboardLayout";
import GuideSidebar from "../../components/dashboard/GuideSidebar";
import ExportButton from "../../components/ExportButton";

import { obtenerMisItinerarios } from "../../services/itineraryService";

import "./GuideDashboard.css";

/**
 * Muestra los itinerarios creados por otros guías.
 * Permite consultar sus detalles y exportar el listado.
 */
function OtherGuidesView() {
  const navigate = useNavigate();

  const [itineraries, setItineraries] = useState([]);
  const [loading, setLoading] = useState(true);
  const [mensajeError, setMensajeError] = useState("");

  const obtenerNombreGuia = (itinerario) => {
    const nombre = itinerario?.nombreGuia?.trim();

    if (nombre) return nombre;

    const guiaId = itinerario?.guiaID ?? itinerario?.GuiaID;

    return guiaId != null ? `Guide #${guiaId}` : "Unknown Guide";
  };

  useEffect(() => {
    const cargarOtrosItinerarios = async () => {
      try {
        const data = await obtenerMisItinerarios();

        const rawGuiaId = localStorage.getItem("usuarioID");
        const guiaActualId = Number(rawGuiaId);

        const filtrados = Array.isArray(data)
          ? data.filter((it) =>
            rawGuiaId && !Number.isNaN(guiaActualId) && guiaActualId > 0
              ? Number(it.guiaID) !== guiaActualId
              : true
          )
          : [];

        setItineraries(filtrados);
      } catch (err) {
        console.error(err);
        setMensajeError("Error al cargar los itinerarios de otros guías");
      } finally {
        setLoading(false);
      }
    };

    cargarOtrosItinerarios();
  }, []);

  return (
    <DashboardLayout sidebar={<GuideSidebar />}>
      <div id="itineraries-list">
        <header
          className="main-header"
          style={{
            display: "flex",
            justifyContent: "space-between",
            alignItems: "flex-start",
          }}
        >
          <div style={{ flex: 1 }}>
            <h1>Other Guides' Itineraries</h1>
          </div>

          <div>
            <ExportButton
              elementId="itineraries-list"
              fileName="Other-guides-itineraries.pdf"
            />
          </div>
        </header>

        <div className="itinerary-list">
          {loading ? (
            <p>Cargando itinerarios...</p>
          ) : mensajeError ? (
            <p>{mensajeError}</p>
          ) : itineraries.length === 0 ? (
            <p>No itineraries from other guides found.</p>
          ) : (
            itineraries.map((it) => (
              <div
                key={it.itinerarioID}
                className="itinerary-card"
                onClick={() =>
                  navigate(`/guia/itinerary/${it.itinerarioID}`, {
                    state: { newItinerary: it },
                  })
                }
                style={{ cursor: "pointer" }}
              >
                <div className="itinerary-info">
                  <h3>{it.nombre}</h3>

                  <p className="text-sm text-gray-600">
                    Guide: <strong>{obtenerNombreGuia(it)}</strong> — Activities:{" "}
                    {it.cantidadActividades ?? 0}
                  </p>
                </div>

                <div className="itinerary-status">
                  <span className="status pending">In Review</span>
                </div>
              </div>
            ))
          )}
        </div>
      </div>
    </DashboardLayout>
  );
}

export default OtherGuidesView;