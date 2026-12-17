import { render, screen } from "@testing-library/react";
import userEvent from "@testing-library/user-event";
import { beforeEach, describe, expect, it, vi } from "vitest";

import ValidateItinerariesTab from "./ValidateItinerariesTab";
import {
  ESTADO_VALIDACION,
  obtenerItinerariosParaValidar,
  validarItinerarioComoJefe,
} from "../../services/validacionesService";
import { eliminarItinerario } from "../../services/itinerarioService";

vi.mock("../../services/validacionesService", async (importOriginal) => {
  const actual = await importOriginal();
  return {
    ...actual,
    obtenerItinerariosParaValidar: vi.fn(),
    validarItinerarioComoJefe: vi.fn(),
  };
});

vi.mock("../../services/itinerarioService", () => ({
  eliminarItinerario: vi.fn(),
}));

vi.mock("./ItineraryModal", () => ({
  default: () => <div>itinerary-modal</div>,
}));

vi.mock("./CancelStopModal", () => ({
  default: () => <div>cancel-stop-modal</div>,
}));

const itinerarioEnRevision = {
  id: 7,
  name: "Ruta Norte",
  guide: "Ana",
  status: "EnRevision",
  observaciones: "",
  fechaCreacion: "2026-02-01T10:00:00Z",
  fueEditadoPorGuia: false,
};

beforeEach(() => {
  obtenerItinerariosParaValidar.mockReset();
  validarItinerarioComoJefe.mockReset();
  vi.mocked(eliminarItinerario).mockReset();
  obtenerItinerariosParaValidar.mockResolvedValue([itinerarioEnRevision]);
});

