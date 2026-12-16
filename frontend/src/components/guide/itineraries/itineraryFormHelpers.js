export const ACTIVITY_TYPES = [
    { label: "Visit", value: 1 },
    { label: "Excursion", value: 2 },
    { label: "Workshop", value: 3 },
];

export const EFFORT_LEVELS = [
    { label: "No maximum limit", value: "" },
    { label: "Low", value: 1 },
    { label: "Medium", value: 2 },
    { label: "High", value: 3 },
];

export function getStopId(stop) {
    return stop.paradaID ?? stop.ParadaID ?? stop.id;
}

export function getStopName(stop) {
    return stop.nombre ?? stop.Nombre ?? stop.titulo ?? `Stop #${getStopId(stop)}`;
}

export function parseOptionalEffort(raw) {
    if (raw === "" || raw == null) return null;
    const num = Number(raw);
    return Number.isInteger(num) ? num : raw;
}

export function parseOptionalInt(raw) {
    if (String(raw).trim() === "") return null;
    const parsed = Number(raw);
    return Number.isInteger(parsed) ? parsed : NaN;
}

export function normalizeTimeOnly(raw) {
    if (!raw || String(raw).trim() === "") return null;
    const value = String(raw).trim();
    return value.length === 5 ? `${value}:00` : value;
}

export function validateAndBuildAutoPayload(state) {
    const total = parseOptionalInt(state.totalCount);
    const minCoverage = parseOptionalInt(state.minCategoryCoverage);

    const selectedPackageIds = Array.isArray(state.selectedPackageIds)
        ? [...new Set(state.selectedPackageIds.map(Number))]
        : [];

    if (Number.isNaN(total) || total === null || total <= 0) {
        return { error: "Enter a valid total number of activities greater than 0." };
    }

    if (selectedPackageIds.length === 0) {
        return { error: "Select at least one package." };
    }

    if (
        selectedPackageIds.some(
            (id) => !Number.isInteger(id) || id <= 0
        )
    ) {
        return { error: "The selected packages contain invalid IDs." };
    }

    if (!Array.isArray(state.allowedActivityTypes) || state.allowedActivityTypes.length === 0) {
        return { error: "Select at least one allowed activity type." };
    }

    if (
        Number.isNaN(minCoverage) ||
        minCoverage === null ||
        minCoverage < 0 ||
        minCoverage > 100
    ) {
        return { error: "Minimum category coverage must be between 0 and 100." };
    }

    return {
        payload: {
            mode: "auto",
            cantidadTotal: total,
            tiposActividadPermitidos: state.allowedActivityTypes.map(Number),
            nivelEsfuerzoMaximo: parseOptionalEffort(state.maxEffortLevel),
            coberturaCategoriasMinima: minCoverage,
            horaInicio: normalizeTimeOnly(state.startTime),
            horarioCierre: normalizeTimeOnly(state.closingTime),
            PaquetesID: selectedPackageIds,
        },
    };
}

export function validateAndBuildManualPayload(state) {
    const trimmedName = state.name.trim();
    const count = Number(state.activitiesCount);

    if (!trimmedName || !String(state.activitiesCount).trim()) {
        return { error: "Please fill all fields." };
    }

    if (!Number.isInteger(count) || count <= 0) {
        return { error: "Enter a valid number of activities." };
    }

    const visits = parseOptionalInt(state.visitsProportion);
    const excursions = parseOptionalInt(state.excursionsProportion);
    const workshops = parseOptionalInt(state.workshopsProportion);
    const coverage = parseOptionalInt(state.categoryCoverage);

    if ([visits, excursions, workshops, coverage].some((val) => Number.isNaN(val))) {
        return { error: "All numeric parameters must be whole numbers." };
    }

    if ([visits, excursions, workshops].some((val) => val !== null && val < 0)) {
        return { error: "Activity proportions cannot be negative." };
    }

    if (coverage !== null && (coverage < 0 || coverage > 100)) {
        return { error: "Category coverage must be between 0 and 100." };
    }

    const orderedStops = state.selectedStops.map((stop, idx) => ({
        ...stop,
        orden: idx + 1,
    }));

    return {
        payload: {
            mode: "manual",
            nombre: trimmedName,
            cantidadActividades: count,
            proporcionVisitas: visits,
            proporcionExcursiones: excursions,
            proporcionTalleres: workshops,
            coberturaCategorias: coverage,
            selectedStops: orderedStops,
        },
    };
}
