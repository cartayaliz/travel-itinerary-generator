import { useState, useEffect, useMemo } from "react";
import BarGraph from "../charts/BarGraph";
import Alerts from "../ui/Alerts";
import ExportButton from "../ExportButton";
import { obtenerActividadesMasUsadas } from "../../services/reportesService";
import "./Reports.css";

/**
 * @typedef {Object} ActividadMasUsada
 * @property {string} nombreActividad - Nombre de la actividad turística.
 * @property {string} categoria - Categoría de la actividad.
 * @property {string} nivelEsfuerzo - Nivel de esfuerzo físico.
 * @property {number} cantidadUsos - Cantidad de veces utilizada en itinerarios aprobados.
 */

function obtenerClaseEsfuerzo(nivel) {
  const normalizado = String(nivel ?? "").trim().toLowerCase();
  if (normalizado === "high" || normalizado === "alto" ) {
    return "effort-high";
  }
  if (normalizado === "medium" || normalizado === "medio" ) {
    return "effort-medium";
  }
  return "effort-low";
}

function RF02() {
  /** @type {[ActividadMasUsada[], Function]} */
  const [data, setData] = useState([]);
  const [loading, setLoading] = useState(true);
  const [mensajeError, setMensajeError] = useState(null);

  useEffect(() => {
    let mounted = true;

    const cargarReporte = async () => {
      setLoading(true);
      setMensajeError(null);

      try {
        const resultado = await obtenerActividadesMasUsadas();
        if (mounted) {
          setData(Array.isArray(resultado) ? resultado : []);
        }
      } catch (err) {
        if (mounted) {
          setMensajeError(err.message || "Error loading most used activities report.");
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
  }, []);

  const chartData = useMemo(
    () =>
      data.map((item) => ({
        name: item.nombreActividad,
        total: item.cantidadUsos ?? 0,
      })),
    [data]
  );

  return (
    <div id="Reporte2">
      <div className="report-card">
        <div  className="section-header">
        <h2>RF-02: Most Used Activities</h2>
        <p style={{ color: "#666", marginBottom: "1rem" }}>
          Activities with the highest presence in approved itineraries, grouped by category and physical effort level.
        </p>
        <ExportButton
                elementId="Reporte2"
                fileName="Most-Used-Activities.pdf"
              />
        </div>

        {loading && <p>Loading most used activities report...</p>}
        <Alerts mensaje={mensajeError} />

        {!loading && !mensajeError && (
          <>
            <table
              className="reports-table"
              style={{ width: "100%", borderCollapse: "collapse", marginTop: "1rem", textAlign: "left" }}
            >
              <thead>
                <tr style={{ borderBottom: "2px solid #ddd" }}>
                  <th style={{ padding: "10px" }}>ID</th>
                  <th style={{ padding: "10px" }}>Activity</th>
                  <th style={{ padding: "10px" }}>Category</th>
                  <th style={{ padding: "10px" }}>Effort Level</th>
                  <th style={{ padding: "10px" }}>Uses in Approved Itineraries</th>
                </tr>
              </thead>
              <tbody>
                {data.length === 0 ? (
                  <tr>
                    <td colSpan="5" style={{ padding: "10px", textAlign: "center" }}>
                      No activity usage records found.
                    </td>
                  </tr>
                ) : (
                  data.map((row, index) => {
                    const badgeClass = obtenerClaseEsfuerzo(row.nivelEsfuerzo);

                    return (
                      <tr
                        key={`${row.nombreActividad}-${row.categoria}-${index}`}
                        style={{ borderBottom: "1px solid #eee" }}
                      >
                        <td style={{ padding: "10px" }}>{index + 1}</td>
                        <td style={{ padding: "10px" }}>{row.nombreActividad}</td>
                        <td style={{ padding: "10px" }}>{row.categoria || "—"}</td>
                        <td style={{ padding: "10px" }}>
                          <span className={`effort-badge ${badgeClass}`}>
                            {row.nivelEsfuerzo || "—"}
                          </span>
                        </td>
                        <td style={{ padding: "10px" }}>{row.cantidadUsos ?? 0}</td>
                      </tr>
                    );
                  })
                )}
              </tbody>
            </table>

            {chartData.length > 0 && (
              <div style={{ marginTop: "2rem", height: "350px" }}>
                <BarGraph data={chartData} title="Usage Count by Activity" />
              </div>
            )}
          </>
        )}
      </div>
    </div>
  );
}

export default RF02;