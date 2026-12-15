import { render, screen, waitFor } from "@testing-library/react";
import userEvent from "@testing-library/user-event";
import { beforeEach, describe, expect, it, vi } from "vitest";

import CancelStopModal from "./CancelStopModal";
import {
  cancelarParadaDeItinerario,
  obtenerParadasDeItinerario,
} from "../../services/itinerarioService";

vi.mock("../../services/itinerarioService", () => ({
  obtenerParadasDeItinerario: vi.fn(),
  cancelarParadaDeItinerario: vi.fn(),
}));

const ITINERARY = { id: 11, name: "Ruta Norte" };
const STOPS = [
  { paradaID: 101, nombre: "Plaza", horaInicio: "08:00" },
  { paradaID: 102, nombre: "Parque" },
];

beforeEach(() => {
  vi.mocked(obtenerParadasDeItinerario).mockReset();
  vi.mocked(cancelarParadaDeItinerario).mockReset();
});

describe("CancelStopModal", () => {
  it("renders nothing without an itinerary", () => {
    const { container } = render(
      <CancelStopModal itinerario={null} onClose={vi.fn()} onSuccess={vi.fn()} />
    );

    expect(container).toBeEmptyDOMElement();
    expect(obtenerParadasDeItinerario).not.toHaveBeenCalled();
  });

  it("loads and displays the itinerary stops", async () => {
    obtenerParadasDeItinerario.mockResolvedValue(STOPS);

    render(<CancelStopModal itinerario={ITINERARY} onClose={vi.fn()} onSuccess={vi.fn()} />);

    expect(screen.getByText("Cargando paradas...")).toBeInTheDocument();
    expect(await screen.findByText(/1\. Plaza/)).toBeInTheDocument();
    expect(screen.getByText(/2\. Parque/)).toBeInTheDocument();
    expect(screen.getByText("- 08:00")).toBeInTheDocument();
    expect(obtenerParadasDeItinerario).toHaveBeenCalledWith(11);
  });

  it("shows an empty state for an itinerary without stops", async () => {
    obtenerParadasDeItinerario.mockResolvedValue([]);

    render(<CancelStopModal itinerario={ITINERARY} onClose={vi.fn()} onSuccess={vi.fn()} />);

    expect(
      await screen.findByText("Este itinerario no tiene paradas registradas.")
    ).toBeInTheDocument();
  });

  it("shows a load error", async () => {
    obtenerParadasDeItinerario.mockRejectedValue(new Error("Sin conexión"));

    render(<CancelStopModal itinerario={ITINERARY} onClose={vi.fn()} onSuccess={vi.fn()} />);

    expect(
      await screen.findByText("No se pudieron cargar las paradas del itinerario.")
    ).toBeInTheDocument();
  });

  it("cancels a stop, refreshes the list and reports success", async () => {
    const user = userEvent.setup();
    const onSuccess = vi.fn();
    obtenerParadasDeItinerario
      .mockResolvedValueOnce(STOPS)
      .mockResolvedValueOnce([{ paradaID: 102, nombre: "Parque" }]);
    cancelarParadaDeItinerario.mockResolvedValue({});

    render(
      <CancelStopModal itinerario={ITINERARY} onClose={vi.fn()} onSuccess={onSuccess} />
    );

    await screen.findByText(/1\. Plaza/);
    await user.click(screen.getAllByRole("button", { name: "Cancel Stop" })[0]);

    expect(
      await screen.findByRole("heading", { name: "¿Cancelar esta parada?" })
    ).toBeInTheDocument();
    await user.click(screen.getByRole("button", { name: "Sí, cancelar" }));

    await waitFor(() =>
      expect(cancelarParadaDeItinerario).toHaveBeenCalledWith({
        ItinerarioId: 11,
        ParadaCanceladaId: 101,
        MaxAlternativas: 3,
        MaxDistanciaKm: 10,
      })
    );
    expect(
      await screen.findByText("¡Parada cancelada! Se ha sustituido por una nueva parada.")
    ).toBeInTheDocument();
    expect(obtenerParadasDeItinerario).toHaveBeenCalledTimes(2);
    expect(onSuccess).toHaveBeenCalledTimes(1);
    expect(screen.queryByText(/1\. Plaza/)).not.toBeInTheDocument();
  });

  it("shows the cancellation error and keeps the modal open", async () => {
    const user = userEvent.setup();
    const onSuccess = vi.fn();
    obtenerParadasDeItinerario.mockResolvedValue(STOPS);
    cancelarParadaDeItinerario.mockRejectedValue(
      new Error("No hay alternativas disponibles.")
    );

    render(
      <CancelStopModal itinerario={ITINERARY} onClose={vi.fn()} onSuccess={onSuccess} />
    );

    await screen.findByText(/1\. Plaza/);
    await user.click(screen.getAllByRole("button", { name: "Cancel Stop" })[0]);
    await screen.findByRole("heading", { name: "¿Cancelar esta parada?" });
    await user.click(screen.getByRole("button", { name: "Sí, cancelar" }));

    expect(
      await screen.findByText("No hay alternativas disponibles.")
    ).toBeInTheDocument();
    expect(onSuccess).not.toHaveBeenCalled();
    expect(screen.getByText(/1\. Plaza/)).toBeInTheDocument();
  });

  it("permite cerrar la confirmación sin cancelar", async () => {
    const user = userEvent.setup();
    obtenerParadasDeItinerario.mockResolvedValue(STOPS);

    render(<CancelStopModal itinerario={ITINERARY} onClose={vi.fn()} onSuccess={vi.fn()} />);

    await screen.findByText(/1\. Plaza/);
    await user.click(screen.getAllByRole("button", { name: "Cancel Stop" })[0]);
    await screen.findByRole("heading", { name: "¿Cancelar esta parada?" });

    await user.click(screen.getByRole("button", { name: "Cancelar" }));

    expect(
      screen.queryByRole("heading", { name: "¿Cancelar esta parada?" })
    ).not.toBeInTheDocument();
    expect(cancelarParadaDeItinerario).not.toHaveBeenCalled();
  });

  it("uses a generic message when the error has no message", async () => {
    const user = userEvent.setup();
    obtenerParadasDeItinerario.mockResolvedValue(STOPS);
    cancelarParadaDeItinerario.mockRejectedValue({});

    render(<CancelStopModal itinerario={ITINERARY} onClose={vi.fn()} onSuccess={vi.fn()} />);

    await screen.findByText(/1\. Plaza/);
    await user.click(screen.getAllByRole("button", { name: "Cancel Stop" })[0]);
    await screen.findByRole("heading", { name: "¿Cancelar esta parada?" });
    await user.click(screen.getByRole("button", { name: "Sí, cancelar" }));

    expect(
      await screen.findByText(
        "No se pudo cancelar la parada o no hay alternativas disponibles."
      )
    ).toBeInTheDocument();
  });

  it("closes through the Close button", async () => {
    const user = userEvent.setup();
    const onClose = vi.fn();
    obtenerParadasDeItinerario.mockResolvedValue([]);

    render(<CancelStopModal itinerario={ITINERARY} onClose={onClose} onSuccess={vi.fn()} />);
    await screen.findByText("Este itinerario no tiene paradas registradas.");

    await user.click(screen.getByRole("button", { name: "Close" }));
    expect(onClose).toHaveBeenCalledTimes(1);
  });
});