describe("ValidateItinerariesTab", () => {
  it("carga y muestra los itinerarios pendientes de validar", async () => {
    render(<ValidateItinerariesTab />);

    expect(screen.getByText("Cargando itinerarios...")).toBeInTheDocument();
    expect(await screen.findByText("Ruta Norte")).toBeInTheDocument();
    expect(screen.getByText("Guide: Ana")).toBeInTheDocument();
    expect(screen.getByText("EnRevision")).toBeInTheDocument();
    expect(screen.getByRole("button", { name: "Approve" })).toBeInTheDocument();
  });

  it("muestra un estado vacío cuando no hay itinerarios", async () => {
    obtenerItinerariosParaValidar.mockResolvedValue([]);

    render(<ValidateItinerariesTab />);

    expect(
      await screen.findByText("No hay itinerarios registrados para validar.")
    ).toBeInTheDocument();
  });

  it("envía la validación con argumentos posicionales y recarga la lista", async () => {
    const user = userEvent.setup();
    validarItinerarioComoJefe.mockResolvedValue({});

    render(<ValidateItinerariesTab />);
    await screen.findByText("Ruta Norte");

    await user.type(
      screen.getByPlaceholderText("Observaciones (opcional)..."),
      "Cambiar la fecha"
    );
    await user.click(screen.getByRole("button", { name: "Approve" }));

    // La firma del servicio es (itinerarioId, estado, observaciones).
    // Si se vuelve a pasar un único objeto, este assert falla.
    expect(validarItinerarioComoJefe).toHaveBeenCalledTimes(1);
    expect(validarItinerarioComoJefe).toHaveBeenCalledWith(
      7,
      ESTADO_VALIDACION.Aprobado,
      "Cambiar la fecha"
    );
    expect(validarItinerarioComoJefe.mock.calls[0]).toHaveLength(3);

    expect(
      await screen.findByText('Itinerario #7 marcado como "Aprobado".')
    ).toBeInTheDocument();
    expect(obtenerItinerariosParaValidar).toHaveBeenCalledTimes(2);
  });

  it("usa el estado Rechazado al rechazar un itinerario", async () => {
    const user = userEvent.setup();
    validarItinerarioComoJefe.mockResolvedValue({});

    render(<ValidateItinerariesTab />);
    await screen.findByText("Ruta Norte");

    await user.click(screen.getByRole("button", { name: "Reject" }));

    expect(validarItinerarioComoJefe).toHaveBeenCalledWith(
      7,
      ESTADO_VALIDACION.Rechazado,
      ""
    );
    expect(
      await screen.findByText('Itinerario #7 marcado como "Rechazado".')
    ).toBeInTheDocument();
  });

  it("muestra el error de la validación y no recarga la lista", async () => {
    const user = userEvent.setup();
    const errorSpy = vi.spyOn(console, "error").mockImplementation(() => {});
    validarItinerarioComoJefe.mockRejectedValue(
      new Error("No se pudo registrar")
    );

    render(<ValidateItinerariesTab />);
    await screen.findByText("Ruta Norte");

    await user.click(screen.getByRole("button", { name: "Approve" }));

    expect(await screen.findByText("No se pudo registrar")).toBeInTheDocument();
    expect(obtenerItinerariosParaValidar).toHaveBeenCalledTimes(1);
    errorSpy.mockRestore();
  });

  it("no permite validar itinerarios ya aprobados", async () => {
    obtenerItinerariosParaValidar.mockResolvedValue([
      { ...itinerarioEnRevision, status: "Aprobado" },
    ]);

    render(<ValidateItinerariesTab />);
    await screen.findByText("Ruta Norte");

    expect(
      screen.queryByRole("button", { name: "Approve" })
    ).not.toBeInTheDocument();
    expect(
      screen.getByRole("button", { name: "View Stops" })
    ).toBeInTheDocument();
  });

  it("marca los itinerarios editados por el guía", async () => {
    obtenerItinerariosParaValidar.mockResolvedValue([
      { ...itinerarioEnRevision, fueEditadoPorGuia: true },
    ]);

    render(<ValidateItinerariesTab />);
    await screen.findByText("Ruta Norte");

    expect(screen.getByText(/Editado por el Guía/)).toBeInTheDocument();
  });

  it("elimina un itinerario tras confirmarlo", async () => {
    const user = userEvent.setup();
    vi.mocked(eliminarItinerario).mockResolvedValue({});

    render(<ValidateItinerariesTab />);
    await screen.findByText("Ruta Norte");

    await user.click(screen.getByRole("button", { name: "Delete" }));
    expect(
      await screen.findByRole("heading", { name: "¿Eliminar itinerario?" })
    ).toBeInTheDocument();

    await user.click(screen.getByRole("button", { name: "Sí, eliminar" }));

    expect(eliminarItinerario).toHaveBeenCalledWith(7);
    expect(
      await screen.findByText("Itinerario #7 eliminado correctamente.")
    ).toBeInTheDocument();
    expect(obtenerItinerariosParaValidar).toHaveBeenCalledTimes(2);
  });

  it("muestra el error si eliminar falla y cierra el modal", async () => {
    const user = userEvent.setup();
    const errorSpy = vi.spyOn(console, "error").mockImplementation(() => {});
    vi.mocked(eliminarItinerario).mockRejectedValue(new Error("No se pudo"));

    render(<ValidateItinerariesTab />);
    await screen.findByText("Ruta Norte");

    await user.click(screen.getByRole("button", { name: "Delete" }));
    await screen.findByRole("heading", { name: "¿Eliminar itinerario?" });
    await user.click(screen.getByRole("button", { name: "Sí, eliminar" }));

    expect(await screen.findByText("No se pudo")).toBeInTheDocument();
    expect(
      screen.queryByRole("heading", { name: "¿Eliminar itinerario?" })
    ).not.toBeInTheDocument();
    errorSpy.mockRestore();
  });

  it("permite cancelar la eliminación", async () => {
    const user = userEvent.setup();

    render(<ValidateItinerariesTab />);
    await screen.findByText("Ruta Norte");

    await user.click(screen.getByRole("button", { name: "Delete" }));
    await screen.findByRole("heading", { name: "¿Eliminar itinerario?" });
    await user.click(screen.getByRole("button", { name: "Cancelar" }));

    expect(
      screen.queryByRole("heading", { name: "¿Eliminar itinerario?" })
    ).not.toBeInTheDocument();
    expect(eliminarItinerario).not.toHaveBeenCalled();
  });
});
