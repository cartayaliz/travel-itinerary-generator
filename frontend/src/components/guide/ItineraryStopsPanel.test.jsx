import { render, screen, waitFor } from "@testing-library/react";
import userEvent from "@testing-library/user-event";
import { beforeEach, describe, expect, it, vi } from "vitest";

import ItineraryStopsPanel from "./ItineraryStopsPanel";
import { useGuideItineraries } from "../../hooks/guide/useGuideItineraries";
import { useGuideItineraryStops } from "../../hooks/guide/useGuideItineraryStops";
import { esVisitaCompletada } from "../../services/turistaService";
import { obtenerTuristasAsignados } from "../../services/itinerarioService";

vi.mock("../../hooks/guide/useGuideItineraries", () => ({
  useGuideItineraries: vi.fn(),
}));

vi.mock("../../hooks/guide/useGuideItineraryStops", () => ({
  useGuideItineraryStops: vi.fn(),
}));

vi.mock("../../services/turistaService", () => ({
  esVisitaCompletada: vi.fn(),
  EstadoVisita: { Completada: 1, Abandonada: 2 },
}));

vi.mock("../../services/itinerarioService", () => ({
  obtenerTuristasAsignados: vi.fn(),
}));

const ITINERARIES = [
  { itinerarioID: 1, nombre: "Ruta Centro" },
  { itinerarioID: 2, nombre: "Ruta Sur" },
];

const STOPS = [
  {
    paradaID: 11,
    nombre: "Catedral",
    horaInicio: "09:00:00",
    tipoActividad: "Visita",
    itinerarioID: 1,
  },
  {
    paradaID: 12,
    nombre: "Museo",
    horarioApertura: "10:00:00",
    horarioCierre: "18:00:00",
    itinerarioID: 1,
  },
  { paradaID: 13, nombre: "Plaza", itinerarioID: 1 },
];

function itinerariesState(overrides = {}) {
  return {
    itineraries: ITINERARIES,
    loading: false,
    error: "",
    ...overrides,
  };
}

function stopsState(overrides = {}) {
  return {
    stops: STOPS,
    visits: [],
    loading: false,
    error: "",
    success: "",
    savingStopId: null,
    markStopAsVisited: vi.fn(),
    ...overrides,
  };
}

beforeEach(() => {
  vi.mocked(useGuideItineraries).mockReset();
  vi.mocked(useGuideItineraryStops).mockReset();
  vi.mocked(esVisitaCompletada).mockReset();
  vi.mocked(esVisitaCompletada).mockReturnValue(false);
  vi.mocked(obtenerTuristasAsignados).mockReset();
  vi.mocked(obtenerTuristasAsignados).mockResolvedValue([]);
});

