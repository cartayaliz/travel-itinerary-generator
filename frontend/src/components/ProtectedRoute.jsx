
import { Navigate, Outlet, useLocation } from "react-router-dom";
import { obtenerSesionActual } from "../services/authService";

const DASHBOARD_BY_ROLE = {
    guiaturistico: "/guia/dashboard",
    turista: "/turista/dashboard",
    jefeoperaciones: "/jefe/dashboard",
};

/**
 * Protege las rutas según la sesión y los roles permitidos.
 *
 * @param {string[]} allowedRoles Roles que pueden acceder a las rutas hijas.
 */
function ProtectedRoute({ allowedRoles }) {
    const location = useLocation();
    const session = obtenerSesionActual();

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
