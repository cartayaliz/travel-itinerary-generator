import { useState, useEffect, useMemo } from "react";
import RadarGraph from "../charts/RadarGraph";
import BarGraph from "../charts/BarGraph";
import ExportButton from "../ExportButton";
import SortableTable from "./SortableTable";
import { obtenerComparacionPaquetes } from "../../services/reportesService";
import "./Reports.css";

/**
 * @typedef {Object} ReporteComparacionPaquetes
 * @property {string} nombrePaquete
 * @property {number} totalItinerarios
 * @property {number} totalParadas
 * @property {Object<string, number>} distribucionCategorias
 * @property {Object<string, number>} distribucionEsfuerzo
 */

function leerValor(dict, clave) {
  if (!dict || typeof dict !== "object") return 0;

  const encontrada = Object.entries(dict).find(
    ([k]) => k.trim().toLowerCase() === clave.toLowerCase()
  );

  return encontrada && typeof encontrada[1] === "number"
    ? encontrada[1]
    : 0;
}

function obtenerCategoriaPrincipal(dict) {
  if (!dict || typeof dict !== "object") return "N/A";

  const entradas = Object.entries(dict).filter(
    ([, valor]) => typeof valor === "number" && valor > 0
  );

  if (entradas.length === 0) return "N/A";

  entradas.sort((a, b) => b[1] - a[1]);

  return entradas[0][0];
}

function obtenerEsfuerzoPrincipal(distribucionEsfuerzo) {
  const bajo = leerValor(distribucionEsfuerzo, "Bajo");
  const medio = leerValor(distribucionEsfuerzo, "Medio");
  const alto = leerValor(distribucionEsfuerzo, "Alto");

  if (alto >= medio && alto >= bajo && alto > 0) return "Alto";
  if (medio >= bajo && medio > 0) return "Medio";

  return "Bajo";
}

function obtenerClaseEsfuerzo(esfuerzo) {
  if (esfuerzo === "Alto") return "effort-high";
  if (esfuerzo === "Medio") return "effort-medium";
  return "effort-low";
}

function RF05() {
  const [packagesData, setPackagesData] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(null);

  const radarKeys = [
    { dataKey: "Low", name: "Low Effort (Bajo)" },
    { dataKey: "Medium", name: "Medium Effort (Medio)" },
    { dataKey: "High", name: "High Effort (Alto)" },
  ];

  const radarColors = ["#15803d", "#f8ec49", "#b91c1c"];

  const radarLeyenda = [
    "Each point on the graph represents a tour package.",
    "Larger areas toward the <strong>green</strong> indicate that the package has more low-effort activities.",
    "Areas toward <strong>yellow</strong> indicate moderate-intensity activities.",
    "Areas toward <strong>red</strong> indicate that the activity requires more physical effort.",
    "A more balanced chart means the route has a good variety of effort levels.",
  ];

  // Cargar comparación de paquetes
  useEffect(() => {
    let mounted = true;

    const cargarPaquetes = async () => {
      setLoading(true);
      setError(null);

      try {
        const resultado = await obtenerComparacionPaquetes();

        if (mounted) {
          const paquetes = Array.isArray(resultado) ? resultado : [];

          setPackagesData(
            paquetes.map((row, index) => ({
              ...row,
              idReporte: index + 1,
              categoriaPrincipal: obtenerCategoriaPrincipal(
                row.distribucionCategorias
              ),
              esfuerzoPrincipal: obtenerEsfuerzoPrincipal(
                row.distribucionEsfuerzo
              ),
            }))
          );
        }
      } catch (err) {
        if (mounted) {
          setError(
            err.message || "Error loading package comparison report."
          );
        }
      } finally {
        if (mounted) {
          setLoading(false);
        }
      }
    };

    cargarPaquetes();

    return () => {
      mounted = false;
    };
  }, []);

  // Datos para el gráfico Radar
  const radarData = useMemo(
    () =>
      packagesData.map((pkg) => ({
        package: pkg.nombrePaquete,
        Low: leerValor(pkg.distribucionEsfuerzo, "Bajo"),
        Medium: leerValor(pkg.distribucionEsfuerzo, "Medio"),
        High: leerValor(pkg.distribucionEsfuerzo, "Alto"),
      })),
    [packagesData]
  );

  // Datos para el gráfico de distribución de categorías
  const categoryChartData = useMemo(
    () =>
      packagesData.flatMap((pkg) =>
        Object.entries(pkg.distribucionCategorias || {}).map(
          ([categoria, cantidad]) => ({
            name: `${pkg.nombrePaquete} - ${categoria}`,
            total: cantidad,
          })
        )
      ),
    [packagesData]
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
        key: "nombrePaquete",
        label: "Package",
        type: "text",
        sortValue: (row) => row.nombrePaquete || "",
      },
      {
        key: "totalItinerarios",
        label: "Itineraries",
        type: "number",
      },
      {
        key: "totalParadas",
        label: "Total Stops",
        type: "number",
      },
      {
        key: "categoriaPrincipal",
        label: "Category",
        type: "text",
        sortValue: (row) => row.categoriaPrincipal || "",
      },
      {
        key: "esfuerzoPrincipal",
        label: "Effort",
        type: "text",
        sortValue: (row) => row.esfuerzoPrincipal || "",
        render: (row) => (
          <span className={`effort-badge ${obtenerClaseEsfuerzo(row.esfuerzoPrincipal)}`}>
            {row.esfuerzoPrincipal}
          </span>
        ),
      },
    ],
    []
  );

  return (
    <div id="Reporte5">
      <div className="report-card">
        <div className="section-header">
          <h2>RF-05: Inter-package comparison</h2>

          <p style={{ color: "#666", marginBottom: "1rem" }}>
            Comparison of category balance and physical effort across different packages.
          </p>

          <ExportButton
            elementId="Reporte5"
            fileName="Inter-package-comparison.pdf"
          />
        </div>

        {loading && <p>Loading package comparison...</p>}

        {error && <p style={{ color: "#b91c1c" }}>Error: {error}</p>}

        {!loading && !error && (
          <>
            <SortableTable
              columns={columns}
              data={packagesData}
              rowKey={(row) => row.idReporte}
              emptyMessage="No package comparison records found."
            />

            {radarData.length > 0 && (
              <RadarGraph
                data={radarData}
                title="Package Balance: Physical Effort Profile"
                xAxisKey="package"
                keys={radarKeys}
                colors={radarColors}
                leyenda={radarLeyenda}
              />
            )}

            {categoryChartData.length > 0 && (
              <BarGraph
                data={categoryChartData}
                title="Category Distribution by Package"
              />
            )}
          </>
        )}
      </div>
    </div>
  );
}

export default RF05;
