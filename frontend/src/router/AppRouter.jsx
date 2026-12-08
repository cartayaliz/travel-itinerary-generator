
import { Routes, Route, useNavigate } from "react-router-dom";
import Login from "../views/auth/LoginView";
import Register from "../views/auth/RegisterView";
import GuideDashboard from "../views/guide/GuideDashboardView";
import TouristDashboard from "../views/tourist/TouristDashboardView";
import JefeDashboard from "../views/jefe/JefeDashboardView";
import AdminDashboard from "../views/admin/AdminDashboardView";
import Reports from "../views/jefe/ReportsView";
import ItineraryDetail from "../views/guide/ItineraryDetailView";
import OtherGuidesView from "../views/guide/OtherGuidesView";
import Home from "../views/public/HomeView";
import Review from "../components/tourist/TouristReview";
import ProtectedRoute from "./ProtectedRoute";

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

      {/* Rutas exclusivas del administrador de provisión */}
      <Route element={<ProtectedRoute allowedRoles={["admin"]} />}>
        <Route path="/admin/dashboard" element={<AdminDashboard />} />
      </Route>
    </Routes>
  );
}

export default AppRouter;
