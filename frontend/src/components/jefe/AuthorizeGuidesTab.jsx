import { useState, useEffect } from "react";
import Select from "../ui/Select";
import Button from "../ui/Button";
import Alerts from "../ui/Alerts";
import { obtenerTodosLosGuias } from "../../services/guiaService";
import { obtenerTodosLosPaquetes } from "../../services/paqueteService";
import { autorizarPaquetesAGuia } from "../../services/guiaService";

/**
 * Pestaña que permite al Jefe de Operaciones autorizar a un guía 
 * para un paquete turístico específico.
 */
function AuthorizeGuidesTab() {
    const [guiaId, setGuiaId] = useState("");
  const [paqueteId, setPaqueteId] = useState("");
  
  const [guiasDisponibles, setGuiasDisponibles] = useState([]);
  const [paquetesDisponibles, setPaquetesDisponibles] = useState([]);
  
  const [mensajeExito, setMensajeExito] = useState("");
  const [mensajeError, setMensajeError] = useState("");
  const [enviando, setEnviando] = useState(false);

  // 1. Cargar los guías y paquetes al montar el componente
  useEffect(() => {
    const cargarDatos = async () => {
      try {
        const [guias, paquetes] = await Promise.all([
          obtenerTodosLosGuias(),
          obtenerTodosLosPaquetes()
        ]);

        // Mapeamos los datos del backend al formato que espera el <Select>
        setGuiasDisponibles(guias.map(g => ({ 
          value: g.usuarioID || g.guiaID, 
          label: g.userName ?? g.UserName ?? g.nombre ?? g.Nombre, 
        })));
        
        setPaquetesDisponibles(paquetes.map(p => ({ 
          value: p.paqueteID, 
          label: p.nombre 
        })));
      } catch (error) {
        console.error("Error al cargar datos:", error)
        setMensajeError("Error al cargar guías y paquetes.");
      }
    };
    cargarDatos();
  }, []);
  /**
   * Maneja el envío del formulario para autorizar al guía.
   */
    const handleAuthorize = async (e) => {
    e.preventDefault();
    setMensajeExito("");
    setMensajeError("");

    if (!guiaId || !paqueteId) {
      setMensajeError("Por favor, seleccione un guía y un paquete.");
      return;
    }

    setEnviando(true);

    try {
      // Llamada al backend
      await autorizarPaquetesAGuia(guiaId, [paqueteId]);
      
    const usernameGuia = guiasDisponibles.find(g => String(g.value) === String(guiaId))?.label;
    const nombrePaquete = paquetesDisponibles.find(p => String(p.value) === String(paqueteId))?.label;
      
      setMensajeExito(`El guía ${usernameGuia} ha sido autorizado para el paquete ${nombrePaquete}.`);
      
      // Limpiamos el formulario
      setGuiaId("");
      setPaqueteId("");
    } catch (error) {
      console.error("Error al autorizar:", error);
      setMensajeError(error.message || "Error al autorizar al guía.");
    } finally {
      setEnviando(false);
    }
  };

  return (
    <div>
      <header className="main-header">
        <h1>Authorize Guides</h1>
        <p>Assign specific guides to tour packages</p>
      </header>

      <section className="guide-section">
        <div className="form-container" style={{ maxWidth: "500px", margin: "0 auto" }}>
          <h3>Authorization Form</h3>
          
          {/* Mensajes de Alerta */}
          {mensajeError && <Alerts mensaje={mensajeError} />}
          {mensajeExito && <Alerts mensaje={mensajeExito} tipo="exito" />}

          <form onSubmit={handleAuthorize}>
            <Select
              label="Select a Guide"
              value={guiaId}
              onChange={(e) => setGuiaId(e.target.value)}
              options={guiasDisponibles}
              required
            />

            <div style={{ marginTop: "1rem" }}>
              <Select
                label="Select a Tour Package"
                value={paqueteId}
                onChange={(e) => setPaqueteId(e.target.value)}
                options={paquetesDisponibles}
                required
              />
            </div>

            <div style={{ marginTop: "1.5rem" }}>
              <Button 
                type="submit" 
                texto={enviando ? "Authorizing..." : "Authorize Guide"} 
                disabled={enviando}
              />
            </div>
          </form>
        </div>
      </section>
    </div>
  );
}

export default AuthorizeGuidesTab;