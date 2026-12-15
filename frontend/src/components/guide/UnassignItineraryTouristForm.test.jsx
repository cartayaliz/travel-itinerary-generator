import { render, screen, waitFor } from "@testing-library/react";
import userEvent from "@testing-library/user-event";
import { beforeEach, describe, expect, it, vi } from "vitest";

import UnassignItineraryTouristForm from "./UnassignItineraryTouristForm";
import { useAssignItineraryTourists } from "../../hooks/guide/useAssignItineraryTourists";

vi.mock("../../hooks/guide/useAssignItineraryTourists", () => ({
  useAssignItineraryTourists: vi.fn(),
}));

function hookState(overrides = {}) {
  return {
    saving: false,
    error: "",
    success: "",
    desasignarTuristas: vi.fn(),
    clearMessages: vi.fn(),
    ...overrides,
  };
}

beforeEach(() => {
  vi.mocked(useAssignItineraryTourists).mockReset();
});

describe("UnassignItineraryTouristForm", () => {
  it("renderiza el input de itinerario cuando no hay lista", () => {
    useAssignItineraryTourists.mockReturnValue(hookState());

    render(<UnassignItineraryTouristForm />);

    expect(screen.getByLabelText("Itinerary ID")).toBeInTheDocument();
  });

  it("renderiza el selector de itinerarios cuando se proveen", () => {
    useAssignItineraryTourists.mockReturnValue(hookState());

    render(
      <UnassignItineraryTouristForm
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

  it("usa el id de itinerario por defecto", () => {
    useAssignItineraryTourists.mockReturnValue(hookState());

    render(<UnassignItineraryTouristForm defaultItineraryId={7} />);

    expect(screen.getByLabelText("Itinerary ID")).toHaveValue(7);
  });

  it("valida el id de itinerario", async () => {
    const user = userEvent.setup();
    const desasignarTuristas = vi.fn();
    useAssignItineraryTourists.mockReturnValue(hookState({ desasignarTuristas }));

    render(<UnassignItineraryTouristForm />);
    await user.type(screen.getByLabelText("Itinerary ID"), "0");
    await user.type(
      screen.getByLabelText("Tourist IDs to remove (comma-separated)"),
      "8"
    );
    await user.click(screen.getByRole("button", { name: "Remove Tourists" }));

    expect(
      screen.getByText("Selecciona o ingresa un ID de itinerario válido.")
    ).toBeInTheDocument();
    expect(desasignarTuristas).not.toHaveBeenCalled();
  });

  it("exige al menos un turista", async () => {
    const user = userEvent.setup();
    const desasignarTuristas = vi.fn();
    useAssignItineraryTourists.mockReturnValue(hookState({ desasignarTuristas }));

    render(<UnassignItineraryTouristForm defaultItineraryId={4} />);
    await user.type(
      screen.getByLabelText("Tourist IDs to remove (comma-separated)"),
      " , "
    );
    await user.click(screen.getByRole("button", { name: "Remove Tourists" }));

    expect(screen.getByText("Ingresa al menos un ID de turista.")).toBeInTheDocument();
    expect(desasignarTuristas).not.toHaveBeenCalled();
  });

  it("rechaza ids inválidos", async () => {
    const user = userEvent.setup();
    const desasignarTuristas = vi.fn();
    useAssignItineraryTourists.mockReturnValue(hookState({ desasignarTuristas }));

    render(<UnassignItineraryTouristForm defaultItineraryId={4} />);
    await user.type(
      screen.getByLabelText("Tourist IDs to remove (comma-separated)"),
      "8, abc"
    );
    await user.click(screen.getByRole("button", { name: "Remove Tourists" }));

    expect(
      screen.getByText('El ID de turista "abc" no es válido.')
    ).toBeInTheDocument();
    expect(desasignarTuristas).not.toHaveBeenCalled();
  });

  it("desasigna ids únicos y limpia el campo al éxito", async () => {
    const user = userEvent.setup();
    const desasignarTuristas = vi.fn().mockResolvedValue(true);
    const onUnassigned = vi.fn();
    const clearMessages = vi.fn();
    useAssignItineraryTourists.mockReturnValue(
      hookState({ desasignarTuristas, clearMessages })
    );

    render(
      <UnassignItineraryTouristForm
        defaultItineraryId={4}
        onUnassigned={onUnassigned}
      />
    );

    const input = screen.getByLabelText("Tourist IDs to remove (comma-separated)");
    await user.type(input, "8, 12, 8");
    await user.click(screen.getByRole("button", { name: "Remove Tourists" }));

    await waitFor(() =>
      expect(desasignarTuristas).toHaveBeenCalledWith(4, [8, 12])
    );
    expect(onUnassigned).toHaveBeenCalledWith({
      itineraryId: 4,
      touristIds: [8, 12],
    });
    expect(clearMessages).toHaveBeenCalled();
    expect(input).toHaveValue("");
  });

  it("no llama a onUnassigned si falla", async () => {
    const user = userEvent.setup();
    const desasignarTuristas = vi.fn().mockResolvedValue(false);
    const onUnassigned = vi.fn();
    useAssignItineraryTourists.mockReturnValue(hookState({ desasignarTuristas }));

    render(
      <UnassignItineraryTouristForm defaultItineraryId={4} onUnassigned={onUnassigned} />
    );
    await user.type(screen.getByLabelText("Tourist IDs to remove (comma-separated)"), "8");
    await user.click(screen.getByRole("button", { name: "Remove Tourists" }));

    await waitFor(() => expect(desasignarTuristas).toHaveBeenCalled());
    expect(onUnassigned).not.toHaveBeenCalled();
  });

  it("muestra mensajes del hook y deshabilita al guardar", () => {
    useAssignItineraryTourists.mockReturnValue(
      hookState({ error: "Error de red", success: "Listo", saving: true })
    );

    render(<UnassignItineraryTouristForm defaultItineraryId={4} />);

    expect(screen.getByText("Error de red")).toBeInTheDocument();
    expect(screen.getByText("Listo")).toBeInTheDocument();
    expect(screen.getByRole("button", { name: "Removing..." })).toBeDisabled();
  });
});
