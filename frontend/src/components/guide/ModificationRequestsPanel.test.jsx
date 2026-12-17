import { render, screen } from "@testing-library/react";
import userEvent from "@testing-library/user-event";
import { beforeEach, describe, expect, it, vi } from "vitest";

import ModificationRequestsPanel from "./ModificationRequestsPanel";
import { useGuideModificationRequests } from "../../hooks/guide/useGuideModificationRequests";

vi.mock("../../hooks/guide/useGuideModificationRequests", () => ({
  useGuideModificationRequests: vi.fn(),
}));

function hookState(overrides = {}) {
  return {
    requests: [],
    loading: false,
    error: "",
    respondingId: null,
    refresh: vi.fn(),
    respondToRequest: vi.fn(),
    ...overrides,
  };
}

beforeEach(() => {
  vi.mocked(useGuideModificationRequests).mockReset();
});

describe("ModificationRequestsPanel", () => {
  it("renders an accessible dialog", () => {
    useGuideModificationRequests.mockReturnValue(hookState());

    render(<ModificationRequestsPanel onClose={vi.fn()} />);

    expect(
      screen.getByRole("dialog", { name: "Solicitudes de modificación" })
    ).toBeInTheDocument();
  });

  it("shows a loading state", () => {
    useGuideModificationRequests.mockReturnValue(hookState({ loading: true }));

    render(<ModificationRequestsPanel onClose={vi.fn()} />);

    expect(screen.getByText("Cargando solicitudes...")).toBeInTheDocument();
    expect(screen.getByRole("button", { name: "Cargando..." })).toBeDisabled();
  });

  it("shows an empty state", () => {
    useGuideModificationRequests.mockReturnValue(hookState());

    render(<ModificationRequestsPanel onClose={vi.fn()} />);

    expect(
      screen.getByText("No hay solicitudes de modificación por revisar.")
    ).toBeInTheDocument();
  });

  it("shows the hook error", () => {
    useGuideModificationRequests.mockReturnValue(
      hookState({ error: "No se pudieron cargar" })
    );

    render(<ModificationRequestsPanel onClose={vi.fn()} />);

    expect(screen.getByRole("alert")).toHaveTextContent("No se pudieron cargar");
  });

  it("renders a pending request with actionable buttons", async () => {
    const user = userEvent.setup();
    const respondToRequest = vi.fn();
    useGuideModificationRequests.mockReturnValue(
      hookState({
        respondToRequest,
        requests: [
          {
            modificacionID: 10,
            itinerarioID: 3,
            itinerarioNombre: "Itinerario Prueba",
            turistaID: 8,
            turistaUserName: "turista8",
            motivo: "Cansado",
            estado: 1,
            fechaSolicitud: "2026-01-10T10:00:00",
            guiaID: 99,
          },
        ],
      })
    );

    render(<ModificationRequestsPanel onClose={vi.fn()} />);

    expect(screen.getByText("Itinerario Prueba")).toBeInTheDocument();
    expect(screen.getByText("Pendiente")).toBeInTheDocument();
    expect(screen.getByText("Cansado")).toBeInTheDocument();
    expect(screen.getByText(/turista8/)).toBeInTheDocument();
    expect(screen.getByText(/#99/)).toBeInTheDocument();

    await user.click(screen.getByRole("button", { name: "Aprobar" }));
    expect(respondToRequest).toHaveBeenCalledWith(10, 2);

    await user.click(screen.getByRole("button", { name: "Rechazar" }));
    expect(respondToRequest).toHaveBeenCalledWith(10, 3);
  });

  it("disables the approval of an already approved request", () => {
    useGuideModificationRequests.mockReturnValue(
      hookState({
        requests: [{ modificacionID: 1, estado: "Aprobada" }],
      })
    );

    render(<ModificationRequestsPanel onClose={vi.fn()} />);

    expect(screen.getByRole("button", { name: "Aprobar" })).toBeDisabled();
    expect(screen.getByRole("button", { name: "Rechazar" })).not.toBeDisabled();
  });

  it("disables the rejection of an already rejected request", () => {
    useGuideModificationRequests.mockReturnValue(
      hookState({
        requests: [{ modificacionID: 1, estado: "Rechazada" }],
      })
    );

    render(<ModificationRequestsPanel onClose={vi.fn()} />);

    expect(screen.getByRole("button", { name: "Rechazar" })).toBeDisabled();
    expect(screen.getByRole("button", { name: "Aprobar" })).not.toBeDisabled();
  });

  it("marks the request being answered", () => {
    useGuideModificationRequests.mockReturnValue(
      hookState({
        respondingId: 5,
        requests: [{ modificacionID: 5, estado: 1 }],
      })
    );

    render(<ModificationRequestsPanel onClose={vi.fn()} />);

    expect(screen.getAllByRole("button", { name: "Guardando..." })).toHaveLength(2);
  });

  it("disables actions for requests without a numeric id", () => {
    useGuideModificationRequests.mockReturnValue(
      hookState({ requests: [{ estado: 1 }] })
    );

    render(<ModificationRequestsPanel onClose={vi.fn()} />);

    expect(screen.getByRole("button", { name: "Aprobar" })).toBeDisabled();
    expect(screen.getByRole("button", { name: "Rechazar" })).toBeDisabled();
  });

  it("refreshes and closes", async () => {
    const user = userEvent.setup();
    const refresh = vi.fn();
    const onClose = vi.fn();
    useGuideModificationRequests.mockReturnValue(hookState({ refresh }));

    render(<ModificationRequestsPanel onClose={onClose} />);

    await user.click(screen.getByRole("button", { name: "Actualizar" }));
    expect(refresh).toHaveBeenCalledTimes(1);

    await user.click(screen.getByRole("button", { name: "Cerrar" }));
    expect(onClose).toHaveBeenCalledTimes(1);
  });

  it("falls back to a placeholder date for invalid values", () => {
    useGuideModificationRequests.mockReturnValue(
      hookState({
        requests: [{ modificacionID: 1, estado: 1, fechaSolicitud: "no-date" }],
      })
    );

    render(<ModificationRequestsPanel onClose={vi.fn()} />);

    expect(screen.getByText(/Enviada: —/)).toBeInTheDocument();
  });
});
