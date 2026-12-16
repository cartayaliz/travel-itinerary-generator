import { render, screen, waitFor } from "@testing-library/react";
import userEvent from "@testing-library/user-event";
import { beforeEach, describe, expect, it, vi } from "vitest";

import AssignTouristPackageForm from "./AssignTouristPackageForm";
import { useGuideAuthorizedPackages } from "../../hooks/guide/useGuideAuthorizedPackages";

vi.mock("../../hooks/guide/useGuideAuthorizedPackages", () => ({
  useGuideAuthorizedPackages: vi.fn(),
}));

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

beforeEach(() => {
  vi.mocked(useGuideAuthorizedPackages).mockReset();
});

describe("AssignTouristPackageForm", () => {
  it("renders the form", () => {
    useGuideAuthorizedPackages.mockReturnValue(hookState());

    render(<AssignTouristPackageForm />);

    expect(
      screen.getByRole("heading", { name: "Assign Packages to Tourist" })
    ).toBeInTheDocument();
    expect(screen.getByLabelText("Tourist ID")).toBeInTheDocument();
    expect(screen.getByLabelText("Package IDs (comma-separated)")).toBeInTheDocument();
  });

  it("shows hook messages", () => {
    useGuideAuthorizedPackages.mockReturnValue(
      hookState({ error: "No autorizado", success: "Paquetes asignados" })
    );

    render(<AssignTouristPackageForm />);

    expect(screen.getByText("No autorizado")).toBeInTheDocument();
    expect(screen.getByText("Paquetes asignados")).toBeInTheDocument();
  });

  it("validates the tourist id", async () => {
    const user = userEvent.setup();
    const assignPackagesToTourist = vi.fn();
    useGuideAuthorizedPackages.mockReturnValue(hookState({ assignPackagesToTourist }));

    render(<AssignTouristPackageForm />);
    await user.type(screen.getByLabelText("Tourist username"), "   ");
    await user.type(screen.getByLabelText("Package IDs (comma-separated)"), "1");
    await user.click(screen.getByRole("button", { name: "Assign Packages" }));

    expect(screen.getByText("Ingresa el username del turista.")).toBeInTheDocument();
    expect(assignPackagesToTourist).not.toHaveBeenCalled();
  });

  it("requires at least one package id", async () => {
    const user = userEvent.setup();
    const assignPackagesToTourist = vi.fn();
    useGuideAuthorizedPackages.mockReturnValue(hookState({ assignPackagesToTourist }));

    render(<AssignTouristPackageForm />);
    await user.type(screen.getByLabelText("Tourist ID"), "5");
    await user.type(screen.getByLabelText("Package IDs (comma-separated)"), " , ");
    await user.click(screen.getByRole("button", { name: "Assign Packages" }));

    expect(screen.getByText("Ingresa al menos un nombre de paquete.")).toBeInTheDocument();
    expect(assignPackagesToTourist).not.toHaveBeenCalled();
  });



  it("assigns the parsed packages and reports the assignment", async () => {
    const user = userEvent.setup();
    const assignPackagesToTourist = vi.fn().mockResolvedValue(true);
    const onAssigned = vi.fn();
    useGuideAuthorizedPackages.mockReturnValue(
      hookState({ assignPackagesToTourist })
    );

    render(<AssignTouristPackageForm onAssigned={onAssigned} />);
    await user.type(screen.getByLabelText("Tourist username"), "ana");
    await user.type(
      screen.getByLabelText("Package IDs (comma-separated)"),
      "Habana Colonial, Viñales, Habana Colonial"
    );
    await user.click(screen.getByRole("button", { name: "Assign Packages" }));

    await waitFor(() =>
      expect(assignPackagesToTourist).toHaveBeenCalledWith("ana", [
        { Nombre: "Habana Colonial" },
        { Nombre: "Viñales" },
      ])
    );
    expect(onAssigned).toHaveBeenCalledWith({ touristUserName: "ana", packageNames: ["Habana Colonial", "Viñales"] });
    expect(screen.getByLabelText("Package IDs (comma-separated)")).toHaveValue("");
  });

  it("keeps the input and skips onAssigned when the assignment fails", async () => {
    const user = userEvent.setup();
    const assignPackagesToTourist = vi.fn().mockResolvedValue(false);
    const onAssigned = vi.fn();
    useGuideAuthorizedPackages.mockReturnValue(
      hookState({ assignPackagesToTourist })
    );

    render(<AssignTouristPackageForm onAssigned={onAssigned} />);
    await user.type(screen.getByLabelText("Tourist ID"), "5");
    await user.type(screen.getByLabelText("Package IDs (comma-separated)"), "3");
    await user.click(screen.getByRole("button", { name: "Assign Packages" }));

    await waitFor(() => expect(assignPackagesToTourist).toHaveBeenCalled());
    expect(onAssigned).not.toHaveBeenCalled();
    expect(screen.getByLabelText("Package IDs (comma-separated)")).toHaveValue("3");
  });

  it("disables the submit button while saving", () => {
    useGuideAuthorizedPackages.mockReturnValue(hookState({ saving: true }));

    render(<AssignTouristPackageForm />);

    expect(screen.getByRole("button", { name: "Assigning..." })).toBeDisabled();
  });
});
