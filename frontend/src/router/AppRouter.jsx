import { Routes, Route } from "react-router-dom"
import Home from "../views/Home";
import Login from "../views/Login";
import TuristDashboard from '../views/TuristDashboard';
import Reports from "../views/Reports";
import GuideDashboard from "../views/GuideDashboard";
import ItineraryDetail from "../views/ItineraryDetail";
import Register from "../views/Register";
import OtherGuides from "../views/GuideTuristPackage";
import JefeDashboard from "../views/JefeDashboard";
import Review from "../components/Review";

function AppRouter() {
  return (
    <Routes> 
      {/* Si la ruta es /, redirige automáticamente a Home */}
     <Route path="/" element={<Home/>} />

<<<<<<< HEAD
     
     <Route path="/login" element={<Login />} />
      
     <Route path="/register" element={<Register/>} />
     
     <Route path="/guia/dashboard" element={<GuideDashboard />} />
=======
      {/* Cuando la ruta sea /login, muestra el componente Login */}
     <Route path="/login" element={<Login />} />
     <Route path="/guia/dashboard" element={<GuideDashboard />} />
      
     <Route path="/register" element={<Register/>} />
>>>>>>> 8a1927f (feat: Haciendo el GuideDashboard dinámico, permitiendo la navegación por pestañas. Implementando en GuideDashboard la creación de actividades.)
     <Route path="/turista/dashboard" element={<TuristDashboard />} />
     <Route path="/admin/dashboard" element={<h1>Bienvenido al Panel de Administrador (En construcción)</h1> }/>
     <Route path="/jefe/dashboard" element={<JefeDashboard /> }/>
     <Route path="/reports" element={<Reports />} />
     <Route path="/guia/itinerary/:id" element={<ItineraryDetail />} />
     <Route path="guia/other-guides" element={<OtherGuides />} />
     
     <Route path="/guia/itinerary/:id" element={<ItineraryDetail />} />
     <Route path="/Review" element= {<Review />}/>
    </Routes>
  );
}

export default AppRouter;