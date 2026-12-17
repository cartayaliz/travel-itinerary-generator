
import { useCallback, useEffect, useMemo, useState } from "react";

import {
    obtenerMisVisitas,
    obtenerMisValoraciones,
    obtenerMisItinerarios,
    esVisitaCompletada,
    valorarVisita,
} from "../../services/turistaService";

/**
 * Gestiona las visitas y valoraciones del turista autenticado.
 */
export function useTouristReviews() {
    const [visits, setVisits] = useState([]);
    const [reviews, setReviews] = useState([]);
    const [stopNames, setStopNames] = useState({});

    const [visitID, setVisitID] = useState("");
    const [rating, setRating] = useState("5");
    const [comment, setComment] = useState("");

    const [loading, setLoading] = useState(true);
    const [submitting, setSubmitting] = useState(false);
    const [error, setError] = useState("");
    const [success, setSuccess] = useState("");

    /**
     * Carga las visitas, valoraciones e itinerarios del turista.
     */
    const loadData = useCallback(async () => {
        setError("");

        try {
            const [myVisits, myReviews, myItineraries] = await Promise.all([
                obtenerMisVisitas(),
                obtenerMisValoraciones(),
                obtenerMisItinerarios(),
            ]);

            const completedVisits = Array.isArray(myVisits)
                ? myVisits.filter(esVisitaCompletada)
                : [];

            const names = {};

            if (Array.isArray(myItineraries)) {
                myItineraries.forEach((itinerary) => {
                    itinerary.paradas?.forEach(({ parada }) => {
                        if (parada?.paradaID != null) {
                            names[parada.paradaID] = parada.nombre;
                        }
                    });
                });
            }

            setVisits(completedVisits);
            setReviews(Array.isArray(myReviews) ? myReviews : []);
            setStopNames(names);

            return true;
        } catch (err) {
            setError(err.message || "Could not load your reviews.");
            return false;
        } finally {
            setLoading(false);
        }
    }, []);

    useEffect(() => {
        loadData();
    }, [loadData]);

    // Prepara las opciones del selector con el nombre de la parada
    // y señala las visitas que ya tienen una valoración.
    const visitOptions = useMemo(() => {
        const reviewedVisits = new Set(
            reviews.map((review) => String(review.visitaID))
        );

        return [
            { value: "", label: "-- Select a visit --" },
            ...visits.map((visit) => {
                const alreadyReviewed = reviewedVisits.has(
                    String(visit.visitaID)
                );

                return {
                    value: String(visit.visitaID),
                    label: [
                        stopNames[visit.paradaID] ?? `Stop #${visit.paradaID}`,
                        new Date(visit.fecha).toLocaleDateString(),
                        alreadyReviewed ? "(already reviewed, will be updated)" : "",
                    ].filter(Boolean).join(" · "),
                };
            }),
        ];
    }, [visits, reviews, stopNames]);

    /**
     * Limpia los mensajes de la funcionalidad.
     */
    function clearMessages() {
        setError("");
        setSuccess("");
    }

    /**
     * Actualiza la visita seleccionada.
     */
    function changeVisit(value) {
        setVisitID(value);
        clearMessages();
    }

    /**
     * Actualiza la puntuación seleccionada.
     */
    function changeRating(value) {
        setRating(value);
        clearMessages();
    }

    /**
     * Actualiza el comentario de la valoración.
     */
    function changeComment(value) {
        setComment(value);
        clearMessages();
    }

    /**
     * Valida y envía una valoración.
     */
    async function submitReview() {
        if (submitting) return;

        clearMessages();

        const score = Number(rating);

        if (!visitID) {
            setError("Please select the visit you want to review.");
            return;
        }

        if (!comment.trim()) {
            setError("Please write a comment before submitting.");
            return;
        }

        if (!Number.isInteger(score) || score < 1 || score > 5) {
            setError("Please select a valid rating.");
            return;
        }

        setSubmitting(true);

        try {
            await valorarVisita({
                visitaID: Number(visitID),
                puntuacion: score,
                comentario: comment.trim(),
            });

            setVisitID("");
            setRating("5");
            setComment("");

            const refreshed = await loadData();

            setSuccess(
                refreshed
                    ? "Thank you! Your review has been submitted."
                    : "Your review was submitted, but the history could not be refreshed."
            );
        } catch (err) {
            setError(err.message || "Could not submit your review.");
        } finally {
            setSubmitting(false);
        }
    }

    return {
        visits,
        reviews,
        visitOptions,
        visitID,
        rating,
        comment,
        loading,
        submitting,
        error,
        success,
        changeVisit,
        changeRating,
        changeComment,
        submitReview,
    };
}
