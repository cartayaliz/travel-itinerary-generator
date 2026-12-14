import { render, screen } from "@testing-library/react";
import { beforeEach, describe, expect, it, vi } from "vitest";

import TouristItineraryTab from "./TouristItineraryTab";
import { useTouristItinerary } from "../../hooks/tourist/useTouristItinerary";

vi.mock("../../hooks/tourist/useTouristItinerary", () => ({
  useTouristItinerary: vi.fn(),
}));

vi.mock("../../components/ExportButton", () => ({
  default: ({ elementId, fileName }) => (
    <button type="button" title="Export to PDF" data-element={elementId} data-file={fileName}>
      ⬇️
    </button>
  ),
}));

function hookState(overrides = {}) {
  return {
    itineraries: [],
    loading: false,
    error: "",
    getVisitStatus: vi.fn().mockReturnValue(null),
    ...overrides,
  };
}

beforeEach(() => {
  vi.mocked(useTouristItinerary).mockReset();
});

describe("TouristItineraryTab", () => {
  it("muestra el estado de carga", () => {
    useTouristItinerary.mockReturnValue(hookState({ loading: true }));

    render(<TouristItineraryTab />);

    expect(screen.getByText("Loading your itinerary...")).toBeInTheDocument();
  });

  it("muestra el estado vacío y no ofrece exportar", () => {
    useTouristItinerary.mockReturnValue(hookState());

    render(<TouristItineraryTab />);

    expect(
      screen.getByText("You have no itineraries assigned yet.")
    ).toBeInTheDocument();
    expect(screen.queryByTitle("Export to PDF")).not.toBeInTheDocument();
  });

  it("muestra el error y oculta el estado vacío", () => {
    useTouristItinerary.mockReturnValue(
      hookState({ error: "No se pudo cargar tu itinerario" })
    );

    render(<TouristItineraryTab />);

    expect(
      screen.getByText("No se pudo cargar tu itinerario")
    ).toBeInTheDocument();
    expect(
      screen.queryByText("You have no itineraries assigned yet.")
    ).not.toBeInTheDocument();
  });

  it("renderiza paradas, estados de visita y el botón de exportar", () => {
    const getVisitStatus = vi.fn((itineraryID, stopID) =>
      stopID === 1 ? "Completed" : null
    );
    useTouristItinerary.mockReturnValue(
      hookState({
        getVisitStatus,
        itineraries: [
          {
            itinerarioID: 10,
            nombre: "Ruta Centro",
            fechaCreacion: "2026-03-05T00:00:00Z",
            paradas: [
              {
                orden: 1,
                parada: {
                  paradaID: 1,
                  nombre: "Museo",
                  horarioApertura: "09:00:00",
                  horarioCierre: "17:00:00",
                },
              },
              {
                orden: 2,
                parada: {
                  paradaID: 2,
                  nombre: "Caminata",
                  nivelEsfuerzo: "Alto",
                  horaInicio: "08:30:00",
                },
              },
            ],
          },
        ],
      })
    );

    render(<TouristItineraryTab />);

    expect(
      screen.getByRole("heading", { level: 3, name: /Ruta Centro/ })
    ).toBeInTheDocument();
    expect(screen.getByText("Museo")).toBeInTheDocument();
    expect(screen.getByText("09:00–17:00")).toBeInTheDocument();
    expect(screen.getByText("Completed")).toBeInTheDocument();
    expect(screen.getByText("Caminata")).toBeInTheDocument();
    expect(screen.getByText("08:30")).toBeInTheDocument();
    expect(screen.getByText("Effort: High")).toBeInTheDocument();
    expect(getVisitStatus).toHaveBeenCalledWith(10, 1);
    expect(getVisitStatus).toHaveBeenCalledWith(10, 2);

    const exportButton = screen.getByTitle("Export to PDF");
    expect(exportButton).toHaveAttribute("data-element", "itinerario-pdf");
    expect(exportButton).toHaveAttribute("data-file", "my-itinerary.pdf");
  });

  it("avisa cuando un itinerario no tiene paradas", () => {
    useTouristItinerary.mockReturnValue(
      hookState({
        itineraries: [
          {
            itinerarioID: 11,
            nombre: "Ruta Sur",
            fechaCreacion: null,
            paradas: [],
          },
        ],
      })
    );

    render(<TouristItineraryTab />);

    expect(screen.getByText("Ruta Sur")).toBeInTheDocument();
    expect(
      screen.getByText("This itinerary has no stops yet.")
    ).toBeInTheDocument();
  });
});
