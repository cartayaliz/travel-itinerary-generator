import Button from "../ui/Button";
import { useGuideModificationRequests } from "../../hooks/guide/useGuideModificationRequests";

const ESTADO_LABELS = {
    1: "Pendiente",
    2: "Aprobada",
    3: "Rechazada",
    Pendiente: "Pendiente",
    Aprobada: "Aprobada",
    Rechazada: "Rechazada",
    Pending: "Pendiente",
    Approved: "Aprobada",
    Rejected: "Rechazada",
};

function formatDate(value) {
    if (!value) return "—";
    const parsed = new Date(value);
    return Number.isNaN(parsed.getTime()) ? "—" : parsed.toLocaleString();
}

function formatEstado(value) {
    if (value == null || value === "") return "—";
    return ESTADO_LABELS[value] ?? ESTADO_LABELS[Number(value)] ?? String(value);
}

function isEstado(value, numericValue, name) {
    if (value === numericValue || value === name) return true;

    const normalized = String(value ?? "").trim().toLowerCase();
    return normalized === String(numericValue) || normalized === name.toLowerCase();
}

function getRequestId(request, index) {
    return getModificacionId(request) ?? index;
}

function getModificacionId(request) {
    return (
        request.modificacionID ??
        request.ModificacionID ??
        request.modificacionId ??
        request.Id ??
        request.id
    );
}

function getItineraryName(request) {
    return (
        request.itinerarioNombre ??
        request.ItinerarioNombre ??
        request.itinerarioName ??
        request.nombreItinerario ??
        request.itinerario?.nombre ??
        request.itinerario?.Nombre ??
        null
    );
}

function getTouristUserName(request) {
    return (
        request.turistaUserName ??
        request.TuristaUserName ??
        request.turistaUsername ??
        request.turista?.userName ??
        request.turista?.UserName ??
        null
    );
}

function getRequestReason(request) {
    return (
        request.resultado ??
        request.Resultado ??
        request.motivo ??
        request.Motivo ??
        request.reason ??
        ""
    );
}

function getRequestStatus(request) {
    return request.estado ?? request.Estado ?? request.status;
}

function getRequestedAt(request) {
    return request.fechaSolicitud ?? request.FechaSolicitud ?? request.requestedAt;
}

function getAnsweredAt(request) {
    return request.fechaRespuesta ?? request.FechaRespuesta ?? request.answeredAt;
}

/**
 * Panel lateral con las solicitudes de modificación enviadas por turistas.
 */
function ModificationRequestsPanel({ onClose }) {
    const {
        requests,
        loading,
        error,
        respondingId,
        refresh,
        respondToRequest,
    } = useGuideModificationRequests();

    return (
        <div
            role="dialog"
            aria-modal="true"
            aria-labelledby="modification-requests-title"
            style={{
                position: "fixed",
                inset: 0,
                zIndex: 1000,
                background: "rgba(0, 0, 0, 0.45)",
                display: "flex",
                justifyContent: "flex-end",
            }}
        >
            <section
                className="dashboard-sidebar"
                style={{
                    width: "min(460px, 100vw)",
                    height: "100%",
                    overflowY: "auto",
                    background: "#fff",
                    color: "#111",
                    padding: "1.25rem",
                    boxShadow: "-4px 0 18px rgba(0, 0, 0, 0.25)",
                }}
            >
                <header
                    style={{
                        display: "flex",
                        alignItems: "center",
                        justifyContent: "space-between",
                        gap: "1rem",
                        marginBottom: "1rem",
                    }}
                >
                    <h3 id="modification-requests-title" style={{ margin: 0 }}>
                        Solicitudes de modificación
                    </h3>
                    <Button texto="Cerrar" onClick={onClose} />
                </header>

                <p className="mode-hint">
                    Solicitudes hechas por turistas sobre tus itinerarios.
                </p>

                <div style={{ margin: "1rem 0" }}>
                    <Button
                        texto={loading ? "Cargando..." : "Actualizar"}
                        onClick={refresh}
                        disabled={loading}
                    />
                </div>

                {error && (
                    <div className="alert-mensaje alert-error" role="alert">
                        {error}
                    </div>
                )}

                {loading ? (
                    <p>Cargando solicitudes...</p>
                ) : requests.length === 0 && !error ? (
                    <p>No hay solicitudes de modificación por revisar.</p>
                ) : (
                    <ul style={{ listStyle: "none", padding: 0, margin: 0 }}>
                        {requests.map((request, index) => {
                            const itineraryName = getItineraryName(request);
                            const touristUserName = getTouristUserName(request);
                            const reason = getRequestReason(request);
                            const answeredAt = getAnsweredAt(request);
                            const requestID = getModificacionId(request);
                            const numericRequestID = Number(requestID);
                            const canRespond =
                                Number.isInteger(numericRequestID) &&
                                numericRequestID > 0;
                            const isResponding =
                                respondingId != null &&
                                String(respondingId) === String(requestID);
                            const requestStatus = getRequestStatus(request);
                            const isAprobada = isEstado(requestStatus, 2, "Aprobada");
                            const isRechazada = isEstado(requestStatus, 3, "Rechazada");

                            return (
                                <li
                                    key={getRequestId(request, index)}
                                    style={{
                                        border: "1px solid #ddd",
                                        borderRadius: "8px",
                                        padding: "0.85rem",
                                        marginBottom: "0.75rem",
                                    }}
                                >
                                    <div
                                        style={{
                                            display: "flex",
                                            justifyContent: "space-between",
                                            gap: "0.75rem",
                                            marginBottom: "0.4rem",
                                        }}
                                    >
                                        <strong>
                                            {itineraryName
                                                ? itineraryName
                                                : "Itinerario"}
                                        </strong>
                                        <span>{formatEstado(requestStatus)}</span>
                                    </div>

                                    {touristUserName != null && (
                                        <p style={{ margin: "0.25rem 0" }}>
                                            Turista: <strong>@{touristUserName}</strong>
                                        </p>
                                    )}

                                    {reason && (
                                        <p style={{ margin: "0.45rem 0", whiteSpace: "pre-wrap" }}>
                                            {reason}
                                        </p>
                                    )}

                                    <small>
                                        Enviada: {formatDate(getRequestedAt(request))}
                                        {answeredAt
                                            ? ` · Respondida: ${formatDate(answeredAt)}`
                                            : ""}
                                    </small>

                                    {(request.guiaID ?? request.GuiaID) != null && (
                                        <div>
                                            <small>
                                                Guía de apoyo: #
                                                {request.guiaID ?? request.GuiaID}
                                            </small>
                                        </div>
                                    )}

                                    <div
                                        style={{
                                            display: "flex",
                                            gap: "0.5rem",
                                            marginTop: "0.85rem",
                                            flexWrap: "wrap",
                                        }}
                                    >
                                        <Button
                                            texto={isResponding ? "Guardando..." : "Aprobar"}
                                            disabled={
                                                !canRespond || isResponding || isAprobada
                                            }
                                            onClick={() =>
                                                respondToRequest(numericRequestID, 2)
                                            }
                                        />
                                        <Button
                                            texto={isResponding ? "Guardando..." : "Rechazar"}
                                            className="btn-delete"
                                            disabled={
                                                !canRespond || isResponding || isRechazada
                                            }
                                            onClick={() =>
                                                respondToRequest(numericRequestID, 3)
                                            }
                                        />
                                    </div>
                                </li>
                            );
                        })}
                    </ul>
                )}
            </section>
        </div>
    );
}

export default ModificationRequestsPanel;
