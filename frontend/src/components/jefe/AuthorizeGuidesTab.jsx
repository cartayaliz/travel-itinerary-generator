import { useState } from "react";
import Select from "../ui/Select";
import Button from "../ui/Button";
import Alerts from "../ui/Alerts";

/**
 * Pestaña que permite al Jefe de Operaciones autorizar a un guía 
 * para un paquete turístico específico.
 */
function AuthorizeGuidesTab() {
  const [guiaId, setGuiaId] = useState("");
  const [paqueteId, setPaqueteId] = useState("");
  const [mensajeExito, setMensajeExito] = useState("");
  const [mensajeError, setMensajeError] = useState("");
  const [enviando, setEnviando] = useState(false);

  // Datos de prueba (Mock) - Luego se conectarán al backend
  const guiasDisponibles = [
    { value: "1", label: "René Díaz" },
    { value: "2", label: "Liz Cartaya" },
    { value: "3", label: "Charles Guía" },
  ];

  const paquetesDisponibles = [
    { value: "1", label: "Havana Colonial" },
    { value: "2", label: "Varadero Beach" },
    { value: "3", label: "Viñales Trip" },
  ];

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
      //  Aquí irá la llamada real al backend cuando esté listo.
      // Ejemplo: await autorizarGuiaAPaquete(guiaId, paqueteId);
      
      // Simulamos éxito por ahora
      await new Promise((resolve) => setTimeout(resolve, 800));
      
      const nombreGuia = guiasDisponibles.find(g => g.value === guiaId)?.label;
      const nombrePaquete = paquetesDisponibles.find(p => p.value === paqueteId)?.label;
      
      setMensajeExito(`El guía ${nombreGuia} ha sido autorizado para el paquete ${nombrePaquete}.`);
      
      // Limpiamos el formulario
      setGuiaId("");
      setPaqueteId("");
    } catch (error) {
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