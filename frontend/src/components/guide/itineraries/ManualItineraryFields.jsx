import Input from "../../ui/Input";
import SelectedStopsOrderList from "./SelectedStopsOrderList";
import { getStopId, getStopName } from "./itineraryFormHelpers";

function ManualItineraryFields({
    formState,
    onFieldChange,
    availableStops,
    saving,
    onToggleStop,
    onMoveStop,
    onSetStopPosition,
}) {
    return (
        <>
            <Input
                label="Itinerary Name"
                placeholder="Havana Adventure"
                value={formState.name}
                onChange={(e) => onFieldChange("name", e.target.value)}
                required
            />

            <Input
                label="Number of Activities"
                type="number"
                min="1"
                placeholder="5"
                value={formState.activitiesCount}
                onChange={(e) => onFieldChange("activitiesCount", e.target.value)}
                required
            />

            <Input
                label="Visits Proportion (%)"
                type="number"
                min="0"
                placeholder="40"
                value={formState.visitsProportion}
                onChange={(e) => onFieldChange("visitsProportion", e.target.value)}
            />

            <Input
                label="Excursions Proportion (%)"
                type="number"
                min="0"
                placeholder="40"
                value={formState.excursionsProportion}
                onChange={(e) => onFieldChange("excursionsProportion", e.target.value)}
            />

            <Input
                label="Workshops Proportion (%)"
                type="number"
                min="0"
                placeholder="20"
                value={formState.workshopsProportion}
                onChange={(e) => onFieldChange("workshopsProportion", e.target.value)}
            />

            <Input
                label="Category Coverage (%)"
                type="number"
                min="0"
                max="100"
                placeholder="80"
                value={formState.categoryCoverage}
                onChange={(e) => onFieldChange("categoryCoverage", e.target.value)}
            />

            <div className="form-field">
                <label>Select Activities / Attractions</label>
                {availableStops.length === 0 ? (
                    <p className="mode-hint">No catalog stops available to select.</p>
                ) : (
                    <div className="checkbox-group">
                        {availableStops.map((stop) => {
                            const stopId = getStopId(stop);
                            const isSelected = formState.selectedStops.some(
                                (item) => getStopId(item) === stopId
                            );
                            return (
                                <label key={stopId} className="checkbox-item">
                                    <input
                                        type="checkbox"
                                        checked={isSelected}
                                        onChange={() => onToggleStop(stop)}
                                    />
                                    {getStopName(stop)}
                                </label>
                            );
                        })}
                    </div>
                )}
            </div>

            <SelectedStopsOrderList
                selectedStops={formState.selectedStops}
                saving={saving}
                onMoveStop={onMoveStop}
                onSetStopPosition={onSetStopPosition}
                onToggleStop={onToggleStop}
            />
        </>
    );
}

export default ManualItineraryFields;