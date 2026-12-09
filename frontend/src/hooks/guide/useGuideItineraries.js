import { useEffect, useState } from "react";

import {
    crearItinerario,
    generarItinerarioAutomatico,
    obtenerMisItinerarios,
    obtenerItinerarioPorId,
    obtenerParadasDeItinerario,
    asignarParadasAItinerario,
} from "../../services/itinerarioService";
import {
    actualizarItinerario,
    reemplazarParadasItinerario,
} from "../../services/guideItineraryEditService";

const ORIGEN_ITINERARIO_MANUAL = 1;

/**
 * Obtiene los itinerarios del guía autenticado.
 */
async function consultarItinerarios() {
    const response = await obtenerMisItinerarios();

    if (!Array.isArray(response)) {
        throw new Error("La respuesta del servidor no es válida.");
    }

    return response;
}

function normalizarParametroEntero(valor) {
    if (valor === "" || valor == null) return null;
    const parsed = Number(valor);
    return Number.isInteger(parsed) ? parsed : null;
}

function extractItineraryId(item) {
    const rawId =
        item?.itinerarioID ??
        item?.ItinerarioID ??
        item?.itinerarioId ??
        item?.ItinerarioId ??
        item?.id ??
        item?.Id;
    const parsed = Number(rawId);
    return Number.isInteger(parsed) && parsed > 0 ? parsed : null;
}

function hasOwn(obj, field) {
    return Object.prototype.hasOwnProperty.call(obj ?? {}, field);
}

function getCurrentValue(source, fields, fallback = null) {
    for (const field of fields) {
        const value = source?.[field];
        if (value != null && value !== "") return value;
    }
    return fallback;
}

function readChange(changes, field, currentValue) {
    if (hasOwn(changes, field) && changes[field] !== undefined) {
        return changes[field];
    }
    return currentValue;
}

function normalizarEnteroOpcionalEstricto(valor, nombreCampo) {
    if (valor === "" || valor == null) return null;

    const parsed = Number(valor);
    if (!Number.isInteger(parsed)) {
        throw new Error(`${nombreCampo} debe ser un número entero.`);
    }

    return parsed;
}

function construirParadasDto(stops) {
    const ids = new Set();

    return stops.map((stop, index) => {
        const rawId =
            stop?.paradaID ??
            stop?.ParadaID ??
            stop?.paradaId ??
            stop?.id ??
            stop?.Id;
        const paradaID = Number(rawId);

        if (!Number.isInteger(paradaID) || paradaID <= 0) {
            throw new Error("Una de las paradas no tiene un identificador válido.");
        }

        if (ids.has(paradaID)) {
            throw new Error("No se puede repetir la misma parada en el itinerario.");
        }

        ids.add(paradaID);

        return {
            ParadaID: paradaID,
            Orden: index + 1,
        };
    });
}

async function resolveCreatedItineraryId(createdItinerary, itineraryName, guideId) {
    const candidate =
        createdItinerary?.data ??
        createdItinerary?.itinerario ??
        createdItinerary;
    const directId = extractItineraryId(candidate);
    if (directId) {
        return directId;
    }

    const list = await consultarItinerarios();
    const targetName = String(itineraryName ?? "").trim().toLowerCase();

    const matches = list.filter((item) => {
        const itemName = String(item?.nombre ?? item?.Nombre ?? "")
            .trim()
            .toLowerCase();
        const itemGuideId = Number(item?.guiaID ?? item?.GuiaID);
        return itemName === targetName && itemGuideId === guideId;
    });

    if (matches.length === 0) {
        return null;
    }

    matches.sort(
        (a, b) => (extractItineraryId(b) ?? 0) - (extractItineraryId(a) ?? 0)
    );
    return extractItineraryId(matches[0]);
}

/**
 * Gestiona las operaciones de los itinerarios del guía.
 */
