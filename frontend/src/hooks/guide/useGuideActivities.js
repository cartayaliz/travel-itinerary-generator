import { useEffect, useState } from "react";
import { useActivityCategories } from "./useActivityCategories";
import {
  crearParada,
  eliminarParada,
  getParadas,
} from "../../services/paradasService";

export const TIPO_PARADA = {
  ATRACCION: 1,
  ACTIVIDAD: 2,
};

export const TIPO_ACTIVIDAD = {
  VISITA: 1,
  EXCURSION: 2,
  TALLER: 3,
};

function normalizarTimeOnly(hora) {
  if (!hora) return null;
  const trimmed = String(hora).trim();
  if (!trimmed) return null;
  if (/^\d{2}:\d{2}$/.test(trimmed)) return `${trimmed}:00`;
  if (/^\d{2}:\d{2}:\d{2}$/.test(trimmed)) return trimmed;
  return trimmed;
}

function normalizarTextoOpcional(valor) {
  if (valor == null) return null;
  const trimmed = String(valor).trim();
  return trimmed.length > 0 ? trimmed : null;
}

function normalizarTipoActividad(valor) {
  if (valor === "" || valor == null) return null;
  const trimmed = String(valor).trim();
  return trimmed.length > 0 ? trimmed : null;
}

function normalizarEnteroOpcional(valor) {
  if (valor === "" || valor == null) return null;
  const parsed = Number(valor);
  return Number.isInteger(parsed) ? parsed : null;
}

function obtenerGuiaIdAutenticado() {
  const guideId = Number(sessionStorage.getItem("usuarioID"));
  if (!Number.isInteger(guideId) || guideId <= 0) {
    throw new Error("No se encontró el ID del guía. Inicia sesión nuevamente.");
  }
  return guideId;
}

/**
 * Obtiene las paradas (actividades y atracciones) pertenecientes al guía autenticado.
 */
async function consultarActividades() {
  const guideId = obtenerGuiaIdAutenticado();
  const paradas = await getParadas();

  if (!Array.isArray(paradas)) {
    throw new Error("La respuesta del servidor no es válida.");
  }

  return paradas
    .filter(
      (parada) =>
        Number(parada.guiaID ?? parada.GuiaID) === guideId &&
        (Number(parada.tipoParada ?? parada.TipoParada) === TIPO_PARADA.ACTIVIDAD ||
          Number(parada.tipoParada ?? parada.TipoParada) === TIPO_PARADA.ATRACCION)
    )
    .sort((a, b) =>
      String(a.horaInicio ?? a.HoraInicio ?? "").localeCompare(
        String(b.horaInicio ?? b.HoraInicio ?? "")
      )
    );
}

/**
 * Gestiona los datos y operaciones de actividades y atracciones del guía.
 */
export function useGuideActivities() {
  const [activities, setActivities] = useState([]);
  const {
    categories,
    loading: categoriesLoading,
    error: categoriesError,
  } = useActivityCategories();

  const [loading, setLoading] = useState(true);
  const [saving, setSaving] = useState(false);
  const [deletingId, setDeletingId] = useState(null);

  const [error, setError] = useState("");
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

    return () => {
      active = false;
    };
  }, []);

  async function refresh() {
    try {
      setActivities(await consultarActividades());
      return true;
    } catch (err) {
      setError(err.message || "No se pudo actualizar la lista.");
      return false;
    }
  }

  async function guardarParada(dto, mensajes) {
    setError("");
    setSuccess("");
    setSaving(true);

    try {
      const guideId = obtenerGuiaIdAutenticado();
      await crearParada({
        ...dto,
        GuiaID: guideId,
      });

      const updated = await refresh();
      setSuccess(updated ? mensajes.exito : mensajes.sinRefresco);
      return true;
    } catch (err) {
      setError(err.message || mensajes.error);
      return false;
    } finally {
      setSaving(false);
    }
  }

  /**
   * Crea una actividad (TipoParada = 2) para el guía actual.
   */
  async function createActivity(activity) {
    return guardarParada(
      {
        Nombre: activity.nombre,
        Latitud: Number(activity.latitud),
        Longitud: Number(activity.longitud),
        CategoriaID: Number(activity.categoriaId),
        TipoParada: TIPO_PARADA.ACTIVIDAD,
        HorarioApertura: null,
        HorarioCierre: null,
        TipoActividad: normalizarTipoActividad(activity.tipoActividad),
        NivelEsfuerzo: normalizarTextoOpcional(activity.nivelEsfuerzo),
        HoraInicio: normalizarTimeOnly(activity.horaInicio),
        DuracionMinutos: normalizarEnteroOpcional(activity.duracionMinutos),
      },
      {
        exito: "Activity created successfully!",
        sinRefresco: "Activity created, but the list could not be refreshed.",
        error: "Could not create activity.",
      }
    );
  }

  /**
   * Crea una atracción (TipoParada = 1) para el guía actual.
   */
  async function createAttraction(attraction) {
    return guardarParada(
      {
        Nombre: attraction.nombre,
        Latitud: Number(attraction.latitud),
        Longitud: Number(attraction.longitud),
        CategoriaID: Number(attraction.categoriaId),
        TipoParada: TIPO_PARADA.ATRACCION,
        HorarioApertura: normalizarTimeOnly(attraction.horarioApertura),
        HorarioCierre: normalizarTimeOnly(attraction.horarioCierre),
        TipoActividad: null,
        NivelEsfuerzo: null,
        HoraInicio: null,
        DuracionMinutos: null,
      },
      {
        exito: "Attraction created successfully!",
        sinRefresco: "Attraction created, but the list could not be refreshed.",
        error: "Could not create attraction.",
      }
    );
  }

  async function deleteActivity(id) {
    setError("");
    setSuccess("");
    setDeletingId(id);

    try {
      await eliminarParada(id);
      const updated = await refresh();
      setSuccess(
        updated
          ? "Item deleted successfully!"
          : "Item deleted, but the list could not be refreshed."
      );
      return true;
    } catch (err) {
      setError(err.message || "Could not delete item.");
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
    createAttraction,
    deleteActivity,
    refresh,
  };
}