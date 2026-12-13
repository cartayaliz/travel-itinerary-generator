import { render, screen } from "@testing-library/react";
import userEvent from "@testing-library/user-event";
import { beforeEach, describe, expect, it, vi } from "vitest";

import ItineraryModal from "./ItineraryModal";
import { obtenerParadasDeItinerario } from "../../services/itinerarioService";

vi.mock("../../services/itinerarioService", () => ({
  obtenerParadasDeItinerario: vi.fn(),
}));

const ITINERARY = { id: 7, name: "Ruta Centro", guide: "Laura" };

beforeEach(() => {
  vi.mocked(obtenerParadasDeItinerario).mockReset();
});

describe("ItineraryModal", () => {
  it("renders nothing when no itinerary is selected", () => {
    const { container } = render(<ItineraryModal itinerario={null} onClose={vi.fn()} />);

    expect(container).toBeEmptyDOMElement();
    expect(obtenerParadasDeItinerario).not.toHaveBeenCalled();
  });

  it("shows a loading state while fetching stops", () => {
    obtenerParadasDeItinerario.mockReturnValue(new Promise(() => {}));

    render(<ItineraryModal itinerario={ITINERARY} onClose={vi.fn()} />);

    expect(screen.getByRole("heading", { name: "Stops for: Ruta Centro" })).toBeInTheDocument();
    expect(screen.getByText("Guide: Laura")).toBeInTheDocument();
    expect(screen.getByText("Cargando paradas...")).toBeInTheDocument();
    expect(obtenerParadasDeItinerario).toHaveBeenCalledWith(7);
  });

  it("renders the fetched stops with their effort badge", async () => {
    obtenerParadasDeItinerario.mockResolvedValue([
      { paradaID: 1, nombre: "Catedral", horaInicio: "09:00", nivelEsfuerzo: "Bajo" },
      { paradaID: 2, nombre: "Museo" },
    ]);

    render(<ItineraryModal itinerario={ITINERARY} onClose={vi.fn()} />);

    expect(await screen.findByText(/1\. Catedral/)).toBeInTheDocument();
    expect(screen.getByText("- 09:00")).toBeInTheDocument();
    expect(screen.getByText("Bajo")).toHaveClass("effort-badge", "effort-bajo");
    expect(screen.getByText(/2\. Museo/)).toBeInTheDocument();
  });

  it("shows an empty message when the itinerary has no stops", async () => {
    obtenerParadasDeItinerario.mockResolvedValue([]);

    render(<ItineraryModal itinerario={ITINERARY} onClose={vi.fn()} />);

    expect(
      await screen.findByText("Este itinerario no tiene paradas registradas.")
    ).toBeInTheDocument();
  });

  it("treats a non-array response as an empty list", async () => {
    obtenerParadasDeItinerario.mockResolvedValue(null);

    render(<ItineraryModal itinerario={ITINERARY} onClose={vi.fn()} />);

    expect(
      await screen.findByText("Este itinerario no tiene paradas registradas.")
    ).toBeInTheDocument();
  });

  it("shows the service error", async () => {
    obtenerParadasDeItinerario.mockRejectedValue(new Error("Servidor caído"));

    render(<ItineraryModal itinerario={ITINERARY} onClose={vi.fn()} />);

    expect(await screen.findByText("Servidor caído")).toBeInTheDocument();
  });

  it("falls back to a generic error message", async () => {
    obtenerParadasDeItinerario.mockRejectedValue({});

    render(<ItineraryModal itinerario={ITINERARY} onClose={vi.fn()} />);

    expect(
      await screen.findByText("No se pudieron cargar las paradas.")
    ).toBeInTheDocument();
  });

  it("closes through the Close button", async () => {
    const user = userEvent.setup();
    const onClose = vi.fn();
    obtenerParadasDeItinerario.mockResolvedValue([]);

    render(<ItineraryModal itinerario={ITINERARY} onClose={onClose} />);
    await screen.findByText("Este itinerario no tiene paradas registradas.");

    await user.click(screen.getByRole("button", { name: "Close" }));
    expect(onClose).toHaveBeenCalledTimes(1);
  });
});
