import { useState } from "react";
import {
  useParams,
  useNavigate,
  useLocation,
} from "react-router-dom";

import DashboardLayout from "../../components/dashboard/DashboardLayout";
import GuideSidebar from "../../components/dashboard/GuideSidebar";

import Alerts from "../../components/Alerts";
import Button from "../../components/Button";
import Input from "../../components/Input";

import "../GuideDashboard.css";

/**
 * Muestra el detalle de un itinerario y permite añadir actividades
 * temporalmente a su lista durante la sesión.
 */
function ItineraryDetail() {
  const [mensajeError, setMensajeError] = useState("");
  const [showActivity, setShowActivity] = useState(false);
  const [activityName, setActivityName] = useState("");
  const [activityHour, setActivityHour] = useState("");
  const [newActivities, setNewActivities] = useState([]);

  const { id } = useParams();
  const navigate = useNavigate();
  const location = useLocation();

  const incomingItinerary = location.state?.newItinerary;

  // Datos provisionales mientras se conecta la obtención del detalle al backend.
  const mockItineraries = [
    {
      id: 1,
      name: "Havana Colonial",
      status: "Approved",
      activities: [
        { id: 101, name: "Malecón Walk", hour: "09:00" },
        { id: 102, name: "Museum Visit", hour: "11:00" },
      ],
    },
  ];

  const itinerary =
    incomingItinerary ||
    mockItineraries.find((item) => item.id === Number(id));

  /**
   * Valida los campos y agrega una actividad a la lista local.
   */
  const handleAddActivity = () => {
    setMensajeError("");

    if (activityName.trim() === "" || activityHour === "") {
      setMensajeError("Please fill all fields");
      return;
    }

    const newActivity = {
      id: Date.now(),
      name: activityName,
      hour: activityHour,
    };

    setNewActivities((previous) => [...previous, newActivity]);

    setActivityName("");
    setActivityHour("");
    setShowActivity(false);
  };

  /**
   * Limpia los campos y cierra el formulario de actividad.
   */
  const handleCancelActivity = () => {
    setShowActivity(false);
    setActivityName("");
    setActivityHour("");
    setMensajeError("");
  };

  if (!itinerary) {
    return (
      <DashboardLayout sidebar={<GuideSidebar />}>
        <section>
          <h2>Itinerary not found.</h2>

          <Button
            texto="Back to Dashboard"
            onClick={() => navigate("/guia/dashboard")}
          />
        </section>
      </DashboardLayout>
    );
  }

  const activities = [
    ...(itinerary.activities || []),
    ...newActivities,
  ];

  return (
    <DashboardLayout sidebar={<GuideSidebar />}>
      <header className="main-header">
        <h1>{itinerary.name}</h1>
        <p>Status: {itinerary.status}</p>

        <Button
          texto="← Back"
          onClick={() => navigate(-1)}
        />
      </header>

      <section className="guide-section">
        <div className="section-header">
          <h2>Itinerary Activities</h2>

          <Button
            texto="+ Add Activity"
            onClick={() => setShowActivity(true)}
          />
        </div>

        {showActivity && (
          <div className="form-container">
            <h3>Create New Activity</h3>

            <Alerts mensaje={mensajeError} />

            <Input
              label="Activity Name"
              placeholder="Museum Visit"
              value={activityName}
              onChange={(e) => {
                setActivityName(e.target.value);
                setMensajeError("");
              }}
            />

            <Input
              label="Hour"
              type="time"
              value={activityHour}
              onChange={(e) => {
                setActivityHour(e.target.value);
                setMensajeError("");
              }}
            />

            <div
              style={{
                marginTop: "1rem",
                display: "flex",
                gap: "1rem",
              }}
            >
              <Button
                texto="Save"
                onClick={handleAddActivity}
              />

              <Button
                texto="Cancel"
                onClick={handleCancelActivity}
              />
            </div>
          </div>
        )}

        <div className="itinerary-list">
          {activities.length === 0 ? (
            <p>No activities yet. Add one!</p>
          ) : (
            activities.map((activity) => (
              <div
                key={activity.id}
                className="itinerary-card"
              >
                <div className="itinerary-info">
                  <h3>{activity.name}</h3>
                  <p>Time: {activity.hour}</p>
                </div>
              </div>
            ))
          )}
        </div>
      </section>
    </DashboardLayout>
  );
}

export default ItineraryDetail;