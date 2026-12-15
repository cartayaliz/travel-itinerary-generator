import { render, screen, waitFor } from "@testing-library/react";
import userEvent from "@testing-library/user-event";
import { describe, expect, it, vi } from "vitest";

import GuideItineraryList from "./GuideItineraryList";

vi.mock("./ItineraryEditor", () => ({
  default: ({ itinerary, onSave, onCancel }) => (
    <div>
      itinerary-editor
      <span data-testid="editor-id">{itinerary.itinerarioID}</span>
      <button type="button" onClick={() => onSave(itinerary, { nombre: "x" })}>
        editor-save
      </button>
      <button type="button" onClick={onCancel}>
        editor-cancel
      </button>
    </div>
  ),
}));

const ITINERARIES = [
  {
    itinerarioID: 1,
    nombre: "Ruta Norte",
    cantidadActividades: 4,
    coberturaCategorias: 80,
    proporcionVisitas: 40,
    proporcionExcursiones: 30,
    proporcionTalleres: 30,
    estado: "Pendiente",
  },
  {
    itinerarioID: 2,
    Nombre: "Ruta Sur",
    CantidadActividades: 2,
    CoberturaCategorias: 25,
  },
];

describe("GuideItineraryList", () => {
  it("muestra la carga", () => {
    render(<GuideItineraryList itineraries={[]} loading />);

    expect(screen.getByText("Loading itineraries...")).toBeInTheDocument();
  });

  it("muestra el mensaje cuando no hay itinerarios", () => {
    render(
      <GuideItineraryList itineraries={[]} emptyMessage="Sin itinerarios" />
    );

    expect(screen.getByText("Sin itinerarios")).toBeInTheDocument();
  });

  it("pinta los parámetros de cada itinerario", () => {
    const { container } = render(
      <GuideItineraryList itineraries={ITINERARIES} emptyMessage="—" />
    );

    expect(screen.getByText("Ruta Norte")).toBeInTheDocument();
    expect(screen.getByText("Ruta Sur")).toBeInTheDocument();

    const params = container.querySelectorAll(".itinerary-params");
    expect(params[0]).toHaveTextContent("Activities target: 4");
    expect(params[0]).toHaveTextContent("Category coverage: 80%");
    expect(screen.getByText("40 / 30 / 30")).toBeInTheDocument();
    expect(params[1]).toHaveTextContent("Activities target: 2");
    expect(params[1]).toHaveTextContent("Category coverage: 25%");
  });

  it("muestra el guía cuando showGuide está activo", () => {
    render(
      <GuideItineraryList
        itineraries={[
          { itinerarioID: 1, nombre: "Ruta", nombreGuia: "Ana" },
          { itinerarioID: 2, nombre: "Ruta 2", guiaID: 7 },
        ]}
        emptyMessage="—"
        showGuide
      />
    );

    expect(screen.getByText("Ana")).toBeInTheDocument();
    expect(screen.getByText("Guide #7")).toBeInTheDocument();
  });

  it("abre el detalle del itinerario seleccionado", async () => {
    const user = userEvent.setup();
    const onViewDetails = vi.fn();
    render(
      <GuideItineraryList
        itineraries={ITINERARIES}
        emptyMessage="—"
        onViewDetails={onViewDetails}
      />
    );

    await user.click(screen.getAllByRole("button", { name: "View details" })[1]);

    expect(onViewDetails).toHaveBeenCalledWith(2);
  });

  it("no muestra el botón de edición si no es editable", () => {
    render(<GuideItineraryList itineraries={ITINERARIES} emptyMessage="—" />);

    expect(
      screen.queryByRole("button", { name: "Edit" })
    ).not.toBeInTheDocument();
  });

  it("abre y cierra el editor de un itinerario no aprobado", async () => {
    const user = userEvent.setup();
    const onSave = vi.fn().mockResolvedValue(true);
    render(
      <GuideItineraryList
        itineraries={ITINERARIES}
        emptyMessage="—"
        editable
        onSave={onSave}
      />
    );

    await user.click(screen.getAllByRole("button", { name: "Edit" })[0]);

    expect(screen.getByText("itinerary-editor")).toBeInTheDocument();
    expect(screen.getByTestId("editor-id")).toHaveTextContent("1");

    await user.click(screen.getByRole("button", { name: "editor-save" }));
    expect(onSave).toHaveBeenCalledWith(
      expect.objectContaining({ itinerarioID: 1 }),
      { nombre: "x" }
    );

    await user.click(screen.getByRole("button", { name: "editor-cancel" }));
    expect(screen.queryByText("itinerary-editor")).not.toBeInTheDocument();
  });

  it("pide confirmación antes de editar un itinerario aprobado", async () => {
    const user = userEvent.setup();
    render(
      <GuideItineraryList
        itineraries={[{ itinerarioID: 3, nombre: "Aprobado", estado: "Aprobado" }]}
        emptyMessage="—"
        editable
        onSave={vi.fn()}
      />
    );

    await user.click(screen.getByRole("button", { name: "Edit" }));

    expect(
      screen.getByText("¿Editar itinerario aprobado?")
    ).toBeInTheDocument();
    expect(screen.queryByText("itinerary-editor")).not.toBeInTheDocument();

    await user.click(screen.getByRole("button", { name: "Cancelar" }));
    expect(
      screen.queryByText("¿Editar itinerario aprobado?")
    ).not.toBeInTheDocument();

    await user.click(screen.getByRole("button", { name: "Edit" }));
    await user.click(screen.getByRole("button", { name: "Sí, continuar" }));

    expect(screen.getByText("itinerary-editor")).toBeInTheDocument();
    expect(screen.getByTestId("editor-id")).toHaveTextContent("3");
  });

  it("reconoce el estado Approved en inglés", async () => {
    const user = userEvent.setup();
    render(
      <GuideItineraryList
        itineraries={[{ itinerarioID: 4, nombre: "Ruta", status: "Approved" }]}
        emptyMessage="—"
        editable
        onSave={vi.fn()}
      />
    );

    await user.click(screen.getByRole("button", { name: "Edit" }));

    await waitFor(() =>
      expect(
        screen.getByText("¿Editar itinerario aprobado?")
      ).toBeInTheDocument()
    );
  });
});
