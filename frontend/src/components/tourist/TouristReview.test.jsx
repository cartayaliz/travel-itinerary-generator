import { render, screen } from "@testing-library/react";
import userEvent from "@testing-library/user-event";
import { beforeEach, describe, expect, it, vi } from "vitest";

import Review from "./TouristReview";
import { useTouristReviews } from "../../hooks/tourist/useTouristReviews";

vi.mock("../../hooks/tourist/useTouristReviews", () => ({
  useTouristReviews: vi.fn(),
}));

function hookState(overrides = {}) {
  return {
    visits: [],
    reviews: [],
    visitOptions: [{ value: "", label: "-- Select a visit --" }],
    visitID: "",
    rating: "5",
    comment: "",
    loading: false,
    submitting: false,
    error: "",
    success: "",
    changeVisit: vi.fn(),
    changeRating: vi.fn(),
    changeComment: vi.fn(),
    submitReview: vi.fn(),
    ...overrides,
  };
}

beforeEach(() => {
  vi.mocked(useTouristReviews).mockReset();
});

describe("TouristReview", () => {
  it("shows a loading state", () => {
    useTouristReviews.mockReturnValue(hookState({ loading: true }));

    render(<Review onCancel={vi.fn()} />);

    expect(screen.getByRole("heading", { name: "Leave a Review" })).toBeInTheDocument();
    expect(screen.getByText("Loading your visits...")).toBeInTheDocument();
  });

  it("shows an empty state when there are no completed visits", () => {
    useTouristReviews.mockReturnValue(hookState());

    render(<Review onCancel={vi.fn()} />);

    expect(
      screen.getByText("You have no completed visits to review yet.")
    ).toBeInTheDocument();
  });

  it("renders the form with visit and rating options", () => {
    useTouristReviews.mockReturnValue(
      hookState({
        visits: [{ visitaID: 1 }],
        visitOptions: [
          { value: "", label: "-- Select a visit --" },
          { value: "1", label: "Catedral" },
        ],
      })
    );

    render(<Review onCancel={vi.fn()} />);

    expect(screen.getByRole("option", { name: "Catedral" })).toBeInTheDocument();
    expect(screen.getByRole("option", { name: "⭐⭐⭐⭐⭐ (Excellent)" })).toBeInTheDocument();
    expect(screen.getByRole("option", { name: "⭐ (Poor)" })).toBeInTheDocument();
  });

  it("shows the alert messages from the hook", () => {
    useTouristReviews.mockReturnValue(
      hookState({ error: "Falta comentario", success: "¡Gracias!" })
    );

    render(<Review onCancel={vi.fn()} />);

    expect(screen.getByText("Falta comentario")).toBeInTheDocument();
    expect(screen.getByText("¡Gracias!")).toBeInTheDocument();
  });

  it("submits the review and forwards input changes", async () => {
    const user = userEvent.setup();
    const submitReview = vi.fn();
    const changeVisit = vi.fn();
    const changeRating = vi.fn();
    const changeComment = vi.fn();

    useTouristReviews.mockReturnValue(
      hookState({
        visits: [{ visitaID: 1 }],
        visitOptions: [
          { value: "", label: "-- Select a visit --" },
          { value: "1", label: "Catedral" },
        ],
        visitID: "1",
        comment: "Muy bueno",
        submitReview,
        changeVisit,
        changeRating,
        changeComment,
      })
    );

    render(<Review onCancel={vi.fn()} />);

    await user.selectOptions(screen.getByLabelText("Visit"), "1");
    await user.selectOptions(screen.getByLabelText("Rating (1-5 Stars)"), "4");
    await user.type(screen.getByLabelText("Your Comment"), "Muy bueno");
    await user.click(screen.getByRole("button", { name: "Submit Review" }));

    expect(changeVisit).toHaveBeenCalledWith("1");
    expect(changeRating).toHaveBeenCalledWith("4");
    expect(changeComment).toHaveBeenCalled();
    expect(submitReview).toHaveBeenCalledTimes(1);
  });

  it("disables submit while sending", () => {
    useTouristReviews.mockReturnValue(
      hookState({ visits: [{ visitaID: 1 }], submitting: true })
    );

    render(<Review onCancel={vi.fn()} />);

    expect(screen.getByRole("button", { name: "Sending..." })).toBeDisabled();
  });

  it("calls onCancel", async () => {
    const user = userEvent.setup();
    const onCancel = vi.fn();
    useTouristReviews.mockReturnValue(hookState({ visits: [{ visitaID: 1 }] }));

    render(<Review onCancel={onCancel} />);
    await user.click(screen.getByRole("button", { name: "Cancel" }));

    expect(onCancel).toHaveBeenCalledTimes(1);
  });

  it("renders the review history with stars and comments", () => {
    useTouristReviews.mockReturnValue(
      hookState({
        reviews: [
          {
            valoracionID: 10,
            puntuacion: 4,
            comentario: "Gran experiencia",
            fecha: "2026-03-01",
          },
        ],
      })
    );

    render(<Review onCancel={vi.fn()} />);

    expect(screen.getByText("My reviews")).toBeInTheDocument();
    expect(screen.getByText(/Gran experiencia/)).toBeInTheDocument();
    expect(screen.getByText(/⭐⭐⭐⭐/)).toBeInTheDocument();
  });
});
