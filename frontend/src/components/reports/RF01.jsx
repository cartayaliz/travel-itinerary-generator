import { useState, useEffect, useMemo } from "react";
import BarGraph from "../charts/BarGraph";
import Alerts from "../ui/Alerts";
import ExportButton from "../ExportButton";
import SortableTable from "./SortableTable";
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

function RF_01() {
  const [paqueteIdInput, setPaqueteIdInput] = useState("1");
  const [paqueteIdActivo, setPaqueteIdActivo] = useState("1");

  const [data, setData] = useState([]);
  const [loading, setLoading] = useState(true);
  const [mensajeError, setMensajeError] = useState(null);

  // Cargar itinerarios automáticos del paquete seleccionado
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
        const resultado =
          await obtenerItinerariosAutomaticosPorPaquete(paqueteIdActivo);

        if (mounted) {
          setData(Array.isArray(resultado) ? resultado : []);
        }
      } catch (err) {
        if (mounted) {
          setMensajeError(
            err.message || "Error loading automatic itineraries report."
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
  }, [paqueteIdActivo]);

  // Buscar por Package ID
  const handleBuscar = (e) => {
    e.preventDefault();

    const limpio = String(paqueteIdInput).trim();

    if (!limpio) {
      setMensajeError("Please enter a valid Package ID.");
      return;
    }

    setPaqueteIdActivo(limpio);
  };

  // Datos para el gráfico
  const chartData = useMemo(
    () =>
      data.map((item) => ({
        name: item.nombreItinerario || `Itinerary #${item.itinerarioID}`,
        total: item.cantidadActividades ?? 0,
      })),
    [data]
  );

  // Configuración de las columnas ordenables
  const columns = useMemo(
    () => [
      {
        key: "itinerarioID",
        label: "ID",
        type: "number",
      },
      {
        key: "nombreItinerario",
        label: "Itinerary",
        type: "text",
      },
      {
        key: "nombreCreador",
        label: "Creator Guide",
        type: "text",
        sortValue: (row) => row.nombreCreador || "",
      },
      {
        key: "fechaCreacion",
        label: "Creation Date",
        type: "date",
        render: (row) => formatearFecha(row.fechaCreacion),
      },
      {
        key: "cantidadActividades",
        label: "Activities",
        type: "number",
      },
      {
        key: "parameters",
        label: "Parameters",
        type: "number",
        sortValue: (row) => row.coberturaCategorias,
        render: (row) => (
          <span style={{ fontSize: "0.9rem" }}>
            Visits: {formatearPorcentaje(row.proporcionVisitas)} ·{" "}
            Excursions: {formatearPorcentaje(row.proporcionExcursiones)} ·{" "}
            Workshops: {formatearPorcentaje(row.proporcionTalleres)} ·{" "}
            Category Coverage: {row.coberturaCategorias ?? "—"}
          </span>
        ),
      },
    ],
    []
  );

  return (
    <div id="Reporte1">
      <div className="report-card">
        <div className="section-header">
          <h2>RF-01: Generated Itineraries</h2>

          <p style={{ color: "#666", marginBottom: "1rem" }}>
            Automatically generated itineraries for a specific tour package,
            showing creator guide, creation date, and generation parameters.
          </p>

          <ExportButton
            elementId="Reporte1"
            fileName="Generated-Itineraries.pdf"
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

        {loading && <p>Loading generated itineraries report...</p>}

        <Alerts mensaje={mensajeError} />

        {!loading && !mensajeError && (
          <SortableTable
            columns={columns}
            data={data}
            rowKey={(row) => row.itinerarioID}
            emptyMessage={`No automatic itineraries found for package #${paqueteIdActivo}.`}
          />
        )}
      </div>

      {!loading && !mensajeError && chartData.length > 0 && (
        <div
          className="report-card"
          style={{ marginTop: "2rem", height: "350px" }}
        >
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
