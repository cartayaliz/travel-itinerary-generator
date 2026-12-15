import { render, screen, waitFor } from "@testing-library/react";
import userEvent from "@testing-library/user-event";
import { MemoryRouter } from "react-router-dom";
import { beforeEach, describe, expect, it, vi } from "vitest";

import MyItinerariesTab from "./MyItinerariesTab";

const mocks = vi.hoisted(() => ({
  hookState: {
    itineraries: [],
    loading: false,
    saving: false,
    error: "",
    success: "",
    createItinerary: vi.fn(),
    updateItinerary: vi.fn(),
  },
  getParadas: vi.fn(),
  navigate: vi.fn(),
}));

vi.mock("../../hooks/guide/useGuideItineraries", () => ({
  useGuideItineraries: () => mocks.hookState,
}));

vi.mock("../../services/paradasService", () => ({
  getParadas: mocks.getParadas,
}));

vi.mock("react-router-dom", async (importOriginal) => {
  const actual = await importOriginal();
  return {
    ...actual,
    useNavigate: () => mocks.navigate,
  };
});

vi.mock("../ExportButton", () => ({
  default: () => <button type="button">export-pdf</button>,
}));

vi.mock("./itineraries/ItineraryForm", () => ({
  default: ({ onCreate, onCancel, saving, availableStops }) => (
    <div>
      itinerary-form
      <span data-testid="form-stops">{availableStops.length}</span>
      <span data-testid="form-saving">{String(saving)}</span>
      <button type="button" onClick={() => onCreate({ nombre: "x" })}>
        submit-form
      </button>
      <button type="button" onClick={onCancel}>
        cancel-form
      </button>
    </div>
  ),
}));

vi.mock("./itineraries/GuideItineraryList", () => ({
  default: ({ itineraries, emptyMessage, onViewDetails, onSave }) => (
    <div>
      guide-itinerary-list
      <span data-testid="list-count">{itineraries.length}</span>
      <span data-testid="empty-message">{emptyMessage}</span>
      <button type="button" onClick={() => onViewDetails(7)}>
        view-first
      </button>
      <button type="button" onClick={() => onSave({ itinerarioID: 1 }, {})}>
        save-first
      </button>
    </div>
  ),
}));

function renderTab() {
  return render(
    <MemoryRouter>
      <MyItinerariesTab />
    </MemoryRouter>
  );
}

beforeEach(() => {
  vi.clearAllMocks();
  Object.assign(mocks.hookState, {
    itineraries: [],
    loading: false,
    saving: false,
    error: "",
    success: "",
  });
  mocks.getParadas.mockResolvedValue([{ paradaID: 1 }, { paradaID: 2 }]);
});

describe("MyItinerariesTab", () => {
  it("carga las paradas disponibles y las pasa al formulario", async () => {
    const user = userEvent.setup();
    renderTab();

    await waitFor(() => expect(mocks.getParadas).toHaveBeenCalledTimes(1));

    await user.click(
      screen.getByRole("button", { name: "+ Generate New Itinerary" })
    );

    expect(screen.getByTestId("form-stops")).toHaveTextContent("2");
    expect(screen.getByTestId("form-saving")).toHaveTextContent("false");
  });

  it("normaliza respuestas con items y data", async () => {
    const user = userEvent.setup();
    mocks.getParadas.mockResolvedValue({ items: [{ paradaID: 1 }] });

    renderTab();
    await waitFor(() => expect(mocks.getParadas).toHaveBeenCalled());
    await user.click(
      screen.getByRole("button", { name: "+ Generate New Itinerary" })
    );

    expect(screen.getByTestId("form-stops")).toHaveTextContent("1");
  });

  it("usa una lista vacía si el servicio falla", async () => {
    const user = userEvent.setup();
    mocks.getParadas.mockRejectedValue(new Error("boom"));

    renderTab();
    await waitFor(() => expect(mocks.getParadas).toHaveBeenCalled());
    await user.click(
      screen.getByRole("button", { name: "+ Generate New Itinerary" })
    );

    expect(screen.getByTestId("form-stops")).toHaveTextContent("0");
  });

  it("alterna el formulario entre abrir y cancelar", async () => {
    const user = userEvent.setup();
    renderTab();

    await user.click(
      screen.getByRole("button", { name: "+ Generate New Itinerary" })
    );
    expect(screen.getByText("itinerary-form")).toBeInTheDocument();
    expect(
      screen.getByRole("button", { name: "Cancel" })
    ).toBeInTheDocument();

    await user.click(screen.getByRole("button", { name: "cancel-form" }));
    expect(screen.queryByText("itinerary-form")).not.toBeInTheDocument();
  });

  it("conecta la creación, el detalle y el guardado con el hook", async () => {
    const user = userEvent.setup();
    mocks.hookState.itineraries = [{ itinerarioID: 1 }, { itinerarioID: 2 }];
    renderTab();

    expect(screen.getByTestId("list-count")).toHaveTextContent("2");
    expect(screen.getByTestId("empty-message")).toHaveTextContent(
      "No itineraries found. Create one!"
    );

    await user.click(
      screen.getByRole("button", { name: "+ Generate New Itinerary" })
    );
    await user.click(screen.getByRole("button", { name: "submit-form" }));
    expect(mocks.hookState.createItinerary).toHaveBeenCalledWith({
      nombre: "x",
    });

    await user.click(screen.getByRole("button", { name: "view-first" }));
    expect(mocks.navigate).toHaveBeenCalledWith("/guia/itinerary/7");

    await user.click(screen.getByRole("button", { name: "save-first" }));
    expect(mocks.hookState.updateItinerary).toHaveBeenCalledWith(
      { itinerarioID: 1 },
      {}
    );
  });

  it("muestra los mensajes de error y éxito del hook", () => {
    mocks.hookState.error = "No se pudo cargar";
    mocks.hookState.success = "Itinerario creado";

    renderTab();

    expect(screen.getByText("No se pudo cargar")).toBeInTheDocument();
    expect(screen.getByText("Itinerario creado")).toBeInTheDocument();
  });
});
