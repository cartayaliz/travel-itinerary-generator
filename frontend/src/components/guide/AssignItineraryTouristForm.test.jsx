import { render, screen, waitFor } from "@testing-library/react";
import userEvent from "@testing-library/user-event";
import { beforeEach, describe, expect, it, vi } from "vitest";

import AssignItineraryTouristForm from "./AssignItineraryTouristForm";
import { useAssignItineraryTourists } from "../../hooks/guide/useAssignItineraryTourists";
import { obtenerTuristas } from "../../services/turistaService";
import { obtenerGrupos } from "../../services/gruposService";

vi.mock("../../hooks/guide/useAssignItineraryTourists", () => ({
  useAssignItineraryTourists: vi.fn(),
}));

vi.mock("../../services/turistaService", () => ({
  obtenerTuristas: vi.fn(),
}));

vi.mock("../../services/gruposService", () => ({
  obtenerGrupos: vi.fn(),
}));

const TURISTAS = [
  { UsuarioID: 8, Nombre: "Ana García", UserName: "ana", GrupoID: null },
  { UsuarioID: 12, Nombre: "Luis García", UserName: "luis", GrupoID: 1 },
  { UsuarioID: 13, Nombre: "Pablo García", UserName: "pablo", GrupoID: 1 },
];

const GRUPOS = [{ GrupoID: 1, Nombre: "Familia García" }];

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

/** Espera a que el listado de turistas se haya cargado en el DOM. */
async function cargarTuristas() {
  return screen.findByRole("checkbox", { name: /Ana García \(ana\)/ });
}

beforeEach(() => {
  vi.mocked(useAssignItineraryTourists).mockReset();
  vi.mocked(obtenerTuristas).mockResolvedValue(TURISTAS);
  vi.mocked(obtenerGrupos).mockResolvedValue(GRUPOS);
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

  it("lists tourists with their current group", async () => {
    useAssignItineraryTourists.mockReturnValue(hookState());

    render(<AssignItineraryTouristForm />);

    expect(await cargarTuristas()).toBeInTheDocument();
    expect(
      screen.getByRole("checkbox", { name: /Luis García \(luis\)/ })
    ).toBeInTheDocument();
    expect(screen.getByText("0 seleccionado(s)")).toBeInTheDocument();
  });

  it("validates the itinerary id", async () => {
    const user = userEvent.setup();
    const assignTourists = vi.fn();
    useAssignItineraryTourists.mockReturnValue(hookState({ assignTourists }));

    render(<AssignItineraryTouristForm />);
    await cargarTuristas();
    await user.type(screen.getByLabelText("Itinerary ID"), "0");
    await user.click(
      screen.getByRole("checkbox", { name: /Ana García \(ana\)/ })
    );
    await user.click(screen.getByRole("button", { name: "Assign Tourists" }));

    expect(
      screen.getByText("Selecciona o ingresa un ID de itinerario válido.")
    ).toBeInTheDocument();
    expect(assignTourists).not.toHaveBeenCalled();
  });

  it("requires at least one tourist", async () => {
    const user = userEvent.setup();
    const assignTourists = vi.fn();
    useAssignItineraryTourists.mockReturnValue(hookState({ assignTourists }));

    render(<AssignItineraryTouristForm defaultItineraryId={4} />);
    await cargarTuristas();
    await user.click(screen.getByRole("button", { name: "Assign Tourists" }));

    expect(screen.getByText("Selecciona al menos un turista.")).toBeInTheDocument();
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
    await cargarTuristas();
    await user.click(
      screen.getByRole("checkbox", { name: /Ana García \(ana\)/ })
    );
    await user.click(
      screen.getByRole("checkbox", { name: /Luis García \(luis\)/ })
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
    await waitFor(() =>
      expect(
        screen.getByRole("checkbox", { name: /Ana García \(ana\)/ })
      ).not.toBeChecked()
    );
    expect(screen.getByText("0 seleccionado(s)")).toBeInTheDocument();
  });

  it("skips onAssigned when the assignment fails", async () => {
    const user = userEvent.setup();
    const assignTourists = vi.fn().mockResolvedValue(false);
    const onAssigned = vi.fn();
    useAssignItineraryTourists.mockReturnValue(hookState({ assignTourists }));

    render(
      <AssignItineraryTouristForm defaultItineraryId={4} onAssigned={onAssigned} />
    );
    await cargarTuristas();
    await user.click(
      screen.getByRole("checkbox", { name: /Ana García \(ana\)/ })
    );
    await user.click(screen.getByRole("button", { name: "Assign Tourists" }));

    await waitFor(() => expect(assignTourists).toHaveBeenCalled());
    expect(onAssigned).not.toHaveBeenCalled();
  });

  it("adds every member of a group with the quick add button", async () => {
    const user = userEvent.setup();
    useAssignItineraryTourists.mockReturnValue(hookState());

    render(<AssignItineraryTouristForm defaultItineraryId={4} />);
    await cargarTuristas();

    await user.selectOptions(
      screen.getByLabelText("Quick add: whole group"),
      "1"
    );
    await user.click(screen.getByRole("button", { name: "Add" }));

    expect(
      screen.getByRole("checkbox", { name: /Luis García \(luis\)/ })
    ).toBeChecked();
    expect(
      screen.getByRole("checkbox", { name: /Pablo García \(pablo\)/ })
    ).toBeChecked();
    expect(screen.getByText("2 seleccionado(s)")).toBeInTheDocument();
  });

  it("selects the members of a travel group when it is chosen", async () => {
    const user = userEvent.setup();
    useAssignItineraryTourists.mockReturnValue(hookState());

    render(<AssignItineraryTouristForm defaultItineraryId={4} />);
    await cargarTuristas();

    await user.selectOptions(screen.getByLabelText("Travel group"), "1");

    expect(
      screen.getByRole("checkbox", { name: /Luis García \(luis\)/ })
    ).toBeChecked();
    expect(
      screen.getByRole("checkbox", { name: /Pablo García \(pablo\)/ })
    ).toBeChecked();
    expect(
      screen.getByRole("checkbox", { name: /Ana García \(ana\)/ })
    ).not.toBeChecked();
  });

  it("shows hook messages and disables submit while saving", async () => {
    useAssignItineraryTourists.mockReturnValue(
      hookState({ error: "Error de red", success: "Asignado", saving: true })
    );

    render(<AssignItineraryTouristForm defaultItineraryId={4} />);
    await cargarTuristas();

    expect(screen.getByText("Error de red")).toBeInTheDocument();
    expect(screen.getByText("Asignado")).toBeInTheDocument();
    expect(screen.getByRole("button", { name: "Assigning..." })).toBeDisabled();
  });
});
