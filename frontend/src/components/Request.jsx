import { useEffect, useState } from "react";
import Select from "./Select";
import Button from "./Button";
import Input from "./Input";
import Alerts from "./Alerts";
import { obtenerMisItinerarios, obtenerMisSolicitudes, solicitarModificacion } from "../services/turistaService";
const TEXTO_ESTADO = { 1: "Pending", 2: "Approved", 3: "Rejected" };
function Request({ onCancel }) {
    const [itinerarios, setItinerarios] = useState([]);
    const [solicitudes, setSolicitudes] = useState([]);
    const [itinerarioID, setItinerarioID] = useState("");
    const [loading, setLoading] = useState(true);
    const [enviando, setEnviando] = useState(false);
    const [reason, setReason] = useState("");
    const [mensajeError, setMensajeError] = useState("");
    const [successMessage, setSuccessMessage] = useState("");
    const cargarDatos = async () => {
        try {
            const [misItinerarios, misSolicitudes] = await Promise.all([
                obtenerMisItinerarios(),
                obtenerMisSolicitudes(),
            ]);
            setItinerarios(misItinerarios);
            setSolicitudes(misSolicitudes);
        } catch (err) {
            setMensajeError(err.message);
        } finally {
            setLoading(false);
        }
    };

    useEffect(() => { cargarDatos(); }, []);

    const nombreItinerario = (id) =>
        itinerarios.find((it) => it.itinerarioID === id)?.nombre ?? `Itinerary #${id}`;

    const handleSubmit = async (e) => {
        e.preventDefault();
        setMensajeError("");
        setSuccessMessage("");
        if (itinerarioID === "") {
            setMensajeError("Please select the itinerary you want to change");
            return;
        }
        if (reason.trim() === "") {
            setMensajeError("Please explain why you want to change this activity");
            return;
        }

        setEnviando(true);
        try {
            await solicitarModificacion({ itinerarioID: Number(itinerarioID), motivo: reason.trim() });
            setSuccessMessage("Your request has been sent to your guide.");
            setReason("");
            setItinerarioID("");
            await cargarDatos();
        } catch (err) {
            setMensajeError(err.message);
        } finally {
            setEnviando(false);
        }
    };

    return (
        <div className="form-container" >
            <h3>Request Itinerary Modification</h3>

            {mensajeError && <Alerts mensaje={mensajeError} />}
            {successMessage && <Alerts mensaje={successMessage} tipo="exito" />}
            {loading ? (
                <p>Loading your itineraries...</p>
            ) : itinerarios.length === 0 ? (
                <p>You have no itineraries assigned yet.</p>
            ) : (
                <form onSubmit={handleSubmit}>
                    <Select
                        label="Which itinerary do you want to change?"
                        value={itinerarioID}
                        onChange={(e) => setItinerarioID(e.target.value)}
                        options={[
                            { value: "", label: "-- Select an itinerary --" },
                            ...itinerarios.map((it) => ({
                                value: String(it.itinerarioID),
                                label: it.nombre,
                            })),
                        ]}
                    />
                    <Input
                        label="Reason for change"
                        placeholder="I feel too tired for this activity..."
                        value={reason}
                        onChange={(e) => setReason(e.target.value)}
                    />

                    <div style={{ display: "flex", gap: "1rem", marginTop: "1rem" }}>
                        <Button type="submit" texto="Send Request" />
                        <Button texto="Cancel" onClick={onCancel} />
                    </div>
                </form>)}
            {solicitudes.length > 0 && (
                <div style={{ marginTop: "2rem" }}>
                    <h4>My requests</h4>
                    <ul>
                        {solicitudes.map((s) => (
                            <li key={s.modificacionID}>
                                <strong>{nombreItinerario(s.itinerarioID)}</strong> — status: {TEXTO_ESTADO[s.estado] ?? s.estado}
                                {" · "}sent {new Date(s.fechaSolicitud).toLocaleDateString()}
                                {s.fechaRespuesta && ` · answered ${new Date(s.fechaRespuesta).toLocaleDateString()}`}
                                {s.resultado && <div><small>{s.resultado}</small></div>}
                            </li>
                        ))}
                    </ul>
                </div>
            )}
        </div>
    );
}
export default Request;