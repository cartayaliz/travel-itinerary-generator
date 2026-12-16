import { useEffect, useState } from "react";
import { useNavigate } from "react-router-dom";

import Button from "../ui/Button";
import Alerts from "../ui/Alerts";
import ExportButton from "../ExportButton";
import ItineraryForm from "./itineraries/ItineraryForm";
import GuideItineraryList from "./itineraries/GuideItineraryList";

import { useGuideItineraries } from "../../hooks/guide/useGuideItineraries";
import { getParadas } from "../../services/paradasService";
import { obtenerPaquetes } from "../../services/reportesService";

/**
 * Coordina la creación y consulta de los itinerarios del guía.
 */
function MyItinerariesTab() {
  const [showForm, setShowForm] = useState(false);
  const [availableStops, setAvailableStops] = useState([]);
  const [availablePackages, setAvailablePackages] = useState([]);

  const navigate = useNavigate();

  const {
    itineraries,
    loading,
    saving,
    error,
    success,
    createItinerary,
    updateItinerary,
  } = useGuideItineraries();

  // Cargar paradas disponibles.
  useEffect(() => {
    let active = true;

    getParadas()
      .then((data) => {
        if (!active) return;

        const stopsList = Array.isArray(data)
          ? data
          : data?.items ?? data?.data ?? [];

        setAvailableStops(stopsList);
      })
      .catch(() => {
        if (active) setAvailableStops([]);
      });

    return () => {
      active = false;
    };
  }, []);

  // Cargar paquetes disponibles.
  useEffect(() => {
    let active = true;

    obtenerPaquetes()
      .then((data) => {
        if (!active) return;

        const packagesList = Array.isArray(data)
          ? data
          : data?.items ?? data?.data ?? [];

        setAvailablePackages(packagesList);
      })
      .catch(() => {
        if (active) setAvailablePackages([]);
      });

    return () => {
      active = false;
    };
  }, []);

  return (
    <section className="guide-section">
      <div id="itineraries-section">
        <div className="section-header">
          <h2>My Itineraries</h2>

          <div style={{ display: "flex", gap: "8px" }}>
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
            availableStops={availableStops}
            availablePackages={availablePackages}
          />
        )}

        <GuideItineraryList
          itineraries={itineraries}
          loading={loading}
          emptyMessage="No itineraries found. Create one!"
          onViewDetails={(id) =>
            navigate(`/guia/itinerary/${id}`)
          }
          editable
          availableStops={availableStops}
          saving={saving}
          onSave={updateItinerary}
        />
      </div>
    </section>
  );
}

export default MyItinerariesTab;
