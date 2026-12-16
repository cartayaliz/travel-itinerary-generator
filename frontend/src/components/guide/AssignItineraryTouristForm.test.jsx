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
    assignTourists: vi.fn().mockResolvedValue(true),
    clearMessages: vi.fn(),
    ...overrides,
  };
}

async function loadTourists() {
  return screen.findByRole("checkbox", { name: /Ana García/ });
}

beforeEach(() => {
  vi.mocked(useAssignItineraryTourists).mockReset();
  vi.mocked(obtenerTuristas).mockReset().mockResolvedValue(TURISTAS);
  vi.mocked(obtenerGrupos).mockReset().mockResolvedValue(GRUPOS);
});

describe("AssignItineraryTouristForm", () => {
  it("shows an itinerary ID field when no itinerary list is provided", () => {
    useAssignItineraryTourists.mockReturnValue(hookState());

    render(<AssignItineraryTouristForm />);

    expect(screen.getByLabelText("Itinerary ID")).toBeInTheDocument();
  });

  it("uses a selector when itineraries are provided", () => {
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

  it("uses the default itinerary ID", () => {
    useAssignItineraryTourists.mockReturnValue(hookState());

    render(<AssignItineraryTouristForm defaultItineraryId={7} />);

    expect(screen.getByLabelText("Itinerary ID")).toHaveValue(7);
  });

  it("shows tourists with their current group in a compact picker", async () => {
    useAssignItineraryTourists.mockReturnValue(hookState());

    render(<AssignItineraryTouristForm />);

    expect(await loadTourists()).toBeInTheDocument();
    expect(screen.getAllByText("Familia García")).toHaveLength(2);
    expect(screen.getByText("0 selected")).toBeInTheDocument();
    expect(screen.getByLabelText("Search tourists")).toBeInTheDocument();
  });

  it("validates the itinerary ID", async () => {
    const user = userEvent.setup();
    const assignTourists = vi.fn();

    useAssignItineraryTourists.mockReturnValue(
      hookState({ assignTourists })
    );

    render(<AssignItineraryTouristForm />);

    await loadTourists();

    await user.type(screen.getByLabelText("Itinerary ID"), "0");
    await user.click(screen.getByRole("checkbox", { name: /Ana García/ }));
    await user.click(screen.getByRole("button", { name: "Add tourists" }));

    expect(screen.getByText("Select a valid itinerary.")).toBeInTheDocument();
    expect(assignTourists).not.toHaveBeenCalled();
  });

  it("requires at least one tourist", async () => {
    const user = userEvent.setup();
    const assignTourists = vi.fn();

    useAssignItineraryTourists.mockReturnValue(
      hookState({ assignTourists })
    );

    render(<AssignItineraryTouristForm defaultItineraryId={4} />);

    await loadTourists();

    await user.click(screen.getByRole("button", { name: "Add tourists" }));

    expect(screen.getByText("Select at least one tourist.")).toBeInTheDocument();
    expect(assignTourists).not.toHaveBeenCalled();
  });

  it("adds only selected tourists and resets selection after success", async () => {
    const user = userEvent.setup();
    const assignTourists = vi.fn().mockResolvedValue(true);
    const onAssigned = vi.fn();

    useAssignItineraryTourists.mockReturnValue(
      hookState({ assignTourists })
    );

    render(
      <AssignItineraryTouristForm
        defaultItineraryId={4}
        onAssigned={onAssigned}
      />
    );

    await loadTourists();

    await user.click(screen.getByRole("checkbox", { name: /Ana García/ }));
    await user.click(screen.getByRole("checkbox", { name: /Luis García/ }));
    await user.click(screen.getByRole("button", { name: "Add tourists" }));

    await waitFor(() => expect(assignTourists).toHaveBeenCalledTimes(1));

    const [itineraryId, payload, group] = assignTourists.mock.calls[0];

    expect(itineraryId).toBe(4);
    expect(payload).toHaveLength(2);
    expect(payload.map((item) => item.TuristaID)).toEqual([8, 12]);
    expect(payload[0].FechaAsignacion).toEqual(expect.any(String));
    expect(Number.isNaN(Date.parse(payload[0].FechaAsignacion))).toBe(false);
    expect(group).toEqual({});

    expect(onAssigned).toHaveBeenCalledWith({
      itineraryId: 4,
      touristIds: [8, 12],
    });

    await waitFor(() =>
      expect(screen.getByText("0 selected")).toBeInTheDocument()
    );
  });

  it("adds all members from a group without changing their group", async () => {
    const user = userEvent.setup();
    const assignTourists = vi.fn().mockResolvedValue(true);

    useAssignItineraryTourists.mockReturnValue(
      hookState({ assignTourists })
    );

    render(<AssignItineraryTouristForm defaultItineraryId={4} />);

    await loadTourists();

    await user.selectOptions(
      screen.getByLabelText("Add members from a group"),
      "1"
    );

    await user.click(screen.getByRole("button", { name: "Add group" }));

    expect(
      screen.getByRole("checkbox", { name: /Luis García/ })
    ).toBeChecked();

    expect(
      screen.getByRole("checkbox", { name: /Pablo García/ })
    ).toBeChecked();

    expect(
      screen.getByRole("checkbox", { name: /Ana García/ })
    ).not.toBeChecked();

    await user.click(screen.getByRole("button", { name: "Add tourists" }));

    await waitFor(() => expect(assignTourists).toHaveBeenCalled());

    expect(assignTourists.mock.calls[0][2]).toEqual({});
  });

  it("does not transfer manually selected tourists unless group changes are enabled", async () => {
    const user = userEvent.setup();
    const assignTourists = vi.fn().mockResolvedValue(true);

    const tourists = [
      { UsuarioID: 8, Nombre: "Ana García", UserName: "ana", GrupoID: 2 },
      ...TURISTAS.slice(1),
    ];

    vi.mocked(obtenerTuristas).mockResolvedValue(tourists);

    vi.mocked(obtenerGrupos).mockResolvedValue([
      ...GRUPOS,
      { GrupoID: 2, Nombre: "Amigos" },
    ]);

    useAssignItineraryTourists.mockReturnValue(
      hookState({ assignTourists })
    );

    render(<AssignItineraryTouristForm defaultItineraryId={4} />);

    await loadTourists();

    await user.click(screen.getByRole("checkbox", { name: /Ana García/ }));

    expect(screen.getByText("1 selected")).toBeInTheDocument();

    await user.click(
      screen.getByRole("checkbox", {
        name: /Also update their travel group/,
      })
    );

    await user.selectOptions(
      screen.getByLabelText("Destination group"),
      "1"
    );

    expect(
      screen.getByRole("checkbox", { name: /Ana García/ })
    ).toBeChecked();

    expect(
      screen.getByText(/1 selected tourist\(s\) will be moved/)
    ).toBeInTheDocument();

    await user.click(screen.getByRole("button", { name: "Add tourists" }));

    await waitFor(() => expect(assignTourists).toHaveBeenCalled());

    expect(
      assignTourists.mock.calls[0][1].map((item) => item.TuristaID)
    ).toEqual([8]);

    expect(assignTourists.mock.calls[0][2]).toEqual({ grupoId: 1 });
  });

  it("requires a destination when group changes are enabled", async () => {
    const user = userEvent.setup();
    const assignTourists = vi.fn();

    useAssignItineraryTourists.mockReturnValue(
      hookState({ assignTourists })
    );

    render(<AssignItineraryTouristForm defaultItineraryId={4} />);

    await loadTourists();

    await user.click(screen.getByRole("checkbox", { name: /Ana García/ }));

    await user.click(
      screen.getByRole("checkbox", {
        name: /Also update their travel group/,
      })
    );

    await user.click(screen.getByRole("button", { name: "Add tourists" }));

    expect(
      screen.getByText(
        "Choose the destination group or turn off the group update."
      )
    ).toBeInTheDocument();

    expect(assignTourists).not.toHaveBeenCalled();
  });

  it("keeps the selection when the assignment fails", async () => {
    const user = userEvent.setup();
    const assignTourists = vi.fn().mockResolvedValue(false);
    const onAssigned = vi.fn();

    useAssignItineraryTourists.mockReturnValue(
      hookState({ assignTourists })
    );

    render(
      <AssignItineraryTouristForm
        defaultItineraryId={4}
        onAssigned={onAssigned}
      />
    );

    await loadTourists();

    await user.click(screen.getByRole("checkbox", { name: /Ana García/ }));
    await user.click(screen.getByRole("button", { name: "Add tourists" }));

    await waitFor(() => expect(assignTourists).toHaveBeenCalled());

    expect(onAssigned).not.toHaveBeenCalled();

    expect(
      screen.getByRole("checkbox", { name: /Ana García/ })
    ).toBeChecked();
  });

  it("shows hook messages and disables submit while saving", async () => {
    useAssignItineraryTourists.mockReturnValue(
      hookState({
        error: "Network error",
        success: "Added",
        saving: true,
      })
    );

    render(<AssignItineraryTouristForm defaultItineraryId={4} />);

    await loadTourists();

    expect(screen.getByText("Network error")).toBeInTheDocument();
    expect(screen.getByText("Added")).toBeInTheDocument();
    expect(
      screen.getByRole("button", { name: "Adding..." })
    ).toBeDisabled();
  });

  it("disables submit when tourists failed to load", async () => {
    vi.mocked(obtenerTuristas).mockRejectedValue(
      new Error("tourists unavailable")
    );

    useAssignItineraryTourists.mockReturnValue(hookState());

    render(<AssignItineraryTouristForm defaultItineraryId={4} />);

    expect(
      await screen.findByText("tourists unavailable")
    ).toBeInTheDocument();

    expect(
      screen.getByRole("button", { name: "Add tourists" })
    ).toBeDisabled();
  });
});
