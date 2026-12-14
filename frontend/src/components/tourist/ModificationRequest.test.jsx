import { render, screen } from "@testing-library/react";
import userEvent from "@testing-library/user-event";
import { beforeEach, describe, expect, it, vi } from "vitest";

import Request from "./ModificationRequest";
import { useModificationRequest } from "../../hooks/tourist/useModificationRequest";

vi.mock("../../hooks/tourist/useModificationRequest", () => ({
  useModificationRequest: vi.fn(),
}));

function hookState(overrides = {}) {
  return {
    itineraries: [],
    requests: [],
    itineraryID: "",
    reason: "",
    loading: false,
    submitting: false,
    error: "",
    success: "",
    changeItinerary: vi.fn(),
    changeReason: vi.fn(),
    submitRequest: vi.fn(),
    ...overrides,
  };
}

beforeEach(() => {
  vi.mocked(useModificationRequest).mockReset();
});

describe("ModificationRequest", () => {
  it("shows a loading state", () => {
    useModificationRequest.mockReturnValue(hookState({ loading: true }));

    render(<Request onCancel={vi.fn()} />);

    expect(screen.getByRole("heading", { name: "Request Itinerary Modification" })).toBeInTheDocument();
    expect(screen.getByText("Loading your itineraries...")).toBeInTheDocument();
  });

  it("shows an empty state when the tourist has no itineraries", () => {
    useModificationRequest.mockReturnValue(hookState());

    render(<Request onCancel={vi.fn()} />);

    expect(screen.getByText("You have no itineraries assigned yet.")).toBeInTheDocument();
  });

  it("renders the form with the itineraries as options", () => {
    useModificationRequest.mockReturnValue(
      hookState({
        itineraries: [
          { itinerarioID: 3, nombre: "Ruta Centro" },
          { itinerarioID: 4, nombre: "Ruta Sur" },
        ],
      })
    );

    render(<Request onCancel={vi.fn()} />);

    expect(screen.getByRole("option", { name: "Ruta Centro" })).toHaveValue("3");
    expect(screen.getByRole("option", { name: "Ruta Sur" })).toHaveValue("4");
    expect(screen.getByRole("option", { name: "-- Select an itinerary --" })).toBeInTheDocument();
  });

  it("renders the error and success alerts from the hook", () => {
    useModificationRequest.mockReturnValue(
      hookState({ error: "No se pudo enviar", success: "Solicitud enviada" })
    );

    render(<Request onCancel={vi.fn()} />);

    expect(screen.getByText("No se pudo enviar")).toBeInTheDocument();
    expect(screen.getByText("Solicitud enviada")).toBeInTheDocument();
  });

  it("submits the form", async () => {
    const user = userEvent.setup();
    const submitRequest = vi.fn();
    useModificationRequest.mockReturnValue(
      hookState({
        itineraries: [{ itinerarioID: 3, nombre: "Ruta Centro" }],
        itineraryID: "3",
        reason: "Cansado",
        submitRequest,
      })
    );

    render(<Request onCancel={vi.fn()} />);
    await user.click(screen.getByRole("button", { name: "Send Request" }));

    expect(submitRequest).toHaveBeenCalledTimes(1);
  });

  it("forwards selector and reason changes and disables submit while sending", async () => {
    const user = userEvent.setup();
    const changeItinerary = vi.fn();
    const changeReason = vi.fn();
    useModificationRequest.mockReturnValue(
      hookState({
        itineraries: [{ itinerarioID: 3, nombre: "Ruta Centro" }],
        submitting: true,
        changeItinerary,
        changeReason,
      })
    );

    render(<Request onCancel={vi.fn()} />);

    await user.selectOptions(
      screen.getByLabelText("Which itinerary do you want to change?"),
      "3"
    );
    await user.type(screen.getByLabelText("Reason for change"), "Cansado");

    expect(changeItinerary).toHaveBeenCalledWith("3");
    expect(changeReason).toHaveBeenCalled();
    expect(screen.getByRole("button", { name: "Sending..." })).toBeDisabled();
  });

  it("calls onCancel", async () => {
    const user = userEvent.setup();
    const onCancel = vi.fn();
    useModificationRequest.mockReturnValue(
      hookState({ itineraries: [{ itinerarioID: 3, nombre: "Ruta Centro" }] })
    );

    render(<Request onCancel={onCancel} />);
    await user.click(screen.getByRole("button", { name: "Cancel" }));

    expect(onCancel).toHaveBeenCalledTimes(1);
  });

  it("renders the request history with itinerary names and details", () => {
    useModificationRequest.mockReturnValue(
      hookState({
        itineraries: [{ itinerarioID: 3, nombre: "Ruta Centro" }],
        requests: [
          {
            modificacionID: 1,
            itinerarioID: 3,
            estado: "Pendiente",
            fechaSolicitud: "2026-01-10",
            fechaRespuesta: "2026-01-11",
            resultado: "Actividad reemplazada",
          },
          {
            modificacionID: 2,
            itinerarioID: 99,
            estado: "Rechazada",
            fechaSolicitud: "2026-02-01",
          },
        ],
      })
    );

    render(<Request onCancel={vi.fn()} />);

    expect(screen.getByText("My requests")).toBeInTheDocument();
    expect(screen.getAllByText("Ruta Centro")).toHaveLength(2);
    expect(screen.getByText("Itinerary #99")).toBeInTheDocument();
    expect(screen.getByText(/status: Pendiente/)).toBeInTheDocument();
    expect(screen.getByText(/answered/)).toBeInTheDocument();
    expect(screen.getByText("Actividad reemplazada")).toBeInTheDocument();
    expect(screen.getByText(/status: Rechazada/)).toBeInTheDocument();
  });

  it("traduce los estados numéricos del backend en el historial", () => {
    useModificationRequest.mockReturnValue(
      hookState({
        itineraries: [{ itinerarioID: 5, nombre: "Ruta Este" }],
        requests: [
          {
            modificacionID: 1,
            itinerarioID: 5,
            estado: 1,
            fechaSolicitud: "2026-03-01",
          },
          {
            modificacionID: 2,
            itinerarioID: 5,
            estado: 2,
            fechaSolicitud: "2026-03-02",
          },
          {
            modificacionID: 3,
            itinerarioID: 5,
            estado: 3,
            fechaSolicitud: "2026-03-03",
          },
          {
            modificacionID: 4,
            itinerarioID: 5,
            estado: 9,
            fechaSolicitud: "2026-03-04",
          },
        ],
      })
    );

    render(<Request onCancel={vi.fn()} />);

    expect(screen.getByText(/status: Pending\./)).toBeInTheDocument();
    expect(screen.getByText(/status: Approved\./)).toBeInTheDocument();
    expect(screen.getByText(/status: Rejected\./)).toBeInTheDocument();
    expect(screen.getByText(/status: 9\./)).toBeInTheDocument();
  });
});
