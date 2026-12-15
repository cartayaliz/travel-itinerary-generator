import { render, screen, waitFor } from "@testing-library/react";
import userEvent from "@testing-library/user-event";
import { beforeEach, describe, expect, it, vi } from "vitest";

import CreateActivityTab from "./CreateActivityTab";
import { TIPO_PARADA } from "../../hooks/guide/useGuideActivities";

const mocks = vi.hoisted(() => ({
  hookState: {
    activities: [],
    categories: [],
    loading: false,
    categoriesLoading: false,
    saving: false,
    deletingId: null,
    error: "",
    categoriesError: "",
    success: "",
    createActivity: vi.fn(),
    createAttraction: vi.fn(),
    deleteActivity: vi.fn(),
  },
}));

vi.mock("../../hooks/guide/useGuideActivities", () => ({
  TIPO_PARADA: { ACTIVIDAD: 1, ATRACCION: 2 },
  useGuideActivities: () => mocks.hookState,
}));

vi.mock("./activities/ActivityForm", () => ({
  default: ({ stopType, onCreate, categories, categoriesError }) => (
    <div>
      activity-form
      <span data-testid="form-stop-type">{stopType}</span>
      <span data-testid="form-categories">{categories.length}</span>
      <span data-testid="form-categories-error">{categoriesError}</span>
      <button type="button" onClick={() => onCreate({ nombre: "x" })}>
        submit-form
      </button>
    </div>
  ),
}));

vi.mock("./activities/ActivityList", () => ({
  default: ({ activities, deletingId, onDelete }) => (
    <div>
      activity-list
      <span data-testid="list-count">{activities.length}</span>
      <span data-testid="deleting-id">{String(deletingId)}</span>
      <button type="button" onClick={() => onDelete(9)}>
        delete-first
      </button>
    </div>
  ),
}));

beforeEach(() => {
  vi.clearAllMocks();
  Object.assign(mocks.hookState, {
    activities: [],
    categories: [],
    loading: false,
    categoriesLoading: false,
    saving: false,
    deletingId: null,
    error: "",
    categoriesError: "",
    success: "",
  });
  mocks.hookState.createActivity.mockResolvedValue(true);
  mocks.hookState.createAttraction.mockResolvedValue(true);
});

describe("CreateActivityTab", () => {
  it("muestra el listado y los datos del hook", () => {
    mocks.hookState.activities = [{ paradaID: 1 }, { paradaID: 2 }];
    mocks.hookState.categories = [{ categoriaID: 1 }];
    mocks.hookState.deletingId = 5;

    render(<CreateActivityTab />);

    expect(screen.getByTestId("list-count")).toHaveTextContent("2");
    expect(screen.getByTestId("deleting-id")).toHaveTextContent("5");
    expect(screen.getByText("Activities & Attractions")).toBeInTheDocument();
  });

  it("abre el formulario y alterna entre actividad y atracción", async () => {
    const user = userEvent.setup();
    mocks.hookState.categoriesError = "sin categorías";
    render(<CreateActivityTab />);

    expect(screen.queryByText("activity-form")).not.toBeInTheDocument();

    await user.click(screen.getByRole("button", { name: "+ New Stop" }));
    expect(screen.getByText("activity-form")).toBeInTheDocument();
    expect(screen.getByTestId("form-stop-type")).toHaveTextContent("1");
    expect(screen.getByTestId("form-categories")).toHaveTextContent("0");
    expect(screen.getByTestId("form-categories-error")).toHaveTextContent(
      "sin categorías"
    );

    await user.selectOptions(screen.getByLabelText("Stop Type"), "2");
    expect(screen.getByTestId("form-stop-type")).toHaveTextContent("2");
  });

  it("crea una actividad y cierra el formulario al tener éxito", async () => {
    const user = userEvent.setup();
    render(<CreateActivityTab />);

    await user.click(screen.getByRole("button", { name: "+ New Stop" }));
    await user.click(screen.getByRole("button", { name: "submit-form" }));

    expect(mocks.hookState.createActivity).toHaveBeenCalledWith({
      nombre: "x",
    });
    expect(mocks.hookState.createAttraction).not.toHaveBeenCalled();
    await waitFor(() =>
      expect(screen.queryByText("activity-form")).not.toBeInTheDocument()
    );
  });

  it("crea una atracción cuando se selecciona ese tipo", async () => {
    const user = userEvent.setup();
    render(<CreateActivityTab />);

    await user.click(screen.getByRole("button", { name: "+ New Stop" }));
    await user.selectOptions(
      screen.getByLabelText("Stop Type"),
      String(TIPO_PARADA.ATRACCION)
    );
    await user.click(screen.getByRole("button", { name: "submit-form" }));

    expect(mocks.hookState.createAttraction).toHaveBeenCalledWith({
      nombre: "x",
    });
    expect(mocks.hookState.createActivity).not.toHaveBeenCalled();
  });

  it("mantiene el formulario abierto si la creación falla", async () => {
    const user = userEvent.setup();
    mocks.hookState.createActivity.mockResolvedValue(false);

    render(<CreateActivityTab />);

    await user.click(screen.getByRole("button", { name: "+ New Stop" }));
    await user.click(screen.getByRole("button", { name: "submit-form" }));

    expect(screen.getByText("activity-form")).toBeInTheDocument();
  });

  it("conecta la eliminación y muestra los mensajes", async () => {
    const user = userEvent.setup();
    mocks.hookState.error = "No se pudo";
    mocks.hookState.success = "Creado";

    render(<CreateActivityTab />);

    expect(screen.getByText("No se pudo")).toBeInTheDocument();
    expect(screen.getByText("Creado")).toBeInTheDocument();

    await user.click(screen.getByRole("button", { name: "delete-first" }));
    expect(mocks.hookState.deleteActivity).toHaveBeenCalledWith(9);
  });
});
