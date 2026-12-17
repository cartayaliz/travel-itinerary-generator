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
    admin: "/admin/dashboard",
};

const obtenerTokenEnServidor = () => null;

/**
 * Protege las rutas según la sesión y los roles permitidos.
 *
 * Obtiene la sesión desde el servicio centralizado y controla
 * la expiración del JWT sin duplicar el estado de autenticación.
 *
 * @param {string[]} allowedRoles Roles autorizados para acceder.
 */
function ProtectedRoute({ allowedRoles = [] }) {
    const location = useLocation();

    // Se suscribe a los cambios de sesión.
    const token = useSyncExternalStore(
        suscribirseASesion,
        obtenerTokenActual,
        obtenerTokenEnServidor
    );

    // La sesión se deriva directamente del token.
    const session = useMemo(
        () => obtenerSesionDesdeToken(token),
        [token]
    );

    /**
     * Invalida tokens expirados y programa el cierre de sesión
     * cuando se alcanza la fecha de expiración.
     */
    useEffect(() => {
        if (!token) return;

        if (!session) {
            cerrarSesion();
            return;
        }

        const tiempoRestante = session.expiresAt - Date.now();

        if (tiempoRestante <= 0) {
            cerrarSesion();
            return;
        }

        const timeoutId = window.setTimeout(
            cerrarSesion,
            tiempoRestante
        );

        return () => window.clearTimeout(timeoutId);
    }, [token, session]);

    // Sin sesión válida, se redirige al login.
    if (!session) {
        return (
            <Navigate
                to="/login"
                replace
                state={{ from: location }}
            />
        );
    }

    // Una ruta sin roles configurados deniega el acceso.
    if (!Array.isArray(allowedRoles) || allowedRoles.length === 0) {
        return <Navigate to="/login" replace />;
    }

    // El usuario autenticado no tiene permiso para esta ruta.
    if (!allowedRoles.includes(session.role)) {
        const destination = DASHBOARD_BY_ROLE[session.role];

        if (!destination || destination === location.pathname) {
            return <Navigate to="/login" replace />;
        }

        return <Navigate to={destination} replace />;
    }

    return <Outlet />;
}

export default ProtectedRoute;