
import { useEffect, useMemo, useSyncExternalStore } from "react";
import { Navigate, Outlet, useLocation } from "react-router-dom";

import { obtenerSesionDesdeToken } from "../services/authService";
import {
    cerrarSesion,
    obtenerTokenActual,
    suscribirseASesion,
} from "../services/sessionService";

const DASHBOARD_BY_ROLE = {
    guiaturistico: "/guia/dashboard",
    turista: "/turista/dashboard",
    jefeoperaciones: "/jefe/dashboard",
};

const obtenerTokenEnServidor = () => null;

/**
 * Protege las rutas según la sesión y los roles permitidos.
 *
 * Se suscribe a la fuente central de sesión sin mantener
 * un estado duplicado dentro del componente.
 *
 * @param {string[]} allowedRoles Roles permitidos.
 */
function ProtectedRoute({ allowedRoles }) {
    const location = useLocation();

    // React obtiene el token directamente desde nuestro servicio de sesión.
    const token = useSyncExternalStore(
        suscribirseASesion,
        obtenerTokenActual,
        obtenerTokenEnServidor
    );

    // La sesión se deriva del token. No necesitamos otro useState.
    const session = useMemo(
        () => obtenerSesionDesdeToken(token),
        [token]
    );

    /**
     * Elimina tokens inválidos o expirados.
     * No modifica el estado de React directamente.
     */
    useEffect(() => {
        if (token && !session) {
            cerrarSesion();
        }
    }, [token, session]);

    if (!session) {
        return (
            <Navigate
                to="/login"
                replace
                state={{ from: location }}
            />
        );
    }

    if (!allowedRoles.includes(session.role)) {
        return (
            <Navigate
                to={DASHBOARD_BY_ROLE[session.role] || "/login"}
                replace
            />
        );
    }

    return <Outlet />;
}

export default ProtectedRoute;
