import { useState } from "react";

import Alerts from "../ui/Alerts";
import Button from "../ui/Button";
import ActivityForm from "./activities/ActivityForm";
import ActivityList from "./activities/ActivityList";
import {
  TIPO_PARADA,
  useGuideActivities,
} from "../../hooks/guide/useGuideActivities";

/**
 * Coordina el formulario y el listado de actividades y atracciones del guía.
 */
function CreateActivityTab() {
  const [showForm, setShowForm] = useState(false);
  const [stopType, setStopType] = useState(TIPO_PARADA.ACTIVIDAD);

  const {
    activities,
    categories,
    loading,
    categoriesLoading,
    saving,
    deletingId,
    error,
    categoriesError,
    success,
    createActivity,
    createAttraction,
    deleteActivity,
  } = useGuideActivities();

  async function handleCreateStop(payload) {
    const ok =
      stopType === TIPO_PARADA.ATRACCION
        ? await createAttraction(payload)
        : await createActivity(payload);

    if (ok) {
      setShowForm(false);
    }
    return ok;
  }

  return (
    <section className="guide-section">
      <div className="section-header">
        <h2>Activities & Attractions</h2>

        <Button
          texto={showForm ? "Cancel" : "+ New Stop"}
          onClick={() => setShowForm((current) => !current)}
          className="btn-primary itinerary-top-btn btn-ignore-pdf"
        />
      </div>

      <Alerts mensaje={error} />

      {success && <Alerts mensaje={success} tipo="exito" />}

      {showForm && (
        <div className="stop-form-wrapper">
          <div className="form-group" style={{ marginBottom: "0.75rem" }}>
            <label htmlFor="stop-type-select">Stop Type</label>
            <select
              id="stop-type-select"
              value={stopType}
              onChange={(event) => setStopType(Number(event.target.value))}
            >
              <option value={TIPO_PARADA.ACTIVIDAD}>Activity</option>
              <option value={TIPO_PARADA.ATRACCION}>Attraction</option>
            </select>
          </div>

          <ActivityForm
            stopType={stopType}
            categories={categories}
            categoriesLoading={categoriesLoading}
            categoriesError={categoriesError}
            onCreate={handleCreateStop}
            saving={saving}
          />
        </div>
      )}

      <ActivityList
        activities={activities}
        loading={loading}
        deletingId={deletingId}
        onDelete={deleteActivity}
      />
    </section>
  );
}

export default CreateActivityTab;