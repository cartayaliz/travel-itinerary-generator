
import { useNavigate } from "react-router-dom";

import DashboardLayout from "../../components/dashboard/DashboardLayout";
import GuideSidebar from "../../components/dashboard/GuideSidebar";
import ExportButton from "../../components/ExportButton";
import Alerts from "../../components/Alerts";

import { useOtherGuidesItineraries } from "../../hooks/guide/useOtherGuidesItineraries";

import "./GuideDashboard.css";

/**
 * Presenta los itinerarios pertenecientes a otros guías.
 */
function OtherGuidesView() {
  const navigate = useNavigate();
  const { itineraries, loading, error } = useOtherGuidesItineraries();

  /**
   * Obtiene el nombre del guía o una identificación alternativa.
   */
  function getGuideName(itinerary) {
    const name = (
      itinerary.nombreGuia ?? itinerary.NombreGuia ?? ""
    ).trim();

    const guideId = itinerary.guiaID ?? itinerary.GuiaID;

    return name || (guideId != null ? `Guide #${guideId}` : "Unknown Guide");
  }

  return (
    <DashboardLayout sidebar={<GuideSidebar />}>
      <div id="itineraries-list">
        <header
          className="main-header"
          style={{
            display: "flex",
            justifyContent: "space-between",
            alignItems: "flex-start",
          }}
        >
          <div>
            <h1>Other Guides' Itineraries</h1>
          </div>

          <ExportButton
            elementId="itineraries-list"
            fileName="Other-guides-itineraries.pdf"
          />
        </header>

        <Alerts mensaje={error} />

        <div className="itinerary-list">
          {loading ? (
            <p>Loading itineraries...</p>
          ) : error ? null : itineraries.length === 0 ? (
            <p>No itineraries from other guides found.</p>
          ) : (
            itineraries.map((itinerary) => (
              <article
                key={itinerary.itinerarioID}
                className="itinerary-card"
                onClick={() => navigate(
                  `/guia/itinerary/${itinerary.itinerarioID}`
                )}
                style={{ cursor: "pointer" }}
              >
                <div className="itinerary-info">
                  <h3>{itinerary.nombre}</h3>

                  <p>
                    Guide: <strong>{getGuideName(itinerary)}</strong>
                    {" — Activities: "}
                    {itinerary.cantidadActividades ?? 0}
                  </p>
                </div>
              </article>
            ))
          )}
        </div>
      </div>
    </DashboardLayout>
  );
}

export default OtherGuidesView;
