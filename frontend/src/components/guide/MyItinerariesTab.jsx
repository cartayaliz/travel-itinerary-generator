
import { useState } from "react";
import { useNavigate } from "react-router-dom";

import Button from "../Button";
import Alerts from "../Alerts";
import ExportButton from "../ExportButton";
import ItineraryForm from "./itineraries/ItineraryForm";

import { useGuideItineraries } from "../../hooks/guide/useGuideItineraries";

/**
 * Coordina la creación y consulta de los itinerarios del guía.
 */
function MyItinerariesTab() {
  const [showForm, setShowForm] = useState(false);
  const navigate = useNavigate();

  const {
    itineraries,
    loading,
    saving,
    error,
    success,
    createItinerary,
  } = useGuideItineraries();

  return (
    <section className="guide-section">
      <div id="itineraries-section">
        <div className="section-header">
          <h2>My Itineraries</h2>

          <div
            style={{
              display: "flex",
              alignItems: "flex-start",
              gap: "8px",
            }}
          >
            <Button
              texto={showForm ? "Cancel" : "+ Generate New Itinerary"}
              onClick={() => setShowForm((current) => !current)}
              className="btn-primary itinerary-top-btn btn-ignore-pdf"
            />

            <ExportButton
              elementId="itineraries-section"
              fileName="my-itineraries.pdf"
            />
          </div>
        </div>

        <Alerts mensaje={error} />

        {success && <Alerts mensaje={success} tipo="exito" />}

        {showForm && (
          <ItineraryForm
            onCreate={createItinerary}
            onCancel={() => setShowForm(false)}
            saving={saving}
          />
        )}

        <div className="itinerary-list">
          {loading ? (
            <p>Loading itineraries...</p>
          ) : itineraries.length === 0 ? (
            <p>No itineraries found. Create one!</p>
          ) : (
            itineraries.map((itinerary) => (
              <article
                key={itinerary.itinerarioID}
                className="itinerary-card"
              >
                <div className="itinerary-info">
                  <h3>{itinerary.nombre}</h3>

                  <p>
                    Activities:{" "}
                    {itinerary.cantidadActividades ?? 0}
                  </p>
                </div>

                <Button
                  texto="View details"
                  onClick={() => navigate(
                    `/guia/itinerary/${itinerary.itinerarioID}`
                  )}
                />
              </article>
            ))
          )}
        </div>
      </div>
    </section>
  );
}

export default MyItinerariesTab;
