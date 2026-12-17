import { useState } from "react";
import Button from "../../ui/Button";
import ConfirmModal from "../../ui/ConfirmModal";
import Alerts from "../../ui/Alerts";
import { TIPO_PARADA } from "../../../hooks/guide/useGuideActivities";

function ActivityList({ activities = [], loading, deletingId, onDelete }) {
    const [stopToDelete, setStopToDelete] = useState(null);

    if (loading) {
        return <p>Loading stops...</p>;
    }

    if (activities.length === 0) {
        return <p>No activities or attractions registered yet.</p>;
    }

    return (
        <>
        <div className="itinerary-list">
            {activities.map((item) => {
                const stopId = item.paradaID ?? item.ParadaID;
                const stopType = Number(item.tipoParada ?? item.TipoParada);
                const isAttraction = stopType === TIPO_PARADA.ATRACCION;
                const isDeleting = deletingId === stopId;

                const nombre = item.nombre ?? item.Nombre;
                const horaInicio = item.horaInicio ?? item.HoraInicio;
                const duracion = item.duracionMinutos ?? item.DuracionMinutos;
                const tipoActividad = item.tipoActividad ?? item.TipoActividad;
                const nivelEsfuerzo = item.nivelEsfuerzo ?? item.NivelEsfuerzo;
                const apertura = item.horarioApertura ?? item.HorarioApertura;
                const cierre = item.horarioCierre ?? item.HorarioCierre;

                return (
                    <article
                        key={stopId}
                        className="itinerary-card"
                    >
                        <div className="itinerary-info">
                            <h3>
                                {nombre}{" "}
                                <span className="stop-badge">
                                    ({isAttraction ? "Attraction" : "Activity"})
                                </span>
                            </h3>

                            {isAttraction ? (
                                <p>
                                    Hours: {apertura?.slice(0, 5) || "—"}
                                    {" – "}
                                    {cierre?.slice(0, 5) || "—"}
                                </p>
                            ) : (
                                <p>
                                    Start: {horaInicio?.slice(0, 5) || "—"}
                                    {" · "}
                                    Duration: {duracion ?? "—"} min
                                    {tipoActividad ? ` · Type: ${tipoActividad}` : ""}
                                    {nivelEsfuerzo ? ` · Effort: ${nivelEsfuerzo}` : ""}
                                </p>
                            )}
                        </div>

                        <Button
                            texto={isDeleting ? "Deleting..." : "Delete"}
                            className="btn-delete"
                            disabled={isDeleting}
                            onClick={() => setStopToDelete(stopId)}
                        />
                    </article>
                );
            })}
        </div>
        {stopToDelete !== null && (
            <ConfirmModal
                title="¿Eliminar parada?"
                confirmText="Sí, eliminar"
                isDestructive={true}
                onCancel={() => setStopToDelete(null)}
                onConfirm={() => {
                    const id = stopToDelete;
                    setStopToDelete(null);
                    onDelete(id);
                }}
            >
                <Alerts
                    mensaje="Esta acción eliminará la parada permanentemente y no se puede deshacer."
                    tipo="danger"
                />
            </ConfirmModal>
        )}
    </>
    );
}

export default ActivityList;