import { useState, useEffect, useMemo } from "react";
import BarGraph from "../charts/BarGraph";
import Alerts from "../ui/Alerts";
import ExportButton from "../ExportButton";
import { obtenerItinerariosValidadosPorJefe } from "../../services/reportesService";
import "./Reports.css";

/**
 * @typedef {Object} ItinerarioValidadoJefe
 * @property {number} itinerarioID - Identificador del itinerario.
 * @property {string} nombreItinerario - Nombre del itinerario.
 * @property {string} fechaCreacion - Fecha de creación del itinerario.
 * @property {string} fechaValidacion - Fecha de validación por el Jefe de Operaciones.
 * @property {string} observaciones - Observaciones o revisiones emitidas.
 * @property {string} estadoValidacion - Estado de validación del itinerario.
 */

function formatearFecha(fecha) {
  if (!fecha) return "—";
  const parsed = new Date(fecha);
  return Number.isNaN(parsed.getTime())
    ? String(fecha)
    : parsed.toLocaleDateString();
}

function obtenerClaseEstado(estado) {
  const normalizado = String(estado ?? "").trim().toLowerCase();
  if (
    normalizado.includes("approved")
  ) {
    return "approved";
  }
  return "pending";
}

function RF03()
{
    const [jefeIdInput, setJefeIdInput] = useState("1");
  const [jefeIdActivo, setJefeIdActivo] = useState("1");

  /** @type {[ItinerarioValidadoJefe[], Function]} */
  const [data, setData] = useState([]);
  const [loading, setLoading] = useState(true);
  const [mensajeError, setMensajeError] = useState(null);

  useEffect(() => {
    let mounted = true;

    const cargarReporte = async () => {
      if (!jefeIdActivo) {
        setData([]);
        setLoading(false);
        return;
      }

      setLoading(true);
      setMensajeError(null);

      try {
        const resultado = await obtenerItinerariosValidadosPorJefe(jefeIdActivo);
        if (mounted) {
          setData(Array.isArray(resultado) ? resultado : []);
        }
      } catch (err) {
        if (mounted) {
          setMensajeError(err.message || "Error loading validation audit report.");
        }
      } finally {
        if (mounted) {
          setLoading(false);
        }
      }
    };

    cargarReporte();
    return () => {
      mounted = false;
    };
  }, [jefeIdActivo]);

  const handleBuscar = (e) => {
    e.preventDefault();
    const limpio = String(jefeIdInput).trim();
    if (!limpio) {
      setMensajeError("Please enter a valid Operations Chief ID.");
      return;
    }
    setJefeIdActivo(limpio);
  };

  // Agrupa cuántos itinerarios aparecen por estado de validación para el gráfico
  const chartData = useMemo(() => {
    const conteoPorEstado = data.reduce((acc, item) => {
      const estado = item.estadoValidacion || "Unspecified";
      acc[estado] = (acc[estado] || 0) + 1;
      return acc;
    }, {});

    return Object.entries(conteoPorEstado).map(([name, total]) => ({
      name,
      total,
    }));
  }, [data]);

return(
  <div id="Reporte3">
    <div className="report-card">
      <div className="section-header">
        <h2>RF-03: Validation Audit </h2>
        <p style={{ color: "#666", marginBottom: "1rem" }}>
          Reviews and observations issued by the Operations Manager on itineraries and visits.
        </p>

        <ExportButton
                elementId="Reporte3"
                fileName="Validation-Audit.pdf"
              />

      </div>
      <form
        onSubmit={handleBuscar}
        style={{
          display: "flex",
          gap: "0.75rem",
          alignItems: "center",
          marginBottom: "1.25rem",
          flexWrap: "wrap",
        }}
      >
        <label htmlFor="jefeIdInput" style={{ fontWeight: 600 }}>
          Operations Manager ID:
        </label>
        <input
          id="jefeIdInput"
          type="number"
          min="1"
          value={jefeIdInput}
          onChange={(e) => setJefeIdInput(e.target.value)}
          placeholder="e.g. 1"
          style={{
            padding: "8px 12px",
            borderRadius: "6px",
            border: "1px solid #ccc",
            width: "120px",
          }}
        />
        <button type="submit" className="btn-primary">
          Search
        </button>
      </form>
      {loading && <p>Loading validation audit report...</p>}
      <Alerts mensaje={mensajeError} />
      {!loading && !mensajeError && (
      <>
      <table className="reports-table" style={{ width: "100%", borderCollapse: "collapse", textAlign: "left" }}>
        <thead>
          <tr style={{ borderBottom: "2px solid #ddd" }}>
            <th style={{ padding: "10px" }}>ID</th>
            <th style={{ padding: "10px" }}>Itinerary</th>
            <th style={{ padding: "10px" }}>Created</th>
            <th style={{ padding: "10px" }}>Validated</th>
            <th style={{ padding: "10px" }}>Observations</th>
            <th style={{ padding: "10px" }}>Status</th>
          </tr>
        </thead>
        <tbody>
          {data.length === 0 ? (
                <tr>
                  <td colSpan="6" style={{ padding: "10px", textAlign: "center" }}>
                    No validation records found for Operations Manager #{jefeIdActivo}.
                  </td>
                </tr>
              ) : (
                data.map((row) => {
                  const statusClass = obtenerClaseEstado(row.estadoValidacion);

                  return (
                    <tr
                      key={row.itinerarioID}
                      style={{ borderBottom: "1px solid #eee" }}
                    >
                      <td style={{ padding: "10px" }}>{row.itinerarioID}</td>
                      <td style={{ padding: "10px" }}>
                        {row.nombreItinerario || `Itinerary #${row.itinerarioID}`}
                      </td>
                      <td style={{ padding: "10px" }}>
                        {formatearFecha(row.fechaCreacion)}
                      </td>
                      <td style={{ padding: "10px" }}>
                        {formatearFecha(row.fechaValidacion)}
                      </td>
                      <td style={{ padding: "10px" }}>
                        {row.observaciones || "—"}
                      </td>
                      <td style={{ padding: "10px" }}>
                        <span className={`status ${statusClass}`}>
                          {row.estadoValidacion || "Pending"}
                        </span>
                      </td>
                    </tr>
                  );
                })
              )}
        </tbody>
      </table>
      {chartData.length > 0 && (
            <div style={{ marginTop: "2rem", height: "350px" }}>
              <BarGraph
                data={chartData}
                title={`Itineraries by Validation Status (Operations Manager #${jefeIdActivo})`}
              />
            </div>
          )}
        </>
      )}
    </div>
  </div>
    );
}
export default RF03;