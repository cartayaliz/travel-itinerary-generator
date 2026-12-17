import { useState, useEffect, useMemo } from "react";
import BarGraph from "../charts/BarGraph";
import Alerts from "../ui/Alerts";
import ExportButton from "../ExportButton";
import SortableTable from "./SortableTable";

import {
  obtenerItinerariosValidadosPorJefe,
} from "../../services/reportesService";

import { obtenerJefes } from "../../services/jefeService";

import { suscribirseASesion } from "../../services/sessionService";
import "./Reports.css";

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
    normalizado.includes("approved") ||
    normalizado.includes("aprobado")
  ) {
    return "approved";
  }

  if (
    normalizado.includes("rejected") ||
    normalizado.includes("rechazado")
  ) {
    return "rejected";
  }

  return "pending";
}

function RF03() {
  const [userNameActual, setUserNameActual] = useState(
    () => localStorage.getItem("userName") || ""
  );

  const [jefes, setJefes] = useState([]);
  const [jefeSeleccionado, setJefeSeleccionado] = useState(
    () => localStorage.getItem("userName") || ""
  );

  const [data, setData] = useState([]);
  const [loading, setLoading] = useState(true);
  const [loadingJefes, setLoadingJefes] = useState(true);
  const [mensajeError, setMensajeError] = useState(null);
  const [actualizacion, setActualizacion] = useState(0);

  // Detectar cambios en la sesión.
  useEffect(() => {
    const actualizarUsuario = () => {
      const nuevoUserName = localStorage.getItem("userName") || "";

      setUserNameActual(nuevoUserName);
      setJefeSeleccionado(nuevoUserName);
    };

    const cancelarSuscripcion = suscribirseASesion(actualizarUsuario);

    return cancelarSuscripcion;
  }, []);

  // Obtener todos los jefes de operaciones.
  useEffect(() => {
    let cancelado = false;

    const cargarJefes = async () => {
      setLoadingJefes(true);

      try {
        const resultado = await obtenerJefes();

        if (!cancelado) {
          const lista = Array.isArray(resultado) ? resultado : [];

          setJefes(lista);

          const usuarioActual = localStorage.getItem("userName") || "";

          setJefeSeleccionado((seleccionActual) => {
            if (
              lista.some((jefe) => jefe.userName === seleccionActual)
            ) {
              return seleccionActual;
            }

            if (
              lista.some((jefe) => jefe.userName === usuarioActual)
            ) {
              return usuarioActual;
            }

            return lista[0]?.userName || "";
          });
        }
      } catch (err) {
        if (!cancelado) {
          setMensajeError(
            err.message || "Could not load Operations Managers."
          );
        }
      } finally {
        if (!cancelado) {
          setLoadingJefes(false);
        }
      }
    };

    cargarJefes();

    return () => {
      cancelado = true;
    };
  }, []);

  // Consultar las validaciones del jefe seleccionado.
  useEffect(() => {
    let cancelado = false;

    const cargarReporte = async () => {
      if (!jefeSeleccionado) {
        setData([]);
        setLoading(false);
        return;
      }

      setLoading(true);
      setMensajeError(null);

      try {
        const resultado =
          await obtenerItinerariosValidadosPorJefe(jefeSeleccionado);

        if (!cancelado) {
          setData(Array.isArray(resultado) ? resultado : []);
        }
      } catch (err) {
        if (!cancelado) {
          setData([]);
          setMensajeError(
            err.message || "Error loading validation audit report."
          );
        }
      } finally {
        if (!cancelado) {
          setLoading(false);
        }
      }
    };

    cargarReporte();

    return () => {
      cancelado = true;
    };
  }, [jefeSeleccionado, actualizacion]);

  // Escuchar nuevas validaciones.
  useEffect(() => {
    const actualizarReporte = () => {
      setActualizacion((valor) => valor + 1);
    };

    window.addEventListener(
      "validacionActualizada",
      actualizarReporte
    );

    return () => {
      window.removeEventListener(
        "validacionActualizada",
        actualizarReporte
      );
    };
  }, []);

  // Datos del gráfico.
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

  // Columnas de la tabla.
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
        sortValue: (row) =>
          row.nombreItinerario || `Itinerary #${row.itinerarioID}`,
        render: (row) =>
          row.nombreItinerario || `Itinerary #${row.itinerarioID}`,
      },
      {
        key: "fechaCreacion",
        label: "Created",
        type: "date",
        render: (row) => formatearFecha(row.fechaCreacion),
      },
      {
        key: "fechaValidacion",
        label: "Validated",
        type: "date",
        render: (row) => formatearFecha(row.fechaValidacion),
      },
      {
        key: "observaciones",
        label: "Observations",
        type: "text",
        sortValue: (row) => row.observaciones || "",
        render: (row) => row.observaciones || "—",
      },
      {
        key: "estadoValidacion",
        label: "Status",
        type: "text",
        sortValue: (row) => row.estadoValidacion || "",
        render: (row) => (
          <span
            className={`status ${obtenerClaseEstado(
              row.estadoValidacion
            )}`}
          >
            {row.estadoValidacion || "Pending"}
          </span>
        ),
      },
    ],
    []
  );

  return (
    <div id="Reporte3">
      <div className="report-card">
        <div className="section-header">
          <h2>RF-03: Validation Audit</h2>

          <p style={{ color: "#666", marginBottom: "1rem" }}>
            Reviews and observations issued by the Operations Manager
            on itineraries and visits.
          </p>

          <ExportButton
            elementId="Reporte3"
            fileName="Validation-Audit.pdf"
          />
        </div>

        {/* Selector de jefe */}
        <div
          style={{
            display: "flex",
            gap: "0.75rem",
            alignItems: "center",
            marginBottom: "1.25rem",
            flexWrap: "wrap",
          }}
        >
          <label
            htmlFor="jefeSeleccionado"
            style={{ fontWeight: 600 }}
          >
            Operations Manager:
          </label>

          <select
            id="jefeSeleccionado"
            value={jefeSeleccionado}
            onChange={(e) => setJefeSeleccionado(e.target.value)}
            disabled={loadingJefes || jefes.length === 0}
          >
            {loadingJefes && (
              <option value="">Loading managers...</option>
            )}

            {!loadingJefes && jefes.length === 0 && (
              <option value="">No managers available</option>
            )}

            {jefes.map((jefe) => (
              <option
                key={jefe.usuarioID}
                value={jefe.userName}
              >
                {jefe.nombre} ({jefe.userName})
                {jefe.userName === userNameActual ? " - You" : ""}
              </option>
            ))}
          </select>

          <button
            type="button"
            className="btn-primary"
            onClick={() => setActualizacion((valor) => valor + 1)}
            disabled={loading || !jefeSeleccionado}
          >
            Refresh
          </button>
        </div>

        {loading && <p>Loading validation audit report...</p>}

        <Alerts mensaje={mensajeError} />

        {!loading && !mensajeError && (
          <>
            <SortableTable
              columns={columns}
              data={data}
              rowKey={(row) =>
                `${row.itinerarioID}-${row.fechaValidacion}-${row.estadoValidacion}`
              }
              emptyMessage={`No validation records found for ${jefeSeleccionado}.`}
            />

            {chartData.length > 0 && (
              <div style={{ marginTop: "2rem", height: "350px" }}>
                <BarGraph
                  data={chartData}
                  title={`Itineraries by Validation Status (${jefeSeleccionado})`}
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
