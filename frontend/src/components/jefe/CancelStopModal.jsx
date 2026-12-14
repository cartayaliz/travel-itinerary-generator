// src/components/jefe/CancelStopModal.jsx
import { useState, useEffect } from "react";
import Button from "../ui/Button";
import Alerts from "../ui/Alerts";
import ConfirmModal from "../ui/ConfirmModal";
// Importamos las dos funciones del servicio
import { cancelarParadaDeItinerario, obtenerParadasDeItinerario } from "../../services/itinerarioService";

function CancelStopModal({ itinerario, onClose, onSuccess }) {
  const [stops, setStops] = useState([]);
  const [loadingStops, setLoadingStops] = useState(true);
  
  const [loadingId, setLoadingId] = useState(null);
  const [errorMsg, setErrorMsg] = useState("");
  const [successMsg, setSuccessMsg] = useState("");
  const [stopToCancel, setStopToCancel] = useState(null);

  // Efecto para traer las paradas reales
  useEffect(() => {
    if (!itinerario) return;

    const cargarParadas = async () => {
      setLoadingStops(true);
      try {
        const data = await obtenerParadasDeItinerario(itinerario.id);
        setStops(Array.isArray(data) ? data : []);
      } catch (err) {
        console.error("Error al cargar paradas:", err);
        setErrorMsg("No se pudieron cargar las paradas del itinerario.");
      } finally {
        setLoadingStops(false);
      }
    };

    // Envolvemos la llamada para evitar errores de React
    const ejecutarCarga = () => {
      cargarParadas();
    };

    ejecutarCarga();
  }, [itinerario]);

  if (!itinerario) return null;

  const handleCancelStop = async (paradaId) => {
    setLoadingId(paradaId);
    setErrorMsg("");
    setSuccessMsg("");

    try {
      // Llamada al backend con los parámetros
      await cancelarParadaDeItinerario({
        ItinerarioId: itinerario.id,
        ParadaCanceladaId: paradaId,
        MaxAlternativas: 3, 
        MaxDistanciaKm: 10
      });

      setSuccessMsg(`¡Parada cancelada! Se ha sustituido por una nueva parada.`);
      
      // Recargamos las paradas para ver el cambio reflejado
      const dataActualizada = await obtenerParadasDeItinerario(itinerario.id);
      setStops(Array.isArray(dataActualizada) ? dataActualizada : []);
      
      if (onSuccess) onSuccess();
      
    } catch (error) {
      setErrorMsg(error.message || "No se pudo cancelar la parada o no hay alternativas disponibles.");
    } finally {
      setLoadingId(null);
    }
  };

  return (
    <div style={{
      position: 'fixed', top: 0, left: 0, width: '100%', height: '100%', 
      backgroundColor: 'rgba(0,0,0,0.5)', display: 'flex', justifyContent: 'center', alignItems: 'center', zIndex: 1000
    }}>
      <div style={{ background: 'white', padding: '2rem', borderRadius: '12px', width: '90%', maxWidth: '600px', maxHeight: '80vh', overflowY: 'auto' }}>
        <h2>Manage Stops: {itinerario.name}</h2>
        <p style={{ color: '#666', marginBottom: '1rem' }}>Select a stop to cancel and find an alternative.</p>

        {errorMsg && <Alerts mensaje={errorMsg} />}
        {successMsg && <Alerts mensaje={successMsg} tipo="exito" />}

        {loadingStops ? (
          <p>Cargando paradas...</p>
        ) : stops.length === 0 ? (
          <p>Este itinerario no tiene paradas registradas.</p>
        ) : (
          <ul style={{ listStyle: 'none', padding: 0 }}>
            {stops.map((stop, index) => (
              <li key={stop.paradaID} style={{ padding: '15px 10px', borderBottom: '1px solid #eee', display: 'flex', justifyContent: 'space-between', alignItems: 'center' }}>
                <div>
                  <strong>{index + 1}. {stop.nombre}</strong>
                  {stop.horaInicio && <span> - {stop.horaInicio}</span>}
                </div>
                <Button 
                  texto={loadingId === stop.paradaID ? "Searching..." : "Cancel Stop"} 
                  onClick={() => setStopToCancel(stop.paradaID)} 
                  disabled={loadingId !== null}
                  className="btn-danger" 
                />
              </li>
            ))}
          </ul>
        )}

        <div style={{ marginTop: '1.5rem', textAlign: 'right' }}>
          <Button texto="Close" onClick={onClose} />
        </div>
      </div>
      {/* MODAL DE CONFIRMACIÓN PARA CANCELAR PARADA */}
        {stopToCancel !== null && (
          <ConfirmModal
            title="¿Cancelar esta parada?"
            confirmText="Sí, cancelar"
            isDestructive={true}
            onCancel={() => setStopToCancel(null)}
            onConfirm={() => {
              const idParaCancelar = stopToCancel;
              setStopToCancel(null);
              handleCancelStop(idParaCancelar);
            }}
          >
            <Alerts 
              mensaje="⚠️ Esta parada será reemplazada por una alternativa sugerida por el sistema. Esta acción modificará el itinerario actual."
              tipo="warning" 
            />
          </ConfirmModal>
        )}
    </div>
  );
}

export default CancelStopModal;