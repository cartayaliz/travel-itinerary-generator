
import { useEffect, useState } from "react";

import {
    crearParada,
    eliminarParada,
    getParadas,
} from "../../services/paradasService";
import { obtenerCategorias } from "../../services/categoriasService";

const TIPO_ACTIVIDAD = 2;

/**
 * Obtiene las actividades pertenecientes al guía autenticado.
 */
async function consultarActividades() {
    const guideId = Number(localStorage.getItem("usuarioID"));

    if (!Number.isInteger(guideId) || guideId <= 0) {
        throw new Error("No se encontró el ID del guía. Inicia sesión nuevamente.");
    }

    const paradas = await getParadas();

    if (!Array.isArray(paradas)) {
        throw new Error("La respuesta del servidor no es válida.");
    }

    return paradas
        .filter((parada) => (
            Number(parada.guiaID) === guideId
            && (
                Number(parada.tipoParada) === TIPO_ACTIVIDAD
                || parada.horaInicio != null
            )
        ))
        .sort((a, b) => (
            (a.horaInicio || "").localeCompare(b.horaInicio || "")
        ));
}

/**
 * Gestiona los datos y operaciones de las actividades del guía.
 */
export function useGuideActivities() {
    const [activities, setActivities] = useState([]);
    const [categories, setCategories] = useState([]);

    const [loading, setLoading] = useState(true);
    const [categoriesLoading, setCategoriesLoading] = useState(true);
    const [saving, setSaving] = useState(false);
    const [deletingId, setDeletingId] = useState(null);

    const [error, setError] = useState("");
    const [categoriesError, setCategoriesError] = useState("");
    const [success, setSuccess] = useState("");

    useEffect(() => {
        let active = true;

        consultarActividades()
            .then((data) => {
                if (active) setActivities(data);
            })
            .catch((err) => {
                if (active) setError(err.message);
            })
            .finally(() => {
                if (active) setLoading(false);
            });

        obtenerCategorias()
            .then((data) => {
                if (active) setCategories(data);
            })
            .catch((err) => {
                if (active) {
                    setCategoriesError(
                        err.message || "Could not load categories."
                    );
                }
            })
            .finally(() => {
                if (active) setCategoriesLoading(false);
            });

        return () => {
            active = false;
        };
    }, []);

    /**
     * Actualiza el listado después de una operación.
     */
    async function refresh() {
        try {
            setActivities(await consultarActividades());
            return true;
        } catch (err) {
            setError(err.message || "No se pudo actualizar la lista.");
            return false;
        }
    }

    /**
     * Crea una actividad para el guía actual.
     */
    async function createActivity(activity) {
        setError("");
        setSuccess("");
        setSaving(true);

        try {
            const guideId = Number(localStorage.getItem("usuarioID"));

            if (!Number.isInteger(guideId) || guideId <= 0) {
                throw new Error("No se encontró el ID del guía.");
            }

            await crearParada({
                Nombre: activity.nombre,
                Latitud: activity.latitud,
                Longitud: activity.longitud,
                CategoriaID: activity.categoriaId,
                GuiaID: guideId,
                TipoParada: TIPO_ACTIVIDAD,
                HoraInicio: `${activity.horaInicio}:00`,
                DuracionMinutos: activity.duracionMinutos,
                HorarioApertura: null,
                HorarioCierre: null,
                TipoActividad: null,
                NivelEsfuerzo: null,
            });

            const updated = await refresh();

            setSuccess(
                updated
                    ? "Activity created successfully!"
                    : "Activity created, but the list could not be refreshed."
            );

            return true;
        } catch (err) {
            setError(err.message || "Could not create activity.");
            return false;
        } finally {
            setSaving(false);
        }
    }

    /**
     * Elimina una actividad y actualiza el listado.
     */
    async function deleteActivity(id) {
        setError("");
        setSuccess("");
        setDeletingId(id);

        try {
            await eliminarParada(id);

            const updated = await refresh();

            setSuccess(
                updated
                    ? "Activity deleted successfully!"
                    : "Activity deleted, but the list could not be refreshed."
            );

            return true;
        } catch (err) {
            setError(err.message || "Could not delete activity.");
            return false;
        } finally {
            setDeletingId(null);
        }
    }

    return {
        activities,
        categories,
        loading,
        categoriesLoading,
        saving,
        deletingId,
        error,
        categoriesError,
        success,
        createActivity,
        deleteActivity,
    };
}
