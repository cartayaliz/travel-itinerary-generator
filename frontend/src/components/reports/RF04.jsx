import { useState, useEffect, useMemo } from "react";
import BarGraph from "../charts/BarGraph";
import ExportButton from "../ExportButton";
import SortableTable from "./SortableTable";
import { obtenerSatisfaccionEsfuerzo } from "../../services/reportesService";
import "./Reports.css";

/**
 * @typedef {Object} ReporteSatisfaccionEsfuerzo
 * @property {string} nombreActividad
 * @property {string} nivelEsfuerzo
 * @property {number} promedioValoracion
 * @property {number} totalValoraciones
 */

function obtenerClaseEsfuerzo(nivel) {
  const normalizado = String(nivel ?? "").trim().toLowerCase();

  if (normalizado === "high" || normalizado === "alto" || normalizado === "alta") {
    return "effort-high";
  }

  if (normalizado === "medium" || normalizado === "medio" || normalizado === "media") {
    return "effort-medium";
  }

  return "effort-low";
}

function RF04() {
  /** @type {[ReporteSatisfaccionEsfuerzo[], Function]} */
  const [data, setData] = useState([]);

  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(null);

  useEffect(() => {
    let mounted = true;

    const cargarReporte = async () => {
      setLoading(true);
      setError(null);

      try {
        const resultado = await obtenerSatisfaccionEsfuerzo();

        if (mounted) {
          const actividades = Array.isArray(resultado) ? resultado : [];

          setData(
            actividades.map((row, index) => ({
              ...row,
              idReporte: index + 1,
            }))
          );
        }
      } catch (err) {
        if (mounted) {
          setError(err.message || "Error loading satisfaction and effort report.");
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

  // Datos para el gráfico
  const chartData = useMemo(
    () =>
      data.map((item) => ({
        name: item.nombreActividad,
        total: item.promedioValoracion ?? 0,
      })),
    [data]
  );

  // Columnas ordenables
  const columns = useMemo(
    () => [
      {
        key: "idReporte",
        label: "ID",
        type: "number",
      },
      {
        key: "nombreActividad",
        label: "Activity",
        type: "text",
        sortValue: (row) => row.nombreActividad || "",
      },
      {
        key: "nivelEsfuerzo",
        label: "Effort",
        type: "text",
        sortValue: (row) => row.nivelEsfuerzo || "",
        render: (row) => (
          <span className={`effort-badge ${obtenerClaseEsfuerzo(row.nivelEsfuerzo)}`}>
            {row.nivelEsfuerzo || "—"}
          </span>
        ),
      },
      {
        key: "promedioValoracion",
        label: "Rating",
        type: "number",
        render: (row) => `⭐ ${row.promedioValoracion ?? 0} / 5`,
      },
      {
        key: "totalValoraciones",
        label: "Total Reviews",
        type: "number",
      },
    ],
    []
  );

  return (
    <div id="Reporte4">
      <div className="report-card">
        <div className="section-header">
          <h2>RF-04: Satisfaction and Physical Effort</h2>

          <p style={{ color: "#666", marginBottom: "1rem" }}>
            Tourist ratings compared against the required physical effort.
          </p>

          <ExportButton
            elementId="Reporte4"
            fileName="Satisfaction-and-Physical-Effort.pdf"
          />
        </div>

        {loading && <p>Loading satisfaction and effort report...</p>}

        {error && <p style={{ color: "#b91c1c" }}>Error: {error}</p>}

        {!loading && !error && (
          <>
            <SortableTable
              columns={columns}
              data={data}
              rowKey={(row) => row.idReporte}
              emptyMessage="No satisfaction records found."
            />

            {chartData.length > 0 && (
              <div style={{ marginTop: "2rem", height: "300px" }}>
                <BarGraph
                  data={chartData}
                  title="Average Rating by Activity"
                />
              </div>
            )}
          </>
        )}
      </div>
    </div>
  );
}

export default RF04;
