import { getStopId, getStopName } from "./itineraryFormHelpers";

function SelectedStopsOrderList({
    selectedStops,
    saving,
    onMoveStop,
    onSetStopPosition,
    onToggleStop,
}) {
    if (selectedStops.length === 0) return null;

    return (
        <div className="form-field">
            <label>Itinerary Order ({selectedStops.length} selected)</label>
            <ol className="ordered-stops-list">
                {selectedStops.map((stop, index) => {
                    const stopId = getStopId(stop);
                    const stopName = getStopName(stop);

                    return (
                        <li
                            key={stopId}
                            className="ordered-stop-item"
                            style={{
                                display: "flex",
                                alignItems: "center",
                                gap: "0.5rem",
                                marginBottom: "0.4rem",
                            }}
                        >
                            <span>
                                <strong>#{index + 1}</strong> {stopName}
                            </span>

                            <select
                                value={index + 1}
                                aria-label={`Order for ${stopName}`}
                                onChange={(e) => onSetStopPosition(index, e.target.value)}
                            >
                                {selectedStops.map((_, posIdx) => (
                                    <option key={posIdx + 1} value={posIdx + 1}>
                                        #{posIdx + 1}
                                    </option>
                                ))}
                            </select>

                            <button
                                type="button"
                                disabled={index === 0 || saving}
                                onClick={() => onMoveStop(index, -1)}
                            >
                                ↑
                            </button>

                            <button
                                type="button"
                                disabled={index === selectedStops.length - 1 || saving}
                                onClick={() => onMoveStop(index, 1)}
                            >
                                ↓
                            </button>

                            <button
                                type="button"
                                disabled={saving}
                                onClick={() => onToggleStop(stop)}
                            >
                                Remove
                            </button>
                        </li>
                    );
                })}
            </ol>
        </div>
    );
}

export default SelectedStopsOrderList;