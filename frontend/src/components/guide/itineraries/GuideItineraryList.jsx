import Button from "../../ui/Button";

/**
 * Muestra los parámetros almacenados junto al itinerario.
 */
function ItineraryParameters({ itinerary }) {
    const total =
        itinerary.cantidadActividades ?? itinerary.CantidadActividades;
    const visits =
        itinerary.proporcionVisitas ?? itinerary.ProporcionVisitas;
    const excursions =
        itinerary.proporcionExcursiones ?? itinerary.ProporcionExcursiones;
    const workshops =
        itinerary.proporcionTalleres ?? itinerary.ProporcionTalleres;
    const coverage =
        itinerary.coberturaCategorias ?? itinerary.CoberturaCategorias;

    const hasAnyParam = [total, visits, excursions, workshops, coverage].some(
        (value) => value != null
    );

    if (!hasAnyParam) {
        return null;
    }

    return (
        <div className="itinerary-params">
            <p>
                <strong>Activities target:</strong> {total ?? "—"}
                {" · "}
                <strong>Category coverage:</strong>{" "}
                {coverage != null ? `${coverage}%` : "—"}
            </p>
            <p>
                <strong>Mix (Visits / Excursions / Workshops):</strong>{" "}
                {visits ?? "—"} / {excursions ?? "—"} / {workshops ?? "—"}
            </p>
        </div>
    );
}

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
                const id = itinerary.itinerarioID ?? itinerary.ItinerarioID;
                const guideId = itinerary.guiaID ?? itinerary.GuiaID;
                const name = itinerary.nombre ?? itinerary.Nombre;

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
                            <h3>{name}</h3>

                            {showGuide && (
                                <p>
                                    Guide: <strong>{guideName}</strong>
                                </p>
                            )}

                            <ItineraryParameters itinerary={itinerary} />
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