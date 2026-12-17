import { useState, useEffect, useMemo } from "react";
import {
  ScatterChart,
  Scatter,
  XAxis,
  YAxis,
  CartesianGrid,
  Tooltip,
  ResponsiveContainer,
  ZAxis,
} from "recharts";

import {
  obtenerComparacionModificaciones,
  obtenerAbandonoActividades,
  obtenerCorrelacionEsfuerzoValoracion,
} from "../../services/reportesService";

import ExportButton from "../ExportButton";
import SortableTable from "./SortableTable";
import "./Reports.css";

/**
 * Convierte el nivel de esfuerzo a un valor numérico.
 */
function mapearEsfuerzoANumero(nivel) {
  if (typeof nivel === "number") return nivel;

  const normalizado = String(nivel ?? "").trim().toLowerCase();

  if (normalizado === "1" || normalizado === "bajo" || normalizado === "low") return 1;
  if (normalizado === "2" || normalizado === "medio" || normalizado === "medium") return 2;
  if (normalizado === "3" || normalizado === "alto" || normalizado === "high") return 3;

  return Number(normalizado) || 0;
}

/**
 * Formatea la tasa de abandono como porcentaje.
 */
function formatearTasaAbandono(tasa) {
  if (typeof tasa !== "number" || Number.isNaN(tasa)) return "0%";

  const porcentaje = tasa > 0 && tasa <= 1 ? tasa * 100 : tasa;

  return `${Number(porcentaje.toFixed(1))}%`;
}

/**
 * Tooltip personalizado del gráfico.
 */
function CorrelationTooltip({ active, payload }) {
  if (!active || !payload || payload.length === 0) return null;

  const item = payload[0].payload;

  return (
    <div
      style={{
        background: "#fff",
        border: "1px solid #ddd",
        padding: "8px 12px",
        borderRadius: "6px",
      }}
    >
      <p style={{ margin: 0, fontWeight: "bold" }}>
        {item.nombrePaquete}
      </p>

      <p style={{ margin: "4px 0 0" }}>
        Esfuerzo: {item.nivelEsfuerzo}
      </p>

      <p style={{ margin: "2px 0 0" }}>
        Valoración promedio: {item.promedioValoracion}
      </p>

      <p style={{ margin: "2px 0 0" }}>
        Total valoraciones: {item.totalValoraciones}
      </p>
    </div>
  );
}

