import { useEffect, useState } from "react";

const EMPTY_ARRAY = [];

/**
 * Centraliza el ciclo de carga, error y limpieza de peticiones de un reporte.
 * El loader debe ser estable (normalmente creado con useCallback).
 */
export function useReportData(loader, initialData = EMPTY_ARRAY) {
    const [data, setData] = useState(initialData);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState("");

    useEffect(() => {
        let active = true;

        async function load() {
            setLoading(true);
            setError("");

            try {
                const result = await loader();
                if (active) {
                    const normalizedResult = Array.isArray(initialData)
                        ? (Array.isArray(result) ? result : [])
                        : result ?? initialData;

                    setData(normalizedResult);
                }
            } catch (err) {
                if (active) {
                    setError(err.message || "Could not load report data.");
                }
            } finally {
                if (active) setLoading(false);
            }
        }

        load();

        return () => {
            active = false;
        };
    }, [loader, initialData]);

    return { data, loading, error };
}
