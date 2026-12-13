import { useState, useEffect } from "react";
import Button from "../ui/Button";
import Alerts from "../ui/Alerts"; 
import { obtenerParadasDeItinerario } from "../../services/itinerarioService";

/**
 * Componente Modal que muestra las paradas de un itinerario específico.
 * 
 * @param {Object} props - Propiedades del componente.
 * @param {Object} props.itinerario - Objeto del itinerario seleccionado (debe tener al menos 'id', 'name' y 'guide').
 * @param {Function} props.onClose - Función que se ejecuta para cerrar el modal.
 * @returns {JSX.Element|null} El modal renderizado o null si no hay itinerario seleccionado.
 */

function ItineraryModal({ itinerario, onClose }) {
  // Estados locales para manejar la lista de paradas, el estado de carga y los errores.
  const [paradas, setParadas] = useState([]);
  const [loading, setLoading] = useState(true);
  const [mensajeError, setMensajeError] = useState("");

  /**
   * Efecto que se ejecuta cuando el componente se monta o cuando cambia el itinerario.
   * Se encarga de buscar las paradas asociadas al itinerario en el backend.
   */
  useEffect(() => {
    if (!itinerario) return;

    const cargarParadas = async () => {
      setLoading(true);
      setMensajeError("");
      try {
        // Llamada al servicio para obtener las paradas del backend
        const data = await obtenerParadasDeItinerario(itinerario.id);
        // Se valida que la respuesta sea un arreglo antes de guardarla en el estado
        setParadas(Array.isArray(data) ? data : []);
      } catch (err) {
        // Si hay un error en la petición, lo guardamos para mostrarlo en la interfaz
        setMensajeError(err.message || "No se pudieron cargar las paradas.");
      } finally {
        setLoading(false);
      }
    };

    cargarParadas();
  }, [itinerario]); // Dependencia: se vuelve a ejecutar si el itinerario cambia

  // Si no hay itinerario seleccionado, no renderizamos nada
  if (!itinerario) return null;

  return (
    <div style={{
      position: 'fixed', top: 0, left: 0, width: '100%', height: '100%', 
      backgroundColor: 'rgba(0,0,0,0.5)', display: 'flex', justifyContent: 'center', alignItems: 'center', zIndex: 1000
    }}>
      <div style={{ background: 'white', padding: '2rem', borderRadius: '12px', width: '90%', maxWidth: '600px', maxHeight: '80vh', overflowY: 'auto' }}>
        <h2>Stops for: {itinerario.name}</h2>
        <p style={{ color: '#666', marginBottom: '1rem' }}>Guide: {itinerario.guide}</p>

        {/* Usamos el componente Alerts para los errores */}
        {mensajeError && <Alerts mensaje={mensajeError} />}

        {/* Renderizado condicional: Cargando, Vacío o Lista de Paradas */}
        {loading ? (
          <p>Cargando paradas...</p>
        ) : paradas.length === 0 ? (
          <p>Este itinerario no tiene paradas registradas.</p>
        ) : (
          <ul style={{ listStyle: 'none', padding: 0 }}>
            {/* Recorremos el arreglo de paradas para mostrarlas */}
            {paradas.map((parada, index) => (
              <li key={parada.paradaID || index} style={{ padding: '10px', borderBottom: '1px solid #eee' }}>
                <strong>{index + 1}. {parada.nombre}</strong> 
                {parada.horaInicio && <span> - {parada.horaInicio}</span>}
                
                {/* Mostramos el nivel de esfuerzo con un estilo condicional */}
                {parada.nivelEsfuerzo && (
                  <span className={`effort-badge effort-${parada.nivelEsfuerzo.toLowerCase()}`} style={{ marginLeft: '10px' }}>
                    {parada.nivelEsfuerzo}
                  </span>
                )}
              </li>
            ))}
          </ul>
        )}
        {/* Botón para cerrar el modal */}
        <div style={{ marginTop: '1.5rem', textAlign: 'right' }}>
          <Button texto="Close" onClick={onClose} />
        </div>
      </div>
    </div>
  );
}

export default ItineraryModal;