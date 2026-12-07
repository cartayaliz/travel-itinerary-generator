
import { useEffect, useState } from "react";
import { obtenerCategorias } from "../../services/categoriasService";

/**
 * Obtiene las categorías disponibles para registrar actividades.
 */
export function useActivityCategories() {
    const [categories, setCategories] = useState([]);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState("");

    useEffect(() => {
        let active = true;

        async function loadCategories() {
            try {
                const data = await obtenerCategorias();

                if (active) setCategories(data);
            } catch (err) {
                if (active) {
                    setError(err.message || "Could not load categories.");
                }
            } finally {
                if (active) setLoading(false);
            }
        }

        loadCategories();

        return () => {
            active = false;
        };
    }, []);

    return { categories, loading, error };
}
