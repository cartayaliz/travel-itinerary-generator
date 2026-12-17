
import { useNavigate } from "react-router-dom";
import { cerrarSesion } from "../../services/sessionService";
import DashboardLayout from "../../components/dashboard/DashboardLayout";
import GuideSidebar from "../../components/dashboard/GuideSidebar";
import ExportButton from "../../components/ExportButton";
import Alerts from "../../components/ui/Alerts";
import GuideItineraryList from "../../components/guide/itineraries/GuideItineraryList";

import { useOtherGuidesItineraries } from "../../hooks/guide/useOtherGuidesItineraries";

import "../../styles/guide.css";

/**
 * Presenta los itinerarios pertenecientes a otros guías.
 */
function OtherGuidesView() {
  const navigate = useNavigate();

  const { itineraries, loading, error } =
    useOtherGuidesItineraries();
  function handleLogout() {
    cerrarSesion();
  }

  return (
    <DashboardLayout sidebar={<GuideSidebar onLogout={handleLogout}/>}>
      <div id="itineraries-list">
        <header
          className="main-header"
          style={{
            display: "flex",
            justifyContent: "space-between",
            alignItems: "flex-start",
          }}
        >
          <h1>Other Guides' Itineraries</h1>

          <ExportButton
            elementId="itineraries-list"
            fileName="Other-guides-itineraries.pdf"
          />
        </header>

        <Alerts mensaje={error} />

        {!error && (
          <GuideItineraryList
            itineraries={itineraries}
            loading={loading}
            showGuide
            emptyMessage="No itineraries from other guides found."
            onViewDetails={(id) =>
              navigate(`/guia/itinerary/${id}`)
            }
          />
        )}
      </div>
    </DashboardLayout>
  );
}

export default OtherGuidesView;
