
import Select from "../ui/Select";
import Button from "../ui/Button";
import Input from "../ui/Input";
import Alerts from "../ui/Alerts";

import { useModificationRequest } from "../../hooks/tourist/useModificationRequest";
const TEXTO_ESTADO = { 1: "Pending", 2: "Approved", 3: "Rejected" };

/**
 * Presenta el formulario y el historial de solicitudes del turista.*
 */
function Request({ onCancel }) {
    const {
        itineraries,
        requests,
        itineraryID,
        reason,
        loading,
        submitting,
        error,
        success,
        changeItinerary,
        changeReason,
        submitRequest,
    } = useModificationRequest();

    const itineraryNames = Object.fromEntries(
        itineraries.map(({ itinerarioID, nombre }) => [itinerarioID, nombre])
    );

    const options = [
        { value: "", label: "-- Select an itinerary --" },
        ...itineraries.map((itinerary) => ({
            value: String(itinerary.itinerarioID),
            label: itinerary.nombre,
        })),
    ];

    return (
        <div className="form-container">
            <h3>Request Itinerary Modification</h3>

            <Alerts mensaje={error} />
            <Alerts mensaje={success} tipo="exito" />

            {loading ? (
                <p>Loading your itineraries...</p>
            ) : itineraries.length === 0 ? (
                <p>You have no itineraries assigned yet.</p>
            ) : (
                <form onSubmit={(event) => {
                    event.preventDefault();
                    submitRequest();
                }}>
                    <Select
                        label="Which itinerary do you want to change?"
                        value={itineraryID}
                        onChange={(event) => changeItinerary(event.target.value)}
                        options={options}
                        required
                    />

                    <Input
                        label="Reason for change"
                        placeholder="I feel too tired for this activity..."
                        value={reason}
                        onChange={(event) => changeReason(event.target.value)}
                        required
                    />

                    <div style={{ display: "flex", gap: "1rem", marginTop: "1rem" }}>
                        <Button
                            type="submit"
                            texto={submitting ? "Sending..." : "Send Request"}
                            disabled={submitting}
                        />

                        <Button texto="Cancel" onClick={onCancel} />
                    </div>
                </form>
            )}

            {requests.length > 0 && (
                <div style={{ marginTop: "2rem" }}>
                    <h4>My requests</h4>

                    <ul>
                        {requests.map((request) => (
                            <li key={request.modificacionID}>
                                <strong>
                                    {itineraryNames[request.itinerarioID]
                                        ?? `Itinerary #${request.itinerarioID}`}
                                </strong>

                                {" — status: "}
                                {TEXTO_ESTADO[request.estado] ?? request.estado}.
                                {" · sent "}
                                {new Date(request.fechaSolicitud).toLocaleDateString()}

                                {request.fechaRespuesta && (
                                    <>
                                        {" · answered "}
                                        {new Date(request.fechaRespuesta).toLocaleDateString()}
                                    </>
                                )}

                                {request.resultado && (
                                    <div><small>{request.resultado}</small></div>
                                )}
                            </li>
                        ))}
                    </ul>
                </div>
            )}
        </div>
    );
}

export default Request;
