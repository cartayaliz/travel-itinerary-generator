import { useState, useEffect } from "react";
import Select from "../ui/Select";
import Button from "../ui/Button";
import Alerts from "../ui/Alerts";
import {
  obtenerTodosLosGuias,
  autorizarPaquetesAGuia,
} from "../../services/guiaService";
import { obtenerTodosLosPaquetes } from "../../services/paqueteService";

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
          obtenerTodosLosPaquetes(),
        ]);

        // Usamos el UserName como etiqueta visible en el selector
        const listaGuias = guias.map((g) => ({
          value: g.usuarioID ?? g.UsuarioID ?? g.guiaID ?? g.GuiaID,
          label: g.userName ?? g.UserName ?? g.nombre ?? g.Nombre,
        }));

        const listaPaquetes = paquetes.map((p) => ({
          value: p.paqueteID ?? p.PaqueteID,
          label: p.nombre ?? p.Nombre,
        }));

        setGuiasDisponibles(listaGuias);
        setPaquetesDisponibles(listaPaquetes);

        // Sincronizamos con el primer elemento disponible para que estado y vista coincidan
        if (listaGuias.length > 0 && listaGuias[0].value != null) {
          setGuiaId(String(listaGuias[0].value));
        }
        if (listaPaquetes.length > 0 && listaPaquetes[0].value != null) {
          setPaqueteId(String(listaPaquetes[0].value));
        }
      } catch (error) {
        console.error("Error al cargar datos:", error);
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

      const userNameGuia = guiasDisponibles.find(
        (g) => String(g.value) === String(guiaId)
      )?.label;
      const nombrePaquete = paquetesDisponibles.find(
        (p) => String(p.value) === String(paqueteId)
      )?.label;

      setMensajeExito(
        `El guía ${userNameGuia} ha sido autorizado para el paquete ${nombrePaquete}.`
      );

      // Mantenemos sincronizado el estado con la primera opción si existen elementos
      setGuiaId(
        guiasDisponibles.length > 0 && guiasDisponibles[0].value != null
          ? String(guiasDisponibles[0].value)
          : ""
      );
      setPaqueteId(
        paquetesDisponibles.length > 0 && paquetesDisponibles[0].value != null
          ? String(paquetesDisponibles[0].value)
          : ""
      );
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
        <div
          className="form-container"
          style={{ maxWidth: "500px", margin: "0 auto" }}
        >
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