import { fireEvent, render, screen, waitFor } from "@testing-library/react";
import userEvent from "@testing-library/user-event";
import { beforeEach, describe, expect, it, vi } from "vitest";

import AssignTouristPackageForm from "./AssignTouristPackageForm";
import { useGuideAuthorizedPackages } from "../../hooks/guide/useGuideAuthorizedPackages";
import { obtenerTuristas } from "../../services/turistaService";
import { obtenerTodosLosPaquetes } from "../../services/paqueteService";

vi.mock("../../hooks/guide/useGuideAuthorizedPackages", () => ({
  useGuideAuthorizedPackages: vi.fn(),
}));

vi.mock("../../services/turistaService", () => ({
  obtenerTuristas: vi.fn(),
}));

vi.mock("../../services/paqueteService", () => ({
  obtenerTodosLosPaquetes: vi.fn(),
}));

const TURISTAS = [
  { UsuarioID: 5, Nombre: "Ana García", UserName: "ana" },
  { UsuarioID: 6, Nombre: "Luis García", UserName: "luis" },
];

const PAQUETES = [
  { PaqueteID: 3, Nombre: "City Tour Colonial", Destino: "Centro Histórico" },
  { PaqueteID: 1, Nombre: "Aventura en la Sierra", Destino: "Sierra Norte" },
];

function hookState(overrides = {}) {
  return {
    saving: false,
    error: "",
    success: "",
    assignPackagesToTourist: vi.fn(),
    clearMessages: vi.fn(),
    ...overrides,
  };
}

/** Espera a que turistas y paquetes se hayan cargado en el DOM. */
async function cargarListados() {
  await screen.findByRole("checkbox", { name: /City Tour Colonial/ });
}

beforeEach(() => {
  vi.mocked(useGuideAuthorizedPackages).mockReset();
  vi.mocked(obtenerTuristas).mockReset();
  vi.mocked(obtenerTuristas).mockResolvedValue(TURISTAS);
  vi.mocked(obtenerTodosLosPaquetes).mockReset();
  vi.mocked(obtenerTodosLosPaquetes).mockResolvedValue(PAQUETES);
});

describe("AssignTouristPackageForm", () => {
  it("renders the form with tourists and packages", async () => {
    useGuideAuthorizedPackages.mockReturnValue(hookState());

    render(<AssignTouristPackageForm />);

    expect(
      screen.getByRole("heading", { name: "Assign Packages to Tourist" })
    ).toBeInTheDocument();
    expect(screen.getByLabelText("Tourist")).toBeInTheDocument();
    await cargarListados();
    expect(screen.getByText("Ana García (ana)")).toBeInTheDocument();
    expect(
      screen.getByRole("checkbox", { name: /Aventura en la Sierra/ })
    ).toBeInTheDocument();
    expect(screen.getByText("0 seleccionado(s)")).toBeInTheDocument();
  });

  it("shows hook messages", () => {
    useGuideAuthorizedPackages.mockReturnValue(
      hookState({ error: "No autorizado", success: "Paquetes asignados" })
    );

    render(<AssignTouristPackageForm />);

    expect(screen.getByText("No autorizado")).toBeInTheDocument();
    expect(screen.getByText("Paquetes asignados")).toBeInTheDocument();
  });

  it("validates the tourist selection", async () => {
    const user = userEvent.setup();
    const assignPackagesToTourist = vi.fn();
    useGuideAuthorizedPackages.mockReturnValue(hookState({ assignPackagesToTourist }));

    const { container } = render(<AssignTouristPackageForm />);
    await cargarListados();
    await user.click(
      screen.getByRole("checkbox", { name: /City Tour Colonial/ })
    );
    // El select es obligatorio: jsdom no ejecuta el submit del navegador,
    // así que se dispara directamente para probar nuestra validación.
    fireEvent.submit(container.querySelector("form"));

    expect(screen.getByText("Selecciona un turista.")).toBeInTheDocument();
    expect(assignPackagesToTourist).not.toHaveBeenCalled();
  });

  it("requires at least one package", async () => {
    const user = userEvent.setup();
    const assignPackagesToTourist = vi.fn();
    useGuideAuthorizedPackages.mockReturnValue(hookState({ assignPackagesToTourist }));

    render(<AssignTouristPackageForm />);
    await cargarListados();
    await user.selectOptions(screen.getByLabelText("Tourist"), "ana");
    await user.click(screen.getByRole("button", { name: "Assign Packages" }));

    expect(
      screen.getByText("Selecciona al menos un paquete.")
    ).toBeInTheDocument();
    expect(assignPackagesToTourist).not.toHaveBeenCalled();
  });

  it("assigns the selected packages and reports the assignment", async () => {
    const user = userEvent.setup();
    const assignPackagesToTourist = vi.fn().mockResolvedValue(true);
    const onAssigned = vi.fn();
    useGuideAuthorizedPackages.mockReturnValue(
      hookState({ assignPackagesToTourist })
    );

    render(<AssignTouristPackageForm onAssigned={onAssigned} />);
    await cargarListados();
    await user.selectOptions(screen.getByLabelText("Tourist"), "ana");
    await user.click(
      screen.getByRole("checkbox", { name: /City Tour Colonial/ })
    );
    await user.click(
      screen.getByRole("checkbox", { name: /Aventura en la Sierra/ })
    );
    await user.click(screen.getByRole("button", { name: "Assign Packages" }));

    await waitFor(() =>
      expect(assignPackagesToTourist).toHaveBeenCalledWith("ana", [
        { PaqueteID: 3 },
        { PaqueteID: 1 },
      ])
    );
    expect(onAssigned).toHaveBeenCalledWith({
      touristUserName: "ana",
      packageIds: [3, 1],
    });
    await waitFor(() =>
      expect(
        screen.getByRole("checkbox", { name: /City Tour Colonial/ })
      ).not.toBeChecked()
    );
    expect(screen.getByText("0 seleccionado(s)")).toBeInTheDocument();
  });

  it("keeps the selection and skips onAssigned when the assignment fails", async () => {
    const user = userEvent.setup();
    const assignPackagesToTourist = vi.fn().mockResolvedValue(false);
    const onAssigned = vi.fn();
    useGuideAuthorizedPackages.mockReturnValue(
      hookState({ assignPackagesToTourist })
    );

    render(<AssignTouristPackageForm onAssigned={onAssigned} />);
    await cargarListados();
    await user.selectOptions(screen.getByLabelText("Tourist"), "ana");
    await user.click(
      screen.getByRole("checkbox", { name: /City Tour Colonial/ })
    );
    await user.click(screen.getByRole("button", { name: "Assign Packages" }));

    await waitFor(() => expect(assignPackagesToTourist).toHaveBeenCalled());
    expect(onAssigned).not.toHaveBeenCalled();
    expect(
      screen.getByRole("checkbox", { name: /City Tour Colonial/ })
    ).toBeChecked();
  });

  it("disables the submit button while saving", async () => {
    useGuideAuthorizedPackages.mockReturnValue(hookState({ saving: true }));

    render(<AssignTouristPackageForm />);
    await cargarListados();

    expect(screen.getByRole("button", { name: "Assigning..." })).toBeDisabled();
  });
});
