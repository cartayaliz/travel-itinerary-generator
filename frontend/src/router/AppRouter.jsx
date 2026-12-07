import { Routes, Route, useNavigate } from "react-router-dom";

import Home from "../views/Home";
import Login from "../views/Login";
import Register from "../views/Register";
import GuideDashboard from "../views/guide/GuideDashboard";
import TouristDashboard from "../views/tourist/TouristDashboard";
import JefeDashboard from "../views/jefe/JefeDashboard";
import Reports from "../views/Reports";
import ItineraryDetail from "../views/guide/ItineraryDetail";
import OtherGuidesView from "../views/guide/OtherGuidesView";

import Review from "../components/Review";

/**
 * Define las rutas principales de la aplicación.
 *
 * Mantiene la navegación centralizada y conecta las vistas
 * con sus respectivas rutas.
 */
function AppRouter() {
  const navigate = useNavigate();

  return (
    <Routes>
      <Route path="/" element={<Home />} />

      <Route path="/login" element={<Login />} />
      <Route path="/register" element={<Register />} />

      {/* Dashboards */}
      <Route path="/guia/dashboard" element={<GuideDashboard />} />
      <Route path="/turista/dashboard" element={<TouristDashboard />} />
      <Route path="/jefe/dashboard" element={<JefeDashboard />} />

      <Route
        path="/admin/dashboard"
        element={<h1>Bienvenido al Panel de Administrador (En construcción)</h1>}
      />

      {/* Itinerarios */}
      <Route path="/guia/itinerary/:id" element={<ItineraryDetail />} />
      <Route path="/guia/other-guides" element={<OtherGuidesView />} />

      {/* Reportes */}
      <Route path="/reports" element={<Reports />} />

      {/* Valoraciones */}
      <Route
        path="/Review"
        element={
          <Review onCancel={() => navigate("/turista/dashboard")} />
        }
      />
    </Routes>
  );
}

export default AppRouter;