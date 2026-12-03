import { useState, useEffect} from "react";
import Input from "../components/Input";
import Button from "../components/Button"; 
import Alerts from "../components/Alerts";
import { crearParada, getParadas, eliminarParada } from "../services/paradasService";

const TIPO_PARADA_ACTIVIDAD = 2; // Atraccion=1, Actividad=2

function formatearHoraApi(horaHHmm) {
  if (!horaHHmm) return null;
  return horaHHmm.length === 5 ? `${horaHHmm}:00` : horaHHmm;
}

function calcularDuracionMinutos(horaInicio, horaFin) {
  const [hIni, mIni] = horaInicio.split(":").map(Number);
  const [hFin, mFin] = horaFin.split(":").map(Number);
  return (hFin * 60 + mFin) - (hIni * 60 + mIni);
}

function CreateActivityTab(){
   
  
  const [mensajeError, setMensajeError] = useState("");
  const [successMessage, setSuccessMessage] = useState("");
  const [guardando, setGuardando] = useState(false);
  const [showForm, setShowForm] = useState(false);

  const [activityName, setActivityName] = useState("");
  const [latitud, setLatitud] = useState("");
  const [longitud, setLongitud] = useState("");
  const [horaInicio, setHoraInicio] = useState("");
  const [horaFin, setHoraFin] = useState("");
  const [categoriaId, setCategoriaId] = useState("1"); // Revisa un CategoriaID válido en tu BD

  const [activities, setActivities] = useState([]);

 const cargarActividades = async () => {
    try {
      const paradas = await getParadas();
      const guiaIdActual = Number(localStorage.getItem("usuarioID"));

      const filtradas = (Array.isArray(paradas) ? paradas : []).filter((p) => {
        const esActividad = p.tipoParada === TIPO_PARADA_ACTIVIDAD || p.horaInicio != null;
        const esDelGuia = !guiaIdActual || p.guiaID === guiaIdActual;
        return esActividad && esDelGuia;
      });

      filtradas.sort((a, b) => (a.horaInicio || "").localeCompare(b.horaInicio || ""));
      setActivities(filtradas);
    } catch (error) {
      console.error("Error al cargar actividades:", error);
      setMensajeError(error.message || "No se pudieron cargar las actividades.");
    }
  };

  useEffect(() => {
    let activo = true;

    (async () => {
      try {
        const paradas = await getParadas();
        if (!activo) return;

        const guiaIdActual = Number(localStorage.getItem("usuarioID"));
        const filtradas = (Array.isArray(paradas) ? paradas : []).filter((p) => {
          const esActividad = p.tipoParada === TIPO_PARADA_ACTIVIDAD || p.horaInicio != null;
          const esDelGuia = !guiaIdActual || p.guiaID === guiaIdActual;
          return esActividad && esDelGuia;
        });

        filtradas.sort((a, b) => (a.horaInicio || "").localeCompare(b.horaInicio || ""));
        setActivities(filtradas);
      } catch (error) {
        if (!activo) return;
        console.error("Error al cargar actividades:", error);
        setMensajeError(error.message || "No se pudieron cargar las actividades.");
      }
    })();

    return () => {
      activo = false;
    };
  }, []);

  const limpiarCampos = () => {
    setActivityName("");
    setLatitud("");
    setLongitud("");
    setHoraInicio("");
    setHoraFin("");
    setMensajeError("");
  };

  const handleAddActivity = async () => {
    setMensajeError("");
    setSuccessMessage("");

    const guiaId = Number(localStorage.getItem("usuarioID"));
    const latNum = Number(latitud);
    const lngNum = Number(longitud);
    const catNum = Number(categoriaId);

    if (
      activityName.trim() === "" ||
      latitud.trim() === "" ||
      longitud.trim() === "" ||
      horaInicio === "" ||
      horaFin === ""
    ) {
      setMensajeError("Please fill all fields");
      return;
    }

    if (Number.isNaN(latNum) || Number.isNaN(lngNum)) {
      setMensajeError("Latitude and longitude must be valid numbers.");
      return;
    }

    if (!guiaId || Number.isNaN(guiaId)) {
      setMensajeError("Guide ID not found in session. Please log in again.");
      return;
    }

    if (!catNum || Number.isNaN(catNum)) {
      setMensajeError("Please enter a valid Category ID.");
      return;
    }

    const duracionMinutos = calcularDuracionMinutos(horaInicio, horaFin);
    if (duracionMinutos <= 0) {
      setMensajeError("End time must be later than start time.");
      return;
    }

    const payload = {
      Nombre: activityName.trim(),
      Latitud: latNum,
      Longitud: lngNum,
      CategoriaID: catNum,
      GuiaID: guiaId,
      TipoParada: TIPO_PARADA_ACTIVIDAD,
      HoraInicio: formatearHoraApi(horaInicio),
      DuracionMinutos: duracionMinutos,
      HorarioApertura: null,
      HorarioCierre: null,
      TipoActividad: null,
      NivelEsfuerzo: null,
    };

    setGuardando(true);
    try {
      await crearParada(payload);
      await cargarActividades();
      limpiarCampos();
      setSuccessMessage("Activity created successfully !");
    } catch (error) {
      console.error("Error al crear actividad:", error);
      setMensajeError(error.message || "Could not create activity.");
    } finally {
      setGuardando(false);
    }
  };

  const handleDeleteActivity = async (id) => {
    setMensajeError("");
    setSuccessMessage("");
    try {
      await eliminarParada(id);
      await cargarActividades();
      setSuccessMessage("Activity deleted successfully !");
    } catch (error) {
      console.error("Error al eliminar actividad:", error);
      setMensajeError(error.message || "Could not delete activity.");
    }
  };

  return (
    <section className="guide-section">
      <div className="section-header">
        <h2>Activities</h2>

        <div style={{ display: "flex", alignItems: "flex-start", gap: "8px", flex: 1, minWidth: 0 }}>
          <Button
            texto="+ new Activity"
            onClick={() => setShowForm(true)}
            className="btn-primary itinerary-top-btn btn-ignore-pdf"
          />
        </div>
      </div>

      <Alerts mensaje={mensajeError} />
      {successMessage && <Alerts mensaje={successMessage} tipo="exito" />}

      {showForm && (
        <div className="form-container">
          <h3>Create New Activity</h3>

          <Input
            label="Activity Name"
            placeholder="Museum Visit"
            value={activityName}
            onChange={(e) => {
              setActivityName(e.target.value);
              setMensajeError("");
              setSuccessMessage("");
            }}
          />

          <Input
            label="Start Time"
            type="time"
            value={horaInicio}
            onChange={(e) => {
              setHoraInicio(e.target.value);
              setMensajeError("");
            }}
          />

          <Input
            label="End Time"
            type="time"
            value={horaFin}
            onChange={(e) => {
              setHoraFin(e.target.value);
              setMensajeError("");
            }}
          />

          <Input
            label="Latitude"
            type="number"
            step="any"
            placeholder="18.4861"
            value={latitud}
            onChange={(e) => {
              setLatitud(e.target.value);
              setMensajeError("");
            }}
          />

          <Input
            label="Longitude"
            type="number"
            step="any"
            placeholder="-69.9312"
            value={longitud}
            onChange={(e) => {
              setLongitud(e.target.value);
              setMensajeError("");
            }}
          />

          <div className="form-group" style={{ marginTop: "0.75rem" }}>
            <label htmlFor="categoriaSelect">Category</label>
            <select
              id="categoriaSelect"
              value={categoriaId}
              onChange={(e) => {
                setCategoriaId(e.target.value);
                setMensajeError("");
              }}
            >
              <option value="1">1 - Cultural</option>
              <option value="2">2 - Adventure</option>
              <option value="3">3 - Gastronomy</option>
            </select>
          </div>

          <div style={{ marginTop: "1rem", display: "flex", gap: "1rem" }}>
            <Button
              texto={guardando ? "Saving..." : "Save"}
              onClick={() => {
                if (!guardando) handleAddActivity();
              }}
            />
            <Button
              texto="Cancel"
              onClick={() => {
                limpiarCampos();
                setSuccessMessage("");
                setShowForm(false);
              }}
            />
          </div>
        </div>
      )}

      {/* Lista de actividades creadas */}
      <div className="itinerary-list" style={{ marginTop: "2rem" }}>
        <h3>Activities Created</h3>
        {activities.length === 0 ? (
          <p>No activities created yet. Fill the form above.</p>
        ) : (
          activities.map((act) => (
            <div key={act.paradaID ?? act.id} className="itinerary-card">
              <div className="itinerary-info">
                <h3>{act.nombre}</h3>
                <p>
                  Start: {act.horaInicio || "—"}
                  {act.duracionMinutos ? ` · Duration: ${act.duracionMinutos} min` : ""}
                </p>
                <p>
                  Coords: {act.latitud}, {act.longitud}
                </p>
              </div>
              <button
                onClick={() => handleDeleteActivity(act.paradaID)}
                className="btn-delete"
                title="Delete activity"
              >
                🗑️
              </button>
            </div>
          ))
        )}
      </div>
    </section>
  );
}

export default CreateActivityTab;