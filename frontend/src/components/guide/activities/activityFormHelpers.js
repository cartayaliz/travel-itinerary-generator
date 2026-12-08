import { TIPO_ACTIVIDAD, TIPO_PARADA } from "../../../hooks/guide/useGuideActivities";

export const EMPTY_FORM = {
    nombre: "",
    latitud: "",
    longitud: "",
    categoriaId: "",
    tipoActividad: "",
    nivelEsfuerzo: "",
    horaInicio: "",
    horaFin: "",
    horarioApertura: "",
    horarioCierre: "",
};

export const ACTIVITY_TYPE_OPTIONS = [
    { value: "Visita", label: `Visita (${TIPO_ACTIVIDAD.VISITA})` },
    { value: "Excursion", label: `Excursion (${TIPO_ACTIVIDAD.EXCURSION})` },
    { value: "Taller", label: `Taller (${TIPO_ACTIVIDAD.TALLER})` },
];

export const EFFORT_LEVEL_OPTIONS = [
    { value: "Bajo", label: "Low" },
    { value: "Medio", label: "Medium" },
    { value: "Alto", label: "High" },
];

export function parseMinutes(timeStr) {
    const [hours, minutes] = timeStr.split(":").map(Number);
    return hours * 60 + minutes;
}

export function validateAndBuildStopPayload({
    form,
    isAttraction,
    stopType,
    categories,
    categoriesLoading,
    categoriesError,
}) {
    if (categoriesLoading || categoriesError || categories.length === 0) {
        return { error: "Categories are not available. Please try again later." };
    }

    const {
        nombre,
        latitud,
        longitud,
        categoriaId,
        tipoActividad,
        nivelEsfuerzo,
        horaInicio,
        horaFin,
        horarioApertura,
        horarioCierre,
    } = form;

    if (!nombre.trim()) {
        return {
            error: isAttraction
                ? "Please enter an attraction name."
                : "Please enter an activity name.",
        };
    }

    if (!latitud.trim() || !longitud.trim()) {
        return { error: "Please enter both geographic coordinates." };
    }

    const latitude = Number(latitud);
    const longitude = Number(longitud);
    const category = Number(categoriaId);

    if (
        !Number.isFinite(latitude)
        || latitude < -90
        || latitude > 90
        || !Number.isFinite(longitude)
        || longitude < -180
        || longitude > 180
    ) {
        return { error: "Please enter valid geographic coordinates." };
    }

    if (!categories.some((item) => item.categoriaID === category)) {
        return { error: "Please select a valid category." };
    }

    const basePayload = {
        nombre: nombre.trim(),
        latitud: latitude,
        longitud: longitude,
        categoriaId: category,
        tipoParada: Number(stopType),
    };

    if (isAttraction) {
        if (!horarioApertura || !horarioCierre) {
            return { error: "Please select both opening and closing times." };
        }

        if (parseMinutes(horarioCierre) <= parseMinutes(horarioApertura)) {
            return { error: "Closing time must be later than opening time." };
        }

        return {
            payload: {
                ...basePayload,
                horarioApertura,
                horarioCierre,
            },
        };
    }

    if (!tipoActividad.trim()) {
        return { error: "Please select an activity type." };
    }

    if (!nivelEsfuerzo.trim()) {
        return { error: "Please select an effort level." };
    }

    if (!horaInicio || !horaFin) {
        return { error: "Please select both start and end times." };
    }

    const duration = parseMinutes(horaFin) - parseMinutes(horaInicio);

    if (duration <= 0) {
        return { error: "End time must be later than start time." };
    }

    return {
        payload: {
            ...basePayload,
            tipoActividad: tipoActividad.trim(),
            nivelEsfuerzo: nivelEsfuerzo.trim(),
            horaInicio,
            duracionMinutos: duration,
        },
    };
}