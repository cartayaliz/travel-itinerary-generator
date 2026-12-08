
import Button from "../../ui/Button";

/**
 * Presenta una lista de itinerarios del área del guía.
 *
 * Permite mostrar opcionalmente el nombre del guía propietario.
 */
function GuideItineraryList({
    itineraries = [],
    loading,
    emptyMessage,
    showGuide = false,
    onViewDetails,
}) {
    if (loading) {
        return <p>Loading itineraries...</p>;
    }

    if (itineraries.length === 0) {
        return <p>{emptyMessage}</p>;
    }

    return (
        <div className="itinerary-list">
            {itineraries.map((itinerary) => {
                const id = itinerary.itinerarioID;
                const guideId = itinerary.guiaID ?? itinerary.GuiaID;

                const guideName =
                    itinerary.nombreGuia
                    ?? itinerary.NombreGuia
                    ?? (guideId ? `Guide #${guideId}` : "Unknown Guide");

                return (
                    <article
                        key={id}
                        className="itinerary-card"
                    >
                        <div className="itinerary-info">
                            <h3>{itinerary.nombre}</h3>

                            {showGuide && (
                                <p>
                                    Guide: <strong>{guideName}</strong>
                                </p>
                            )}

                            <p>
                                Activities:{" "}
                                {itinerary.cantidadActividades ?? 0}
                            </p>
                        </div>

                        <Button
                            texto="View details"
                            onClick={() => onViewDetails(id)}
                        />
                    </article>
                );
            })}
        </div>
    );
}

export default GuideItineraryList;
