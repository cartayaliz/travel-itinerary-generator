import { useState } from "react";
import { useNavigate } from "react-router-dom";
import Button from "../components/Button";
import ValidateItinerariesView from "./jefe/ValidateItinerariesView";
import "./GuideDashboard.css";

function JefeDashboard() {
  const navigate = useNavigate();
  const [activeTab, setActiveTab] = useState("validate");

  const handleLogout = () => {
    localStorage.removeItem("token");
    localStorage.removeItem("usuarioID");
    localStorage.removeItem("userName");
    navigate("/login");
  };

  return (
    <div className="app-layout">
      <aside className="sidebar">
        <h2>Chief Operations</h2>
        <ul>
          <li
            className={activeTab === "validate" ? "active" : ""}
            onClick={() => setActiveTab("validate")}
          >
            Validate Itineraries
          </li>
          <li onClick={() => navigate("/reports")}>Reports</li>
        </ul>
        <Button texto="Logout" onClick={handleLogout} />
      </aside>

      <main className="main-content">
        {activeTab === "validate" && <ValidateItinerariesView />}
      </main>
    </div>
  );
}

export default JefeDashboard;