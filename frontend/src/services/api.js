const BASE = "http://localhost:5064/api";

export async function apiFetch(path, { method = "GET", body } = {}) {
    const res = await fetch(`${BASE}${path}`, {
        method,
        headers: { "Content-Type": "application/json" },
        body: body ? JSON.stringify(body) : undefined,
    });

    // PUT/DELETE devuelven 204 sin body
    if (res.status === 204) return null;

    if (!res.ok) {
        let mensaje;
        try {
            const data = await res.json();
            mensaje = data.message || data.mensaje || "";
        } catch {
            mensaje = await res.text().catch(() => "");
        }
        const error = new Error(mensaje || `Error HTTP ${res.status}`);
        error.status = res.status;
        throw error;
    }

    return await res.json();
}