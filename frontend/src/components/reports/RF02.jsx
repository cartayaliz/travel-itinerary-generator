import { useState, useEffect, useMemo } from "react";
import BarGraph from "../charts/BarGraph";
import Alerts from "../ui/Alerts";
import ExportButton from "../ExportButton";
import SortableTable from "./SortableTable";
import { obtenerActividadesMasUsadas } from "../../services/reportesService";
import "./Reports.css";

/**
 * @typedef {Object} ActividadMasUsada
 * @property {string} nombreActividad
 * @property {string} categoria
 * @property {string} nivelEsfuerzo
 * @property {number} cantidadUsos
 */

function obtenerClaseEsfuerzo(nivel) {
  const normalizado = String(nivel ?? "").trim().toLowerCase();

  if (normalizado === "high" || normalizado === "alto") {
    return "effort-high";
  }

  if (normalizado === "medium" || normalizado === "medio") {
    return "effort-medium";
  }

  return "effort-low";
}

function RF02() {
  /** @type {[ActividadMasUsada[], Function]} */
  const [data, setData] = useState([]);
  const [loading, setLoading] = useState(true);
  const [mensajeError, setMensajeError] = useState(null);

  // Cargar actividades más utilizadas
  useEffect(() => {
    let mounted = true;

    const cargarReporte = async () => {
      setLoading(true);
      setMensajeError(null);

      try {
        const resultado = await obtenerActividadesMasUsadas();

        if (mounted) {
          const actividades = Array.isArray(resultado) ? resultado : [];

          setData(
            actividades.map((row, index) => ({
              ...row,
              idReporte: index + 1,
              cantidadUsos: row.cantidadUsos ?? 0,
            }))
          );
        }
      } catch (err) {
        if (mounted) {
          setMensajeError(
            err.message || "Error loading most used activities report."
          );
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
        total: item.cantidadUsos ?? 0,
      })),
    [data]
  );

  // Configuración de las columnas ordenables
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
      },
      {
        key: "categoria",
        label: "Category",
        type: "text",
        sortValue: (row) => row.categoria || "",
      },
      {
        key: "nivelEsfuerzo",
        label: "Effort Level",
        type: "text",
        sortValue: (row) => row.nivelEsfuerzo || "",
        render: (row) => (
          <span
            className={`effort-badge ${obtenerClaseEsfuerzo(
              row.nivelEsfuerzo
            )}`}
          >
            {row.nivelEsfuerzo || "—"}
          </span>
        ),
      },
      {
        key: "cantidadUsos",
        label: "Uses in Approved Itineraries",
        type: "number",
      },
    ],
    []
  );

  return (
    <div id="Reporte2">
      <div className="report-card">
        <div className="section-header">
          <h2>RF-02: Most Used Activities</h2>

          <p style={{ color: "#666", marginBottom: "1rem" }}>
            Activities with the highest presence in approved itineraries,
            grouped by category and physical effort level.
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
            <SortableTable
              columns={columns}
              data={data}
              rowKey={(row) => row.idReporte}
              emptyMessage="No activity usage records found."
            />

            {chartData.length > 0 && (
              <div style={{ marginTop: "2rem", height: "350px" }}>
                <BarGraph
                  data={chartData}
                  title="Usage Count by Activity"
                />
              </div>
            )}
          </>
        )}
      </div>
    </div>
  );
}

export default RF02;
