import { render, screen, waitFor } from "@testing-library/react";
import userEvent from "@testing-library/user-event";
import { beforeEach, describe, expect, it, vi } from "vitest";

import AssignItineraryTouristForm from "./AssignItineraryTouristForm";
import { useAssignItineraryTourists } from "../../hooks/guide/useAssignItineraryTourists";

vi.mock("../../hooks/guide/useAssignItineraryTourists", () => ({
  useAssignItineraryTourists: vi.fn(),
}));

function hookState(overrides = {}) {
  return {
    saving: false,
    error: "",
    success: "",
    assignTourists: vi.fn(),
    clearMessages: vi.fn(),
    ...overrides,
  };
}

beforeEach(() => {
  vi.mocked(useAssignItineraryTourists).mockReset();
});

describe("AssignItineraryTouristForm", () => {
  it("renders the itinerary id input when no itineraries are provided", () => {
    useAssignItineraryTourists.mockReturnValue(hookState());

    render(<AssignItineraryTouristForm />);

    expect(screen.getByLabelText("Itinerary ID")).toBeInTheDocument();
  });

  it("renders an itinerary selector when itineraries are provided", () => {
    useAssignItineraryTourists.mockReturnValue(hookState());

    render(
      <AssignItineraryTouristForm
        itineraries={[
          { itinerarioID: 1, nombre: "Ruta Centro" },
          { ItinerarioID: 2 },
        ]}
      />
    );

    expect(screen.getByLabelText("Itinerary")).toBeInTheDocument();
    expect(screen.getByRole("option", { name: "Ruta Centro" })).toHaveValue("1");
    expect(screen.getByRole("option", { name: "Itinerary #2" })).toHaveValue("2");
  });

  it("uses the default itinerary id", () => {
    useAssignItineraryTourists.mockReturnValue(hookState());

    render(<AssignItineraryTouristForm defaultItineraryId={7} />);

    expect(screen.getByLabelText("Itinerary ID")).toHaveValue(7);
  });

  it("validates the itinerary id", async () => {
    const user = userEvent.setup();
    const assignTourists = vi.fn();
    useAssignItineraryTourists.mockReturnValue(hookState({ assignTourists }));

    render(<AssignItineraryTouristForm />);
    await user.type(screen.getByLabelText("Itinerary ID"), "0");
    await user.type(screen.getByLabelText("Tourist IDs (comma-separated)"), "8");
    await user.click(screen.getByRole("button", { name: "Assign Tourists" }));

    expect(
      screen.getByText("Selecciona o ingresa un ID de itinerario válido.")
    ).toBeInTheDocument();
    expect(assignTourists).not.toHaveBeenCalled();
  });

  it("requires at least one tourist id", async () => {
    const user = userEvent.setup();
    const assignTourists = vi.fn();
    useAssignItineraryTourists.mockReturnValue(hookState({ assignTourists }));

    render(<AssignItineraryTouristForm defaultItineraryId={4} />);
    await user.type(screen.getByLabelText("Tourist IDs (comma-separated)"), " , ");
    await user.click(screen.getByRole("button", { name: "Assign Tourists" }));

    expect(screen.getByText("Ingresa al menos un ID de turista.")).toBeInTheDocument();
    expect(assignTourists).not.toHaveBeenCalled();
  });

  it("rejects invalid tourist ids", async () => {
    const user = userEvent.setup();
    const assignTourists = vi.fn();
    useAssignItineraryTourists.mockReturnValue(hookState({ assignTourists }));

    render(<AssignItineraryTouristForm defaultItineraryId={4} />);
    await user.type(
      screen.getByLabelText("Tourist IDs (comma-separated)"),
      "8, abc"
    );
    await user.click(screen.getByRole("button", { name: "Assign Tourists" }));

    expect(
      screen.getByText('El ID de turista "abc" no es válido.')
    ).toBeInTheDocument();
    expect(assignTourists).not.toHaveBeenCalled();
  });

  it("assigns unique tourists with an assignment timestamp", async () => {
    const user = userEvent.setup();
    const assignTourists = vi.fn().mockResolvedValue(true);
    const onAssigned = vi.fn();
    useAssignItineraryTourists.mockReturnValue(hookState({ assignTourists }));

    render(
      <AssignItineraryTouristForm defaultItineraryId={4} onAssigned={onAssigned} />
    );
    await user.type(
      screen.getByLabelText("Tourist IDs (comma-separated)"),
      "8, 12, 8"
    );
    await user.click(screen.getByRole("button", { name: "Assign Tourists" }));

    await waitFor(() => expect(assignTourists).toHaveBeenCalledTimes(1));

    const [itineraryId, payload] = assignTourists.mock.calls[0];
    expect(itineraryId).toBe(4);
    expect(payload).toHaveLength(2);
    expect(payload[0]).toEqual({
      TuristaID: 8,
      FechaAsignacion: expect.any(String),
    });
    expect(payload[1].TuristaID).toBe(12);
    expect(Number.isNaN(Date.parse(payload[0].FechaAsignacion))).toBe(false);
    expect(onAssigned).toHaveBeenCalledWith({ itineraryId: 4, touristIds: [8, 12] });
    expect(screen.getByLabelText("Tourist IDs (comma-separated)")).toHaveValue("");
  });

  it("skips onAssigned when the assignment fails", async () => {
    const user = userEvent.setup();
    const assignTourists = vi.fn().mockResolvedValue(false);
    const onAssigned = vi.fn();
    useAssignItineraryTourists.mockReturnValue(hookState({ assignTourists }));

    render(
      <AssignItineraryTouristForm defaultItineraryId={4} onAssigned={onAssigned} />
    );
    await user.type(screen.getByLabelText("Tourist IDs (comma-separated)"), "8");
    await user.click(screen.getByRole("button", { name: "Assign Tourists" }));

    await waitFor(() => expect(assignTourists).toHaveBeenCalled());
    expect(onAssigned).not.toHaveBeenCalled();
  });

  it("shows hook messages and disables submit while saving", () => {
    useAssignItineraryTourists.mockReturnValue(
      hookState({ error: "Error de red", success: "Asignado", saving: true })
    );

    render(<AssignItineraryTouristForm defaultItineraryId={4} />);

    expect(screen.getByText("Error de red")).toBeInTheDocument();
    expect(screen.getByText("Asignado")).toBeInTheDocument();
    expect(screen.getByRole("button", { name: "Assigning..." })).toBeDisabled();
  });
});
