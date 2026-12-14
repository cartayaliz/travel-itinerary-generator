import { useEffect, useState } from "react";
import Button from "../ui/Button";
import Alerts from "../ui/Alerts";
import {
  ESTADO_VALIDACION,
  obtenerItinerariosParaValidar,
  validarItinerarioComoJefe,
} from "../../services/validacionesService";
import { eliminarItinerario } from "../../services/itinerarioService";
import ItineraryModal from "./ItineraryModal";
import CancelStopModal from "./CancelStopModal";
import ConfirmModal from "../ui/ConfirmModal";


function ValidateItinerariesTab() {

  const [itinerarios, setItinerarios] = useState([]);
  const [observacionesPorId, setObservacionesPorId] = useState({});
  const [cargando, setCargando] = useState(true);
  const [enviandoId, setEnviandoId] = useState(null);
  const [errorMsg, setErrorMsg] = useState("");
  const [exitoMsg, setExitoMsg] = useState("");
  const [tipoExito, setTipoExito] = useState("exito"); // <--- NUEVO ESTADO
  const [selectedItinerary, setSelectedItinerary] = useState(null);
  const [deleteId, setDeleteId] = useState(null);
  const [stopToManage, setStopToManage] = useState(null);

  // Función auxiliar que se usa cuando recargas la lista (sin poner el loading en true)
  const refrescarLista = async () => {
    try {

      const lista = await obtenerItinerariosParaValidar();
      setItinerarios(lista);
    } catch (error) {
      setErrorMsg(error.message || "No se pudieron cargar los itinerarios.");
    }
  };

  // useEffect para la carga inicial
  useEffect(() => {
    let ignore = false;

    const fetchItinerarios = async () => {
      try {
        const lista = await obtenerItinerariosParaValidar();
        if (!ignore) {
          setItinerarios(lista);
          setErrorMsg("");
        }
      } catch (error) {
        if (!ignore) {
          setErrorMsg(error.message || "No se pudieron cargar los itinerarios.");
        }
      } finally {
        if (!ignore) {
          setCargando(false);
        }
      }
    };

    fetchItinerarios();

    return () => {
      ignore = true;
    };
  }, []);

  const handleObservacionChange = (id, valor) => {
    setObservacionesPorId((prev) => ({ ...prev, [id]: valor }));
  };

  const handleValidation = async (id, estadoEnum, etiquetaEstado) => {
    setErrorMsg("");
    setExitoMsg("");
    setEnviandoId(id);

    // 🚨 NUEVO: Definimos el color del mensaje según la acción
    if (estadoEnum === ESTADO_VALIDACION.Rechazado) {
      setTipoExito("error"); // Rojo
    } else if (estadoEnum === ESTADO_VALIDACION.RequiereAjustes) {
      setTipoExito("warning"); // Amarillo
    } else {
      setTipoExito("exito"); // Verde
    }

    try {
      await validarItinerarioComoJefe({
        itinerarioId: id,
        estado: estadoEnum,
        observaciones: observacionesPorId[id] || "",
      });

      setExitoMsg(`Itinerario #${id} marcado como "${etiquetaEstado}".`);
      // Recargamos la lista
      await refrescarLista(); 
    } catch (error) {
      console.error("Error al validar itinerario:", error);
      setErrorMsg(error.message || "No se pudo registrar la validación.");
    } finally {
      setEnviandoId(null);
    }
  };

  const obtenerClaseEstado = (status) => {
    if (status === "Aprobado") return "approved";
    if (status === "Rechazado") return "high";
    return "pending";
  };

  // Ordenamos los itinerarios por fecha (del más reciente al más antiguo)
  const itinerariosOrdenados = [...itinerarios].sort((a, b) => {
    const fechaA = new Date(a.fechaCreacion || a.FechaCreacion || 0).getTime();
    const fechaB = new Date(b.fechaCreacion || b.FechaCreacion || 0).getTime();
    return fechaB - fechaA; // Orden descendente
  });

    // Para eliminar un itinerario
  const handleDelete = async (id) => {
    setErrorMsg("");
    setExitoMsg("");
    
    try {
      await eliminarItinerario(id);
      setExitoMsg(`Itinerario #${id} eliminado correctamente.`);
      setTipoExito("exito");
      setDeleteId(null); // Cierra el modal
      await refrescarLista(); // Recarga la lista
    } catch (error) {
      console.error("Error al eliminar itinerario:", error);
      setErrorMsg(error.message || "No se pudo eliminar el itinerario.");
      setDeleteId(null); 
    }
  };

  return (
    <>
      <header className="main-header">
        <h1>Itinerary Validation</h1>
        <p>Review and approve generated itineraries</p>
      </header>

      {/* Alerta para errores del sistema (roja) */}
      {errorMsg && <Alerts mensaje={errorMsg} tipo="error" />}
      
      {/* Alerta dinámica según la acción (verde/rojo/amarillo) */}
      {exitoMsg && <Alerts mensaje={exitoMsg} tipo={tipoExito} />}

      {cargando ? (
        <p>Cargando itinerarios...</p>
      ) : itinerarios.length === 0 ? (
        <p>No hay itinerarios registrados para validar.</p>
      ) : (
        <div className="itinerary-list">
          {itinerariosOrdenados.map((it) => {
            const puedeValidar = it.status === "EnRevision" || it.status === "RequiereAjustes";
            const estaEnviando = enviandoId === it.id;

            return (
              <div
                key={it.id}
                className="itinerary-card"
                style={{ flexDirection: "column", alignItems: "flex-start" }}
              >
                <div style={{ display: "flex", justifyContent: "space-between", width: "100%" }}>
                  <div className="itinerary-info">
                    <h3>
                      {it.name}
                      {/* Etiqueta de Editado por el Guía */}
                      {it.fueEditadoPorGuia && (
                        <span style={{
                          marginLeft: "10px",
                          backgroundColor: "#fef3c7",
                          color: "#92400e",
                          padding: "2px 8px",
                          borderRadius: "12px",
                          fontSize: "0.75rem",
                          fontWeight: "bold"
                        }}>
                          ⚠️ Editado por el Guía
                        </span>
                      )}
                    </h3>
                    <p>Guide: {it.guide}</p>
                    {it.observaciones && (
                      <p style={{ fontSize: "0.9rem", opacity: 0.85 }}>
                        Última observación: {it.observaciones}
                      </p>
                    )}
                  </div>
                  <div className="itinerary-status">
                    <span className={`status ${obtenerClaseEstado(it.status)}`}>
                      {it.status}
                    </span>
                  </div>
                </div>
                
                <div style={{ marginTop: "1rem", width: "100%", display: "flex", gap: "1rem" }}>
                  <Button
                    texto="View Stops"
                    onClick={() => setSelectedItinerary(it)}
                    className="btn-primary"
                  />

                  <Button 
                    texto="Manage Stops" 
                    onClick={() => setStopToManage(it)} 
                    className="btn-primary"
                  />
                  <div style={{ marginLeft: "auto" }}>
                    <Button 
                      texto="Delete" 
                      onClick={() => setDeleteId(it.id)} 
                      className="btn-delete" 
                    />
                  </div>
                </div>

                {puedeValidar && (
                  <div style={{ marginTop: "1rem", width: "100%" }}>
                    <input
                      type="text"
                      placeholder="Observaciones (opcional)..."
                      value={observacionesPorId[it.id] || ""}
                      onChange={(e) => handleObservacionChange(it.id, e.target.value)}
                      style={{
                        width: "100%",
                        padding: "0.5rem",
                        marginBottom: "0.75rem",
                        borderRadius: "6px",
                        border: "1px solid #ccc",
                      }}
                    />
                    <div style={{ display: "flex", gap: "0.75rem", flexWrap: "wrap" }}>
                      <Button
                        texto={estaEnviando ? "Saving..." : "Approve"}
                        disabled={estaEnviando}
                        onClick={() =>
                          handleValidation(it.id, ESTADO_VALIDACION.Aprobado, "Aprobado")
                        }
                      />
                      <Button
                        texto={estaEnviando ? "Saving..." : "Reject"}
                        disabled={estaEnviando}
                        onClick={() =>
                          handleValidation(it.id, ESTADO_VALIDACION.Rechazado, "Rechazado")
                        }
                      />
                      <Button
                        texto={estaEnviando ? "Saving..." : "Request Changes"}
                        disabled={estaEnviando}
                        onClick={() =>
                          handleValidation(
                            it.id,
                            ESTADO_VALIDACION.RequiereAjustes,
                            "RequiereAjustes"
                          )
                        }
                      />
                      
                    </div>
                  </div>
                )}
              </div>
            );
          })}
        </div>
      )}
      <ItineraryModal 
        itinerario={selectedItinerary} 
        onClose={() => setSelectedItinerary(null)} 
      />
      <CancelStopModal 
        itinerario={stopToManage}
        onClose={() => setStopToManage(null)}
        onSuccess={() => refrescarLista()} 
      />
      {deleteId && (
        <ConfirmModal 
          title="¿Eliminar itinerario?"          
          confirmText="Sí, eliminar"
          onConfirm={() => handleDelete(deleteId)}
          onCancel={() => setDeleteId(null)}
          isDestructive={true}
        >
          <Alerts 
            mensaje="Esta acción no se puede deshacer. ¿Estás seguro de que deseas eliminar este itinerario permanentemente?"
            tipo="danger" 
          />
        </ConfirmModal>
      )}
    </>
  );
}

export default ValidateItinerariesTab;