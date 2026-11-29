const BASE = "http://localhost:5064/api";

export async function apiFetch(path, { method = "GET", body } = {}) {

    const res = await fetch(`${BASE}${path}`, {
        method: method,
        headers: {
            "Content-Type": "application/json",
        },
        body: body ? JSON.stringify(body) : undefined,
    });

    if (!res.ok) {
        let mensajeBackend = "";

        try {
            const data = await res.json();
            mensajeBackend = data.message || "";
        } catch {
            // El backend no devolvió JSON (ej. un 500 con HTML), no pasa nada
        }

        const error = new Error(mensajeBackend || `Error HTTP ${res.status}`);
        error.status = res.status;
        throw error;
    }
    if (res.status === 204) return null;
    return await res.json();
}