import { useState, useEffect, useMemo } from "react";
import BarGraph from "../charts/BarGraph";
import Alerts from "../ui/Alerts";
import ExportButton from "../ExportButton";
import { obtenerItinerariosAutomaticosPorPaquete } from "../../services/reportesService";
import "./Reports.css";

function formatearFecha(fecha) {
    if (!fecha) return "—";
    const parsed = new Date(fecha);
    return Number.isNaN(parsed.getTime())
        ? String(fecha)
        : parsed.toLocaleDateString();
    }

function formatearPorcentaje(valor) {
    if (valor === null || valor === undefined) return "—";
    return `${Math.round(Number(valor) * 100)}%`;
    }

function RF_01(){
   const [paqueteIdInput, setPaqueteIdInput] = useState("1");
    const [paqueteIdActivo, setPaqueteIdActivo] = useState("1");

    const [data, setData] = useState([]);
    const [loading, setLoading] = useState(true);
    const [mensajeError, setMensajeError] = useState(null);

    // Cada vez que cambia paqueteIdActivo, se consulta obtenerItinerariosAutomaticosPorPaquete y se actualiza la tabla
    useEffect(() => {
    let mounted = true;

    const cargarReporte = async () => {
      if (!paqueteIdActivo) {
        setData([]);
        setLoading(false);
        return;
      }

      setLoading(true);
      setMensajeError(null);

      try {
        const resultado = await obtenerItinerariosAutomaticosPorPaquete(paqueteIdActivo);
        if (mounted) {
          setData(Array.isArray(resultado) ? resultado : []);
        }
      } catch (err) {
        if (mounted) {
          setMensajeError(err.message || "Error loading automatic itineraries report.");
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
  }, [paqueteIdActivo]);

  // valida el ID ingresado antes de disparar la consulta, y adapta la respuesta al formato { name, total } de BarGraph
  const handleBuscar = (e) => {
    e.preventDefault();
    const limpio = String(paqueteIdInput).trim();
    if (!limpio) {
      setMensajeError("Please enter a valid Package ID.");
      return;
    }
    setPaqueteIdActivo(limpio);
  };

  const chartData = useMemo(
    () =>
      data.map((item) => ({
        name: item.nombreItinerario || `Itinerary #${item.itinerarioID}`,
        total: item.cantidadActividades ?? 0,
      })),
    [data]
  );


  return (
    <div id="Reporte1">
      <div className="report-card">
        <div className="section-header">
        <h2>RF-01: Generated Itineraries</h2>
        <p style={{ color: "#666", marginBottom: "1rem" }}>
          Automatically generated itineraries for a specific tour package, showing creator guide, creation date, and generation parameters.
        </p>
        <ExportButton
              elementId="Reporte1"
              fileName="Generated-Itineraries.pdf"
            />
        </div>
        <form
          onSubmit={handleBuscar}
          style={{ display: "flex", gap: "0.75rem", alignItems: "center", marginBottom: "1.25rem", flexWrap: "wrap" }}
        >
          <label htmlFor="paqueteIdInput" style={{ fontWeight: 600 }}>
            Package ID:
          </label>
          <input
            id="paqueteIdInput"
            type="number"
            min="1"
            value={paqueteIdInput}
            onChange={(e) => setPaqueteIdInput(e.target.value)}
            placeholder="e.g. 1"
            style={{ padding: "8px 12px", borderRadius: "6px", border: "1px solid #ccc", width: "120px" }}
          />
          <button type="submit" className="btn-primary">
            Search
          </button>
        </form>

        {loading && <p>Loading generated itineraries report...</p>}
        <Alerts mensaje={mensajeError} />

        {!loading && !mensajeError && (
          <table className="reports-table" style={{ width: "100%", borderCollapse: "collapse", textAlign: "left" }}>
            <thead>
              <tr style={{ borderBottom: "2px solid #ddd" }}>
                <th style={{ padding: "10px" }}>ID</th>
                <th style={{ padding: "10px" }}>Itinerary</th>
                <th style={{ padding: "10px" }}>Creator Guide</th>
                <th style={{ padding: "10px" }}>Creation Date</th>
                <th style={{ padding: "10px" }}>Activities</th>
                <th style={{ padding: "10px" }}>Parameters</th>
              </tr>
            </thead>
            <tbody>
              {data.length === 0 ? (
                <tr>
                  <td colSpan="6" style={{ padding: "10px", textAlign: "center" }}>
                    No automatic itineraries found for package #{paqueteIdActivo}.
                  </td>
                </tr>
              ) : (
                data.map((row) => (
                  <tr key={row.itinerarioID} style={{ borderBottom: "1px solid #eee" }}>
                    <td style={{ padding: "10px" }}>{row.itinerarioID}</td>
                    <td style={{ padding: "10px" }}>{row.nombreItinerario}</td>
                    <td style={{ padding: "10px" }}>{row.nombreCreador || "—"}</td>
                    <td style={{ padding: "10px" }}>{formatearFecha(row.fechaCreacion)}</td>
                    <td style={{ padding: "10px" }}>{row.cantidadActividades ?? "—"}</td>
                    <td style={{ padding: "10px", fontSize: "0.9rem" }}>
                      Visits: {formatearPorcentaje(row.proporcionVisitas)} ·{" "}
                      Excursions: {formatearPorcentaje(row.proporcionExcursiones)} ·{" "}
                      Workshops: {formatearPorcentaje(row.proporcionTalleres)} ·{" "}
                      Category Coverage: {row.coberturaCategorias ?? "—"}
                    </td>
                  </tr>
                ))
              )}
            </tbody>
          </table>
        )}
      </div>

      {!loading && !mensajeError && chartData.length > 0 && (
        <div className="report-card" style={{ marginTop: "2rem", height: "350px" }}>
          <BarGraph
            data={chartData}
            title={`Activities per Generated Itinerary (Package #${paqueteIdActivo})`}
          />
        </div>
      )}
    </div>
  );
}

export default RF_01;