describe("ItineraryStopsPanel", () => {
  it("renders an accessible dialog with the itinerary selector", () => {
    useGuideItineraries.mockReturnValue(itinerariesState());
    useGuideItineraryStops.mockReturnValue(stopsState());

    render(<ItineraryStopsPanel onClose={vi.fn()} />);

    expect(
      screen.getByRole("dialog", { name: "Paradas por itinerario" })
    ).toBeInTheDocument();
    expect(screen.getByRole("option", { name: "Ruta Centro" })).toBeInTheDocument();
    expect(
      screen.getByText("Selecciona un itinerario para ver sus paradas.")
    ).toBeInTheDocument();
  });

  it("disables the selector while itineraries load", () => {
    useGuideItineraries.mockReturnValue(
      itinerariesState({ loading: true, itineraries: [] })
    );
    useGuideItineraryStops.mockReturnValue(stopsState());

    render(<ItineraryStopsPanel onClose={vi.fn()} />);

    expect(screen.getByLabelText("Itinerario")).toBeDisabled();
    expect(screen.getByRole("option", { name: "Cargando..." })).toBeInTheDocument();
  });

  it("disables the selector when there are no itineraries", () => {
    useGuideItineraries.mockReturnValue(itinerariesState({ itineraries: [] }));
    useGuideItineraryStops.mockReturnValue(stopsState());

    render(<ItineraryStopsPanel onClose={vi.fn()} />);

    expect(screen.getByLabelText("Itinerario")).toBeDisabled();
  });

  it("shows the stops of the selected itinerary", async () => {
    const user = userEvent.setup();
    useGuideItineraries.mockReturnValue(itinerariesState());
    useGuideItineraryStops.mockReturnValue(stopsState());

    render(<ItineraryStopsPanel onClose={vi.fn()} />);
    await user.selectOptions(screen.getByLabelText("Itinerario"), "1");

    expect(screen.getByText("1. Catedral")).toBeInTheDocument();
    expect(screen.getByText("Start: 09:00")).toBeInTheDocument();
    expect(screen.getByText("2. Museo")).toBeInTheDocument();
    expect(screen.getByText("Hours: 10:00 - 18:00")).toBeInTheDocument();
    expect(screen.getByText("3. Plaza")).toBeInTheDocument();
    expect(screen.getByText("Schedule not available")).toBeInTheDocument();
    expect(screen.getByText("Tipo: Visita")).toBeInTheDocument();
    expect(useGuideItineraryStops).toHaveBeenLastCalledWith("1");
  });

  it("shows loading and empty states for stops", async () => {
    const user = userEvent.setup();
    useGuideItineraries.mockReturnValue(itinerariesState());
    useGuideItineraryStops.mockReturnValue(stopsState({ loading: true }));

    const { rerender } = render(<ItineraryStopsPanel onClose={vi.fn()} />);
    await user.selectOptions(screen.getByLabelText("Itinerario"), "1");
    expect(screen.getByText("Cargando paradas...")).toBeInTheDocument();

    useGuideItineraryStops.mockReturnValue(stopsState({ stops: [] }));
    rerender(<ItineraryStopsPanel onClose={vi.fn()} />);
    expect(
      screen.getByText("Este itinerario no tiene paradas asignadas.")
    ).toBeInTheDocument();
  });

  it("marks a stop as visited for the given tourist", async () => {
    const user = userEvent.setup();
    const markStopAsVisited = vi.fn();
    vi.mocked(obtenerTuristasAsignados).mockResolvedValue([
      { userName: "turista7", nombre: "Turista 7" },
    ]);
    useGuideItineraries.mockReturnValue(itinerariesState());
    useGuideItineraryStops.mockReturnValue(
      stopsState({
        markStopAsVisited,
        visits: [
          {
            itinerarioID: 1,
            turistaUserName: "turista7",
            paradaID: 11,
            estado: 1,
          },
        ],
      })
    );

    render(<ItineraryStopsPanel onClose={vi.fn()} />);
    await user.selectOptions(screen.getByLabelText("Itinerario"), "1");
    await waitFor(() =>
      expect(
        screen.getByRole("option", { name: /Turista 7 \(turista7\)/ })
      ).toBeInTheDocument()
    );
    await user.selectOptions(
      screen.getByLabelText("Turista (username)"),
      "turista7"
    );

    const buttons = screen.getAllByRole("button", {
      name: "Marcar como visitada",
    });
    await user.click(buttons[0]);

    expect(markStopAsVisited).toHaveBeenCalledWith(11, "turista7");
  });

  it("renders visited stops as completed", async () => {
    const user = userEvent.setup();
    vi.mocked(obtenerTuristasAsignados).mockResolvedValue([
      { userName: "turista7", nombre: "Turista 7" },
    ]);
    useGuideItineraries.mockReturnValue(itinerariesState());
    useGuideItineraryStops.mockReturnValue(
      stopsState({
        visits: [
          {
            itinerarioID: 1,
            turistaUserName: "turista7",
            paradaID: 11,
            estado: 1,
          },
        ],
      })
    );
    vi.mocked(esVisitaCompletada).mockReturnValue(true);

    render(<ItineraryStopsPanel onClose={vi.fn()} />);
    await user.selectOptions(screen.getByLabelText("Itinerario"), "1");
    await waitFor(() =>
      expect(
        screen.getByRole("option", { name: /Turista 7 \(turista7\)/ })
      ).toBeInTheDocument()
    );
    await user.selectOptions(
      screen.getByLabelText("Turista (username)"),
      "turista7"
    );

    expect(screen.getByText("Visitada", { selector: "span" })).toBeInTheDocument();
    expect(screen.getByRole("button", { name: "Visitada" })).toBeDisabled();
    expect(esVisitaCompletada).toHaveBeenCalled();
  });

  it("shows hook errors and successes", () => {
    useGuideItineraries.mockReturnValue(itinerariesState());
    useGuideItineraryStops.mockReturnValue(
      stopsState({ error: "Error de paradas", success: "Visita registrada" })
    );

    render(<ItineraryStopsPanel onClose={vi.fn()} />);

    expect(screen.getByRole("alert")).toHaveTextContent("Error de paradas");
    expect(screen.getByRole("status")).toHaveTextContent("Visita registrada");
  });

  it("prefers the itineraries error over the stops error", () => {
    useGuideItineraries.mockReturnValue(
      itinerariesState({ error: "Error de itinerarios" })
    );
    useGuideItineraryStops.mockReturnValue(stopsState({ error: "Error de paradas" }));

    render(<ItineraryStopsPanel onClose={vi.fn()} />);

    expect(screen.getByRole("alert")).toHaveTextContent("Error de itinerarios");
    expect(screen.queryByText("Error de paradas")).not.toBeInTheDocument();
  });

  it("marks the stop being saved", async () => {
    const user = userEvent.setup();
    useGuideItineraries.mockReturnValue(itinerariesState());
    useGuideItineraryStops.mockReturnValue(stopsState({ savingStopId: 11 }));

    render(<ItineraryStopsPanel onClose={vi.fn()} />);
    await user.selectOptions(screen.getByLabelText("Itinerario"), "1");
    await user.type(screen.getByLabelText("Turista (username)"), "turista7");

    expect(screen.getByRole("button", { name: "Guardando..." })).toBeDisabled();
  });

  it("closes through the Cerrar button", async () => {
    const user = userEvent.setup();
    const onClose = vi.fn();
    useGuideItineraries.mockReturnValue(itinerariesState());
    useGuideItineraryStops.mockReturnValue(stopsState());

    render(<ItineraryStopsPanel onClose={onClose} />);
    await user.click(screen.getByRole("button", { name: "Cerrar" }));

    await waitFor(() => expect(onClose).toHaveBeenCalledTimes(1));
  });
});