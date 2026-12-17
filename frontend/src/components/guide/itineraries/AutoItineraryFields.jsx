import Input from "../../ui/Input";
import { ACTIVITY_TYPES, EFFORT_LEVELS } from "./itineraryFormHelpers";

function AutoItineraryFields({
    formState,
    onFieldChange,
    onToggleActivityType,
    availablePackages = [],
    onTogglePackage,
}) {
    function getPackageId(pkg) {
        return Number(pkg.paqueteID ?? pkg.PaqueteID ?? pkg.id);
    }

    function getPackageName(pkg) {
        return (
            pkg.nombrePaquete ??
            pkg.NombrePaquete ??
            pkg.nombre ??
            pkg.Nombre ??
            `Package #${getPackageId(pkg)}`
        );
    }

    return (
        <>
            <Input
                label="Total Activities"
                type="number"
                min="1"
                placeholder="5"
                value={formState.totalCount}
                onChange={(e) => onFieldChange("totalCount", e.target.value)}
                required
            />

            <div className="form-field">
                <label>Packages</label>

                {availablePackages.length === 0 ? (
                    <p>No packages available.</p>
                ) : (
                    <div className="checkbox-group">
                        {availablePackages.map((pkg) => {
                            const packageId = getPackageId(pkg);

                            if (!Number.isInteger(packageId) || packageId <= 0) {
                                return null;
                            }

                            const checked =
                                formState.selectedPackageIds.includes(packageId);

                            return (
                                <label
                                    key={packageId}
                                    className="checkbox-item"
                                >
                                    <input
                                        type="checkbox"
                                        checked={checked}
                                        onChange={() => onTogglePackage(packageId)}
                                    />
                                    {getPackageName(pkg)}
                                </label>
                            );
                        })}
                    </div>
                )}
            </div>

            <div className="form-field">
                <label>Allowed Activity Types</label>

                <div className="checkbox-group">
                    {ACTIVITY_TYPES.map((item) => {
                        const checked = formState.allowedActivityTypes.includes(
                            item.value
                        );

                        return (
                            <label key={item.value} className="checkbox-item">
                                <input
                                    type="checkbox"
                                    checked={checked}
                                    onChange={() => onToggleActivityType(item.value)}
                                />
                                {item.label}
                            </label>
                        );
                    })}
                </div>
            </div>

            <div className="form-field">
                <label htmlFor="max-effort">Maximum Effort Level</label>

                <select
                    id="max-effort"
                    value={formState.maxEffortLevel}
                    onChange={(e) =>
                        onFieldChange("maxEffortLevel", e.target.value)
                    }
                >
                    {EFFORT_LEVELS.map((level) => (
                        <option
                            key={String(level.value)}
                            value={level.value}
                        >
                            {level.label}
                        </option>
                    ))}
                </select>
            </div>

            <Input
                label="Minimum Category Coverage (%)"
                type="number"
                min="0"
                max="100"
                placeholder="0"
                value={formState.minCategoryCoverage}
                onChange={(e) =>
                    onFieldChange("minCategoryCoverage", e.target.value)
                }
                required
            />

            <Input
                label="Start Time"
                type="time"
                value={formState.startTime}
                onChange={(e) => onFieldChange("startTime", e.target.value)}
            />

            <Input
                label="Closing Time"
                type="time"
                value={formState.closingTime}
                onChange={(e) => onFieldChange("closingTime", e.target.value)}
            />
        </>
    );
}

export default AutoItineraryFields;