function RF06() {
  const [correlationData, setCorrelationData] = useState([]);
  const [abandonmentData, setAbandonmentData] = useState([]);
  const [performanceData, setPerformanceData] = useState([]);

  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(null);

  // Cargar los tres conjuntos de datos
  useEffect(() => {
    let mounted = true;

    const cargarTodoElReporte = async () => {
      setLoading(true);
      setError(null);

      try {
        const [correlacion, abandono, comparacion] = await Promise.all([
          obtenerCorrelacionEsfuerzoValoracion(),
          obtenerAbandonoActividades(),
          obtenerComparacionModificaciones(),
        ]);

        if (mounted) {
          const puntosCorrelacion = (
            Array.isArray(correlacion) ? correlacion : []
          ).map((punto) => ({
            ...punto,
            effortX: mapearEsfuerzoANumero(punto.nivelEsfuerzo),
          }));

          setCorrelationData(puntosCorrelacion);
          setAbandonmentData(Array.isArray(abandono) ? abandono : []);
          setPerformanceData(Array.isArray(comparacion) ? comparacion : []);
        }
      } catch (err) {
        if (mounted) {
          setError(err.message || "Error loading advanced analysis report.");
        }
      } finally {
        if (mounted) {
          setLoading(false);
        }
      }
    };

    cargarTodoElReporte();

    return () => {
      mounted = false;
    };
  }, []);

  // Columnas ordenables: abandono
  const abandonmentColumns = useMemo(
    () => [
      {
        key: "nombreActividad",
        label: "Activity",
        type: "text",
        sortValue: (row) => row.nombreActividad || "",
      },
      {
        key: "nombreGuia",
        label: "Creator Guide",
        type: "text",
        sortValue: (row) => row.nombreGuia || "",
        render: (row) => row.nombreGuia || "—",
      },
      {
        key: "nombrePaquete",
        label: "Tour Package",
        type: "text",
        sortValue: (row) => row.nombrePaquete || "",
      },
      {
        key: "visitasAbandonadas",
        label: "Visits (Abandoned / Total)",
        type: "number",
        sortValue: (row) => row.visitasAbandonadas ?? 0,
        render: (row) =>
          `${row.visitasAbandonadas ?? 0} / ${row.totalVisitas ?? 0}`,
      },
      {
        key: "tasaAbandono",
        label: "Abandonment Rate",
        type: "number",
        sortValue: (row) => {
          const tasa = Number(row.tasaAbandono) || 0;
          return tasa > 0 && tasa <= 1 ? tasa * 100 : tasa;
        },
        render: (row) => (
          <span style={{ color: "#b91c1c", fontWeight: "bold" }}>
            {formatearTasaAbandono(row.tasaAbandono)}
          </span>
        ),
      },
    ],
    []
  );

  // Columnas ordenables: desempeño
  const performanceColumns = useMemo(
    () => [
      {
        key: "turistaNombre",
        label: "Tourist",
        type: "text",
        sortValue: (row) => row.turistaNombre || "",
      },
      {
        key: "paqueteNombre",
        label: "Tour Package",
        type: "text",
        sortValue: (row) => row.paqueteNombre || "",
      },
      {
        key: "promedioTuristaModificado",
        label: "Modified Tourist Rating",
        type: "number",
        render: (row) => (
          <strong>
            ⭐ {row.promedioTuristaModificado} / 5
          </strong>
        ),
      },
      {
        key: "promedioGrupo",
        label: "Group Average",
        type: "number",
        render: (row) => (
          <strong>
            ⭐ {row.promedioGrupo} / 5
          </strong>
        ),
      },
    ],
    []
  );

  return (
    <div id="Reporte6">
      <div className="report-card">
        <div className="section-header">
          <h2>
            RF-06: Advanced Analysis (Correlation, Abandonment & Performance)
          </h2>

          <ExportButton
            elementId="Reporte6"
            fileName="Advanced-Analysis.pdf"
          />
        </div>

        {loading && <p>Loading report data...</p>}

        {error && (
          <p style={{ color: "#b91c1c" }}>
            Error: {error}
          </p>
        )}

        {!loading && !error && (
          <>
            {/* GRÁFICO DE DISPERSIÓN */}
            <div style={{ marginTop: "2rem" }}>
              <h3>Correlation: Physical Effort vs. Average Rating</h3>

              <p
                style={{
                  color: "#666",
                  marginBottom: "1rem",
                  fontSize: "0.9rem",
                }}
              >
                Each dot represents a tour package. The X-axis maps effort
                level (1=Low, 2=Medium, 3=High), and the Y-axis is the
                average rating.
              </p>

              <div style={{ width: "100%", height: 300 }}>
                <ResponsiveContainer width="100%" height="100%">
                  <ScatterChart
                    margin={{ top: 20, right: 20, bottom: 20, left: 20 }}
                  >
                    <CartesianGrid />

                    <XAxis
                      type="number"
                      dataKey="effortX"
                      name="Effort Level"
                      domain={[0, 4]}
                      ticks={[1, 2, 3]}
                    />

                    <YAxis
                      type="number"
                      dataKey="promedioValoracion"
                      name="Average Rating"
                      domain={[0, 5]}
                    />

                    <ZAxis
                      type="number"
                      dataKey="totalValoraciones"
                      range={[80, 220]}
                      name="Ratings"
                    />

                    <Tooltip
                      cursor={{ strokeDasharray: "3 3" }}
                      content={<CorrelationTooltip />}
                    />

                    <Scatter
                      name="Tour Packages"
                      data={correlationData}
                      fill="#764ba2"
                    />
                  </ScatterChart>
                </ResponsiveContainer>
              </div>
            </div>

            {/* TABLA DE ABANDONO */}
            <div style={{ marginTop: "3rem" }}>
              <h3>Top 10 Activities with Highest Abandonment Rate</h3>

              <div style={{ marginTop: "1rem" }}>
                <SortableTable
                  columns={abandonmentColumns}
                  data={abandonmentData}
                  rowKey={(row) =>
                    `${row.nombreActividad}-${row.nombrePaquete}-${row.nombreGuia}`
                  }
                  emptyMessage="No abandonment records found."
                />
              </div>
            </div>

            {/* TABLA DE DESEMPEÑO */}
            <div style={{ marginTop: "3rem" }}>
              <h3>Performance: Modifications vs. Group Average</h3>

              <div style={{ marginTop: "1rem" }}>
                <SortableTable
                  columns={performanceColumns}
                  data={performanceData}
                  rowKey={(row) =>
                    `${row.turistaID}-${row.paqueteNombre}`
                  }
                  emptyMessage="No modification records found."
                />
              </div>
            </div>
          </>
        )}
      </div>
    </div>
  );
}

export default RF06;
