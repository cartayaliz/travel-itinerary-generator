
import Select from "../ui/Select";
import Button from "../ui/Button";
import Input from "../ui/Input";
import Alerts from "../ui/Alerts";

import { useTouristReviews } from "../../hooks/tourist/useTouristReviews";

const RATING_OPTIONS = [
  { value: "5", label: "⭐⭐⭐⭐⭐ (Excellent)" },
  { value: "4", label: "⭐⭐⭐⭐ (Very Good)" },
  { value: "3", label: "⭐⭐⭐ (Good)" },
  { value: "2", label: "⭐⭐ (Fair)" },
  { value: "1", label: "⭐ (Poor)" },
];

/**
 * Presenta el formulario y el historial de valoraciones del turista.
 */
function Review({ onCancel }) {
  const {
    visits,
    reviews,
    visitOptions,
    visitID,
    rating,
    comment,
    loading,
    submitting,
    error,
    success,
    changeVisit,
    changeRating,
    changeComment,
    submitReview,
  } = useTouristReviews();

  return (
    <div className="form-container">
      <h3>Leave a Review</h3>

      <Alerts mensaje={error} />
      <Alerts mensaje={success} tipo="exito" />

      {loading ? (
        <p>Loading your visits...</p>
      ) : visits.length === 0 ? (
        <p>You have no completed visits to review yet.</p>
      ) : (
        <form onSubmit={(event) => {
          event.preventDefault();
          submitReview();
        }}>
          <Select
            label="Visit"
            value={visitID}
            onChange={(event) => changeVisit(event.target.value)}
            options={visitOptions}
            required
          />

          <Select
            label="Rating (1-5 Stars)"
            value={rating}
            onChange={(event) => changeRating(event.target.value)}
            options={RATING_OPTIONS}
            required
          />

          <Input
            label="Your Comment"
            placeholder="Tell us about your experience..."
            value={comment}
            onChange={(event) => changeComment(event.target.value)}
            required
          />

          <div style={{ marginTop: "1rem", display: "flex", gap: "1rem" }}>
            <Button
              type="submit"
              texto={submitting ? "Sending..." : "Submit Review"}
              disabled={submitting}
            />

            <Button
              texto="Cancel"
              onClick={onCancel}
            />
          </div>
        </form>
      )}

      {reviews.length > 0 && (
        <div style={{ marginTop: "2rem" }}>
          <h4>My reviews</h4>

          <ul>
            {reviews.map((review) => (
              <li key={review.valoracionID}>
                {"⭐".repeat(review.puntuacion)}
                {" — "}
                {review.comentario}
                {" "}
                <small>
                  ({new Date(review.fecha).toLocaleDateString()})
                </small>
              </li>
            ))}
          </ul>
        </div>
      )}
    </div>
  );
}

export default Review;
