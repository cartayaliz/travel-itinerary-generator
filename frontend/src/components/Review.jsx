import { useEffect, useState } from "react";
import Select from "./Select";
import Button from "./Button";
import Input from "./Input";
import Alerts from "./Alerts";
import { obtenerMisItinerarios } from "../services/turistaService";
import {
  obtenerMisVisitas,
  obtenerMisValoraciones,
  valorarVisita,
  esVisitaCompletada,
} from "../services/turistaService";

function Review({ onCancel }) {
  const [visitas, setVisitas] = useState([]);
  const [valoraciones, setValoraciones] = useState([]);
  const [visitaID, setVisitaID] = useState("");
  const [rating, setRating] = useState("5");
  const [comment, setComment] = useState("");
  const [successMessage, setSuccessMessage] = useState("");
  const [mensajeError, setMensajeError] = useState("");
  const [loading, setLoading] = useState(true);
  const [enviando, setEnviando] = useState(false);
  const [nombresParadas, setNombresParadas] = useState({});
  const cargarDatos = async () => {
    try {
      const [misVisitas, misValoraciones, obtenerMisItinerarios] = await Promise.all([
        obtenerMisVisitas(),
        obtenerMisValoraciones(),
      ]);
      //solo se pueden valorar visitas completadas (el backend también lo valida)
      setVisitas(misVisitas.filter(esVisitaCompletada));
      setValoraciones(misValoraciones);
      const nombres = {};
      misItinerarios.forEach((it) =>
        it.paradas.forEach(({ parada }) => { nombres[parada.paradaID] = parada.nombre; })
      );
      setNombresParadas(nombres);
    } catch (err) {
      setMensajeError(err.message);
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    cargarDatos();
  }, []);

  const yaValorada = (id) => valoraciones.some((v) => v.visitaID === id);

  const opcionesVisitas = [
    { value: "", label: "-- Select a visit --" },
    ...visitas.map((v) => ({
      value: String(v.visitaID),
      //Por ahora solo está el ID de la parada, falta conectar lo demás
      label: ` ${nombresParadas[v.paradaID] ?? `Stop #${v.paradaID}`} · ${new Date(v.fecha).toLocaleDateString()}${yaValorada(v.visitaID) ? " (already reviewed, will be updated)" : ""
        }`,
    })),
  ];

  const handleSubmit = async (e) => {
    e.preventDefault();
    setSuccessMessage("");
    setMensajeError("");

    if (visitaID === "") {
      setMensajeError("Please select the visit you want to review.");
      return;
    }
    if (comment.trim() === "") {
      setMensajeError("Please write a comment before submitting.");
      return;
    }

    setEnviando(true);
    try {
      await valorarVisita({
        visitaID: Number(visitaID),
        puntuacion: Number(rating),
        comentario: comment.trim(),
      });
      setSuccessMessage("Thank you! Your review has been submitted.");
      setComment("");
      setRating("5");
      setVisitaID("");
      await cargarDatos(); // refresca "ya valorada"
    } catch (err) {
      setMensajeError(err.message);
    } finally {
      setEnviando(false);
    }
  };
opcionesVisitas
  return (
    <div className="form-container">
      <h3>Leave a Review</h3>

      {mensajeError && <Alerts mensaje={mensajeError} />}
      {successMessage && <Alerts mensaje={successMessage} tipo="exito" />}

      {loading ? (
        <p>Loading your visits...</p>
      ) : visitas.length === 0 ? (
        <p>You have no completed visits to review yet.</p>
      ) : (
        <form onSubmit={handleSubmit}>
          <div className="form-group">
            <label> Visit: </label>
            <Select
              value={visitaID}
              onChange={(e) => {
                setVisitaID(e.target.value);
                setMensajeError("");
              }}
              options={opcionesVisitas}
            />
          </div>

          <div className="form-group">
            <label> Rating (1-5 Stars): </label>
            <Select
              value={rating}
              onChange={(e) => setRating(e.target.value)}
              options={[
                { value: "5", label: "⭐⭐⭐⭐⭐ (Excellent)" },
                { value: "4", label: "⭐⭐⭐⭐ (Very Good)" },
                { value: "3", label: "⭐⭐⭐ (Good)" },
                { value: "2", label: "⭐⭐ (Fair)" },
                { value: "1", label: "⭐ (Poor)" },
              ]}
            />
          </div>

          <Input
            label="Your Comment"
            placeholder="Tell us about your experience..."
            value={comment}
            onChange={(e) => {
              setComment(e.target.value);
              setMensajeError("");
            }}
          />
          <div style={{ marginTop: "1rem", display: "flex", gap: "1rem" }}>
            <Button type="submit" texto={enviando ? "Sending..." : "Submit Review"} />
            <Button texto="Cancel" onClick={onCancel} />
          </div>
        </form>
      )}

      {valoraciones.length > 0 && (
        <div style={{ marginTop: "2rem" }}>
          <h4>My reviews</h4>
          <ul>
            {valoraciones.map((v) => (
              <li key={v.valoracionID}>
                {"⭐".repeat(v.puntuacion)} — {v.comentario}{" "}
                <small>({new Date(v.fecha).toLocaleDateString()})</small>
              </li>
            ))}
          </ul>
        </div>
      )}
    </div>
  );
}

export default Review;
