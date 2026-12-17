import { useState, useEffect, useMemo } from "react";
import BarGraph from "../charts/BarGraph";
import Alerts from "../ui/Alerts";
import ExportButton from "../ExportButton";
import SortableTable from "./SortableTable";
import {
  obtenerPaquetes,
  obtenerItinerariosAutomaticosPorPaquete,
} from "../../services/reportesService";
import "./Reports.css";

function formatearFecha(fecha) {
  if (!fecha) return "—";

  const parsed = new Date(fecha);

  return Number.isNaN(parsed.getTime())
    ? String(fecha)
    : parsed.toLocaleDateString();
}

function formatearValor(valor) {
  if (valor === null || valor === undefined || valor === "") {
    return "—";
  }

  return valor;
}

function formatearPorcentaje(valor) {
  if (valor === null || valor === undefined || valor === "") {
    return "—";
  }

  const numero = Number(valor);

  if (!Number.isFinite(numero)) {
    return valor;
  }

  return `${numero * 100}%`;
}

function formatearLista(lista) {
  if (!Array.isArray(lista) || lista.length === 0) {
    return "—";
  }

  return lista.join(", ");
}

function formatearHora(hora) {
  if (!hora) return "—";

  return String(hora).substring(0, 5);
}

function formatearParametros(row) {
  return (
    <div style={{ fontSize: "0.85rem", lineHeight: "1.7" }}>
      <div>
        <strong>Requested activities:</strong>{" "}
        {formatearValor(row.cantidadSolicitada)}
      </div>

      <div>
        <strong>Maximum effort:</strong>{" "}
        {formatearValor(row.nivelEsfuerzoMaximo)}
      </div>

      <div>
        <strong>Allowed activity types:</strong>{" "}
        {formatearLista(row.tiposActividadPermitidos)}
      </div>

      <div>
        <strong>Minimum category coverage:</strong>{" "}
        {formatearValor(row.coberturaCategoriasMinima)}
      </div>

      <div>
        <strong>Start time:</strong>{" "}
        {formatearHora(row.horaInicio)}
      </div>

      <div>
        <strong>Closing time:</strong>{" "}
        {formatearHora(row.horarioCierre)}
      </div>
    </div>
  );
}

function formatearDistribucion(row) {
  return (
    <span style={{ fontSize: "0.85rem" }}>
      Visits: {formatearPorcentaje(row.proporcionVisitas)} ·{" "}
      Excursions: {formatearPorcentaje(row.proporcionExcursiones)} ·{" "}
      Workshops: {formatearPorcentaje(row.proporcionTalleres)} ·{" "}
      Category coverage: {formatearValor(row.coberturaCategorias)}
    </span>
  );
}

function RF_01() {
  const [paquetes, setPaquetes] = useState([]);
  const [paqueteSeleccionado, setPaqueteSeleccionado] = useState("");
  const [cargandoPaquetes, setCargandoPaquetes] = useState(true);

  const [data, setData] = useState([]);
  const [loading, setLoading] = useState(false);
  const [mensajeError, setMensajeError] = useState(null);

  // Cargar todos los paquetes al abrir el reporte.
  useEffect(() => {
    let mounted = true;

    const cargarPaquetes = async () => {
      try {
        setCargandoPaquetes(true);
        setMensajeError(null);

        const resultado = await obtenerPaquetes();
        const lista = Array.isArray(resultado) ? resultado : [];

        if (mounted) {
          setPaquetes(lista);

          if (lista.length > 0) {
            setPaqueteSeleccionado(String(lista[0].paqueteID));
          }
        }
      } catch (err) {
        if (mounted) {
          setMensajeError(
            err.message || "Error loading tourist packages."
          );
        }
      } finally {
        if (mounted) {
          setCargandoPaquetes(false);
        }
      }
    };

    cargarPaquetes();

    return () => {
      mounted = false;
    };
  }, []);

  // Cargar itinerarios automáticos del paquete seleccionado.
  useEffect(() => {
    let mounted = true;

    const cargarReporte = async () => {
      if (!paqueteSeleccionado) {
        setData([]);
        setLoading(false);
        return;
      }

      setLoading(true);
      setMensajeError(null);
      setData([]);

      try {
        const resultado =
          await obtenerItinerariosAutomaticosPorPaquete(
            paqueteSeleccionado
          );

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
  }, [paqueteSeleccionado]);

  // Obtener el nombre del paquete seleccionado.
  const nombrePaqueteSeleccionado = useMemo(
    () =>
      paquetes.find(
        (paquete) =>
          String(paquete.paqueteID) === String(paqueteSeleccionado)
      )?.nombre || "",
    [paquetes, paqueteSeleccionado]
  );

  // Datos para el gráfico.
  const chartData = useMemo(
    () =>
      data.map((item) => ({
        name: item.nombreItinerario || `Itinerary #${item.itinerarioID}`,
        total: item.cantidadActividades ?? 0,
      })),
    [data]
  );

  // Configuración de las columnas ordenables.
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
        label: "Generation Parameters",
        type: "text",
        sortValue: (row) => row.cantidadSolicitada ?? 0,
        render: (row) => formatearParametros(row),
      },
      {
        key: "distribution",
        label: "Activity Distribution",
        type: "text",
        sortValue: (row) => row.coberturaCategorias ?? 0,
        render: (row) => formatearDistribucion(row),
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

        {/* Selector de paquetes. */}
        <div
          style={{
            display: "flex",
            gap: "0.75rem",
            alignItems: "center",
            marginBottom: "1.25rem",
            flexWrap: "wrap",
          }}
        >
          <label htmlFor="paqueteSelect" style={{ fontWeight: 600 }}>
            Tourist Package:
          </label>

          <select
            id="paqueteSelect"
            value={paqueteSeleccionado}
            onChange={(e) => setPaqueteSeleccionado(e.target.value)}
            disabled={cargandoPaquetes || paquetes.length === 0}
            style={{
              padding: "8px 12px",
              borderRadius: "6px",
              border: "1px solid #ccc",
              minWidth: "220px",
            }}
          >
            {cargandoPaquetes ? (
              <option value="">Loading packages...</option>
            ) : paquetes.length === 0 ? (
              <option value="">No packages available</option>
            ) : (
              paquetes.map((paquete) => (
                <option
                  key={paquete.paqueteID}
                  value={paquete.paqueteID}
                >
                  {paquete.nombre}
                </option>
              ))
            )}
          </select>
        </div>

        {cargandoPaquetes && <p>Loading tourist packages...</p>}

        {!cargandoPaquetes && loading && (
          <p>Loading generated itineraries report...</p>
        )}

        <Alerts mensaje={mensajeError} />

        {!cargandoPaquetes &&
          !loading &&
          !mensajeError &&
          paquetes.length > 0 && (
            <SortableTable
              columns={columns}
              data={data}
              rowKey={(row) => row.itinerarioID}
              emptyMessage={`No automatic itineraries found for ${
                nombrePaqueteSeleccionado || "this package"
              }.`}
            />
          )}
      </div>

      {!cargandoPaquetes &&
        !loading &&
        !mensajeError &&
        chartData.length > 0 && (
          <div
            className="report-card"
            style={{ marginTop: "2rem", height: "350px" }}
          >
            <BarGraph
              data={chartData}
              title={`Activities per Generated Itinerary (${nombrePaqueteSeleccionado})`}
            />
          </div>
        )}
    </div>
  );
}

export default RF_01;
