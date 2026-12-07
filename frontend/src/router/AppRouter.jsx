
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
import ProtectedRoute from "../components/ProtectedRoute";

/**
 * Define las rutas públicas y privadas de la aplicación.
 * Agrupa las rutas privadas según el rol que puede acceder a ellas.
 */
function AppRouter() {
  const navigate = useNavigate();

  return (
    <Routes>
      {/* Rutas públicas */}
      <Route path="/" element={<Home />} />
      <Route path="/login" element={<Login />} />
      <Route path="/register" element={<Register />} />

      {/* Rutas exclusivas del guía */}
      <Route element={
        <ProtectedRoute allowedRoles={["guiaturistico"]} />
      }>
        <Route path="/guia/dashboard" element={<GuideDashboard />} />
        <Route path="/guia/itinerary/:id" element={<ItineraryDetail />} />
        <Route path="/guia/other-guides" element={<OtherGuidesView />} />
      </Route>

      {/* Rutas exclusivas del turista */}
      <Route element={
        <ProtectedRoute allowedRoles={["turista"]} />
      }>
        <Route path="/turista/dashboard" element={<TouristDashboard />} />
        <Route
          path="/Review"
          element={
            <Review onCancel={() => navigate("/turista/dashboard")} />
          }
        />
      </Route>

      {/* Rutas exclusivas del jefe de operaciones */}
      <Route element={
        <ProtectedRoute allowedRoles={["jefeoperaciones"]} />
      }>
        <Route path="/jefe/dashboard" element={<JefeDashboard />} />
        <Route path="/reports" element={<Reports />} />
      </Route>

      <Route
        path="/admin/dashboard"
        element={
          <h1>
            Bienvenido al Panel de Administrador (En construcción)
          </h1>
        }
      />
    </Routes>
  );
}

export default AppRouter;
