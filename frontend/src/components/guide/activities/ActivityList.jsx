
import Button from "../../ui/Button";

/**
 * Muestra las actividades registradas y permite eliminarlas.
 *
 * @param {Object} props Datos y acciones de la lista.
 * @param {Array} props.activities Actividades registradas.
 * @param {boolean} props.loading Indica si se están cargando.
 * @param {number|null} props.deletingId ID de la actividad que se elimina.
 * @param {Function} props.onDelete Acción para eliminar una actividad.
 */
function ActivityList({ activities = [], loading, deletingId, onDelete }) {
    if (loading) {
        return <p>Loading activities...</p>;
    }

    if (activities.length === 0) {
        return <p>No activities registered yet.</p>;
    }

    return (
        <div className="itinerary-list">
            {activities.map((activity) => {
                const isDeleting = deletingId === activity.paradaID;

                return (
                    <article
                        key={activity.paradaID}
                        className="itinerary-card"
                    >
                        <div className="itinerary-info">
                            <h3>{activity.nombre}</h3>
                            <p>
                                Start: {activity.horaInicio?.slice(0, 5) || "—"}
                                {" · "}
                                Duration: {activity.duracionMinutos ?? "—"} min
                            </p>
                        </div>

                        <Button
                            texto={isDeleting ? "Deleting..." : "Delete"}
                            className="btn-delete"
                            disabled={isDeleting}
                            onClick={() => onDelete(activity.paradaID)}
                        />
                    </article>
                );
            })}
        </div>
    );
}

export default ActivityList;
