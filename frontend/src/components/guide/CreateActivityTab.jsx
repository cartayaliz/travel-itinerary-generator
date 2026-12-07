
import { useState } from "react";

import Alerts from "../ui/Alerts";
import Button from "../ui/Button";
import ActivityForm from "./activities/ActivityForm";
import ActivityList from "./activities/ActivityList";
import { useGuideActivities } from "../../hooks/guide/useGuideActivities";

/**
 * Coordina el formulario y el listado de actividades del guía.
 */
function CreateActivityTab() {
  const [showForm, setShowForm] = useState(false);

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
    deleteActivity,
  } = useGuideActivities();

  return (
    <section className="guide-section">
      <div className="section-header">
        <h2>Activities</h2>

        <Button
          texto={showForm ? "Cancel" : "+ new Activity"}
          onClick={() => setShowForm((current) => !current)}
          className="btn-primary itinerary-top-btn btn-ignore-pdf"
        />
      </div>

      <Alerts mensaje={error} />

      {success && <Alerts mensaje={success} tipo="exito" />}

      {showForm && (
        <ActivityForm
          categories={categories}
          categoriesLoading={categoriesLoading}
          categoriesError={categoriesError}
          onCreate={createActivity}
          saving={saving}
        />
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
