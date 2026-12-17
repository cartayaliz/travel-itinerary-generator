import { useState, useEffect } from "react";
import Select from "../ui/Select";
import Alerts from "../ui/Alerts";
import ManualItineraryForm from "../guide/ManualItineraryForm";
import { obtenerTodosLosGuias } from "../../services/guiaService";
import { crearItinerarioManual } from "../../services/itinerarioService";

function CreateItineraryTab() {
  const [guias, setGuias] = useState([]);
  const [guiaSeleccionado, setGuiaSeleccionado] = useState("");
  const [mensajeExito, setMensajeExito] = useState("");
  const [mensajeError, setMensajeError] = useState("");
  const [guardando, setGuardando] = useState(false);

  // Cargar la lista de guías reales
  useEffect(() => {
    const cargarGuias = async () => {
      try {
        const data = await obtenerTodosLosGuias();
        setGuias(data.map(g => ({ value: String(g.usuarioID), label: g.nombre })));
      } catch (error) {
        console.error(error);
        setMensajeError("No se pudieron cargar los guías.");
      }
    };
    cargarGuias();
  }, []);

  // Función que recibe los datos del formulario y llama al backend
  const handleCreate = async (formData) => {
    if (!guiaSeleccionado) {
      setMensajeError("Por favor, seleccione un guía primero.");
      return false;
    }

    setGuardando(true);
    setMensajeError("");
    setMensajeExito("");

    try {
      // Agregamos el ID del guía seleccionado a los datos del formulario
      const itinerarioData = {
        ...formData,
        GuiaID: Number(guiaSeleccionado), 
      };

      await crearItinerarioManual(itinerarioData);
      
      setMensajeExito("¡Itinerario creado exitosamente para el guía!");
      return true; // Retornamos true para que el formulario se limpie
      
    } catch (error) {
      console.error(error);
      setMensajeError(error.message || "Error al crear el itinerario.");
      return false;
    } finally {
      setGuardando(false);
    }
  };

  return (
    <div>
      <header className="main-header">
        <h1>Create Itinerary for Guide</h1>
        <p>Select a guide and fill the form to create an itinerary on their behalf.</p>
      </header>

      {mensajeError && <Alerts mensaje={mensajeError} />}
      {mensajeExito && <Alerts mensaje={mensajeExito} tipo="exito" />}

      <div style={{ maxWidth: "600px", margin: "0 auto", marginBottom: "2rem" }}>
        <Select
          label="Assign to Guide"
          value={guiaSeleccionado}
          onChange={(e) => setGuiaSeleccionado(e.target.value)}
          options={guias}
          required
        />
      </div>

      {/* Mostramos el formulario del guía solo si ya se eligió un guía */}
      {guiaSeleccionado ? (
        <ManualItineraryForm 
          onCreate={handleCreate} 
          saving={guardando} 
        />
      ) : (
        <p style={{ textAlign: "center", color: "#666", marginTop: "2rem" }}>
          Please select a guide to enable the creation form.
        </p>
      )}
    </div>
  );
}

export default CreateItineraryTab;