export function useGuideItineraries() {
    const [itineraries, setItineraries] = useState([]);
    const [loading, setLoading] = useState(true);
    const [saving, setSaving] = useState(false);
    const [error, setError] = useState("");
    const [success, setSuccess] = useState("");

    const [selectedItinerary, setSelectedItinerary] = useState(null);
    const [assignedStops, setAssignedStops] = useState([]);
    const [detailLoading, setDetailLoading] = useState(false);

    useEffect(() => {
        let active = true;

        consultarItinerarios()
            .then((data) => {
                if (active) setItineraries(data);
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

    /**
     * Actualiza el listado después de una operación.
     */
    async function refresh() {
        try {
            setItineraries(await consultarItinerarios());
            return true;
        } catch (err) {
            setError(err.message || "No se pudo actualizar la lista.");
            return false;
        }
    }

    /**
     * Crea un itinerario manual o lo genera automáticamente para el guía actual.
     */
    async function createItinerary(itinerary) {
        setError("");
        setSuccess("");
        setSaving(true);

        try {
            const guideId = Number(localStorage.getItem("usuarioID"));

            if (!Number.isInteger(guideId) || guideId <= 0) {
                throw new Error("No se encontró el ID del guía.");
            }

            const isAuto = itinerary.mode === "auto";

            if (isAuto) {
                await generarItinerarioAutomatico({
                    CantidadTotal: normalizarParametroEntero(
                        itinerary.cantidadTotal ?? itinerary.cantidadActividades
                    ),
                    NivelEsfuerzoMaximo:
                        itinerary.nivelEsfuerzoMaximo ?? null,
                    TiposActividadPermitidos: Array.isArray(
                        itinerary.tiposActividadPermitidos
                    )
                        ? itinerary.tiposActividadPermitidos
                        : [],
                    CoberturaCategoriasMinima:
                        normalizarParametroEntero(
                            itinerary.coberturaCategoriasMinima
                        ) ?? 0,
                    GuiaID: guideId,
                    HoraInicio: itinerary.horaInicio ?? null,
                    HorarioCierre: itinerary.horarioCierre ?? null,
                });
            } else {
                const createdItinerary = await crearItinerario({
                    nombre: itinerary.nombre,
                    origen: ORIGEN_ITINERARIO_MANUAL,
                    guiaID: guideId,
                    cantidadActividades: normalizarParametroEntero(
                        itinerary.cantidadActividades
                    ),
                    proporcionVisitas: normalizarParametroEntero(
                        itinerary.proporcionVisitas
                    ),
                    proporcionExcursiones: normalizarParametroEntero(
                        itinerary.proporcionExcursiones
                    ),
                    proporcionTalleres: normalizarParametroEntero(
                        itinerary.proporcionTalleres
                    ),
                    coberturaCategorias: normalizarParametroEntero(
                        itinerary.coberturaCategorias
                    ),
                });

                const selectedStops = Array.isArray(itinerary.selectedStops)
                    ? itinerary.selectedStops
                    : [];

                if (selectedStops.length > 0) {
                    const createdId = await resolveCreatedItineraryId(
                        createdItinerary,
                        itinerary.nombre,
                        guideId
                    );

                    if (!createdId) {
                        throw new Error(
                            "El itinerario se creó, pero no se recibió un ID válido para asignar las paradas."
                        );
                    }

                    const stopsDto = selectedStops.map((stop, index) => ({
                        ParadaID: Number(stop.paradaID ?? stop.ParadaID ?? stop.id),
                        Orden: index + 1,
                    }));

                    await asignarParadasAItinerario(createdId, stopsDto);
                }
            }

            const updated = await refresh();

            if (!updated) {
                setSuccess(
                    isAuto
                        ? "Itinerary generated, but the list could not be refreshed."
                        : "Itinerary created, but the list could not be refreshed."
                );
            } else {
                setSuccess(
                    isAuto
                        ? "Itinerary generated automatically!"
                        : "Itinerary created successfully!"
                );
            }

            return true;
        } catch (err) {
            setError(
                err.message ||
                    (itinerary.mode === "auto"
                        ? "No se pudo generar el itinerario automáticamente."
                        : "No se pudo guardar el itinerario.")
            );
            return false;
        } finally {
            setSaving(false);
        }
    }

    /**
     * Actualiza los datos del itinerario y, si se envían, reemplaza sus paradas.
     *
     * `changes.selectedStops` contiene las paradas en el orden deseado. Una
     * lista vacía elimina todas las paradas; si se omite, las paradas no cambian.
     */
    async function updateItinerary(itinerary, changes = {}) {
        setError("");
        setSuccess("");
        setSaving(true);

        try {
            const itinerarioId = extractItineraryId(itinerary);

            if (!itinerarioId) {
                throw new Error("No se encontró el ID del itinerario.");
            }

            const nombre = String(
                readChange(
                    changes,
                    "nombre",
                    getCurrentValue(itinerary, ["nombre", "Nombre"], "")
                ) ?? ""
            ).trim();

            if (!nombre) {
                throw new Error("El nombre del itinerario es obligatorio.");
            }

            const rawGuiaID = getCurrentValue(
                itinerary,
                ["guiaID", "GuiaID", "guiaId"],
                localStorage.getItem("usuarioID")
            );
            const guiaID = Number(rawGuiaID);

            if (!Number.isInteger(guiaID) || guiaID <= 0) {
                throw new Error("No se encontró el ID del guía.");
            }

            const cantidadActividades = normalizarEnteroOpcionalEstricto(
                readChange(
                    changes,
                    "cantidadActividades",
                    getCurrentValue(
                        itinerary,
                        ["cantidadActividades", "CantidadActividades"],
                        null
                    )
                ),
                "CantidadActividades"
            );

            if (cantidadActividades !== null && cantidadActividades <= 0) {
                throw new Error("CantidadActividades debe ser mayor que 0.");
            }

            const proporcionVisitas = normalizarEnteroOpcionalEstricto(
                readChange(
                    changes,
                    "proporcionVisitas",
                    getCurrentValue(
                        itinerary,
                        ["proporcionVisitas", "ProporcionVisitas"],
                        null
                    )
                ),
                "ProporcionVisitas"
            );
            const proporcionExcursiones = normalizarEnteroOpcionalEstricto(
                readChange(
                    changes,
                    "proporcionExcursiones",
                    getCurrentValue(
                        itinerary,
                        ["proporcionExcursiones", "ProporcionExcursiones"],
                        null
                    )
                ),
                "ProporcionExcursiones"
            );
            const proporcionTalleres = normalizarEnteroOpcionalEstricto(
                readChange(
                    changes,
                    "proporcionTalleres",
                    getCurrentValue(
                        itinerary,
                        ["proporcionTalleres", "ProporcionTalleres"],
                        null
                    )
                ),
                "ProporcionTalleres"
            );
            const coberturaCategorias = normalizarEnteroOpcionalEstricto(
                readChange(
                    changes,
                    "coberturaCategorias",
                    getCurrentValue(
                        itinerary,
                        ["coberturaCategorias", "CoberturaCategorias"],
                        null
                    )
                ),
                "CoberturaCategorias"
            );

            if (
                [proporcionVisitas, proporcionExcursiones, proporcionTalleres].some(
                    (value) => value !== null && value < 0
                )
            ) {
                throw new Error("Las proporciones no pueden ser negativas.");
            }

            if (
                coberturaCategorias !== null &&
                (coberturaCategorias < 0 || coberturaCategorias > 100)
            ) {
                throw new Error("CoberturaCategorias debe estar entre 0 y 100.");
            }

            const updateDto = {
                Nombre: nombre,
                Origen: getCurrentValue(itinerary, ["origen", "Origen"], 1) ?? 1,
                GuiaID: guiaID,
                CantidadActividades: cantidadActividades,
                ProporcionVisitas: proporcionVisitas,
                ProporcionExcursiones: proporcionExcursiones,
                ProporcionTalleres: proporcionTalleres,
                CoberturaCategorias: coberturaCategorias,
            };

            await actualizarItinerario(itinerarioId, updateDto);

            const rawSelectedStops = hasOwn(changes, "selectedStops")
                ? changes.selectedStops
                : changes.stops;
            const hasStopsUpdate = Array.isArray(rawSelectedStops);

            if (hasStopsUpdate) {
                const paradasDto = construirParadasDto(rawSelectedStops);
                await reemplazarParadasItinerario(itinerarioId, paradasDto);

                if (extractItineraryId(selectedItinerary) === itinerarioId) {
                    const updatedStops = await obtenerParadasDeItinerario(itinerarioId);
                    setAssignedStops(Array.isArray(updatedStops) ? updatedStops : []);
                }
            }

            const updated = await refresh();

            if (updated) {
                setSuccess("Itinerary updated successfully!");
            } else {
                setSuccess("Itinerary updated, but the list could not be refreshed.");
            }

            return true;
        } catch (err) {
            setError(err.message || "No se pudo actualizar el itinerario.");
            return false;
        } finally {
            setSaving(false);
        }
    }

    /**
     * Carga el detalle del itinerario y las paradas asignadas en Itinerario_Parada.
     */
    async function viewItineraryDetails(itineraryId) {
        if (!itineraryId) return;

        setError("");
        setDetailLoading(true);

        try {
            const [detail, stops] = await Promise.all([
                obtenerItinerarioPorId(itineraryId),
                obtenerParadasDeItinerario(itineraryId),
            ]);

            setSelectedItinerary(detail ?? null);
            setAssignedStops(Array.isArray(stops) ? stops : []);
        } catch (err) {
            setError(err.message || "No se pudo cargar el detalle del itinerario.");
        } finally {
            setDetailLoading(false);
        }
    }

    /**
     * Cierra la vista de detalle del itinerario.
     */
    function closeItineraryDetails() {
        setSelectedItinerary(null);
        setAssignedStops([]);
    }

    /**
     * Asigna paradas existentes del catálogo al itinerario mediante Itinerario_Parada.
     */
    async function assignStopsToItinerary(itineraryId, stopsDto) {
        setError("");
        setSuccess("");
        setSaving(true);

        try {
            await asignarParadasAItinerario(itineraryId, stopsDto);
            const updatedStops = await obtenerParadasDeItinerario(itineraryId);
            setAssignedStops(Array.isArray(updatedStops) ? updatedStops : []);
            setSuccess("Stops assigned to itinerary successfully!");
            return true;
        } catch (err) {
            setError(err.message || "No se pudieron asignar las paradas.");
            return false;
        } finally {
            setSaving(false);
        }
    }

    return {
        itineraries,
        loading,
        saving,
        error,
        success,
        selectedItinerary,
        assignedStops,
        detailLoading,
        refresh,
        createItinerary,
        updateItinerary,
        viewItineraryDetails,
        closeItineraryDetails,
        assignStopsToItinerary,
    };
}