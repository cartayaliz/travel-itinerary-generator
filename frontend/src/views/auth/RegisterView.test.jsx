import { render, screen, waitFor } from "@testing-library/react";
import userEvent from "@testing-library/user-event";
import { MemoryRouter, useLocation } from "react-router-dom";
import { beforeEach, describe, expect, it, vi } from "vitest";

import Register from "./RegisterView";
import { registrarTurista } from "../../services/authService";

vi.mock("../../services/authService", () => ({
  registrarTurista: vi.fn(),
}));

function LocationProbe() {
  const location = useLocation();
  return <p data-testid="location">{location.pathname}</p>;
}

function renderRegister() {
  return render(
    <MemoryRouter initialEntries={["/register"]}>
      <Register />
      <LocationProbe />
    </MemoryRouter>
  );
}

async function fillForm(
  user,
  {
    userName = "maria",
    nombre = "María Pérez",
    edad = "30",
    password = "secreta1",
  } = {}
) {
  await user.type(screen.getByLabelText("Nombre de usuario"), userName);
  await user.type(screen.getByLabelText("Nombre completo"), nombre);
  await user.type(screen.getByLabelText("Edad"), edad);
  await user.type(screen.getByLabelText("Contraseña"), password);
}

beforeEach(() => {
  vi.mocked(registrarTurista).mockReset();
});

describe("RegisterView", () => {
  it("renders the registration form", () => {
    renderRegister();

    expect(
      screen.getByRole("heading", { name: "Registro de Turista" })
    ).toBeInTheDocument();
    expect(screen.getByLabelText("Nombre de usuario")).toBeInTheDocument();
    expect(screen.getByLabelText("Nombre completo")).toBeInTheDocument();
    expect(screen.getByLabelText("Edad")).toBeInTheDocument();
    expect(screen.getByLabelText("Contraseña")).toBeInTheDocument();
  });

  it("requires every field", async () => {
    const user = userEvent.setup();

    renderRegister();
    await user.click(screen.getByRole("button", { name: "Registrarse" }));

    expect(
      screen.getByText("Por favor, llena todos los campos")
    ).toBeInTheDocument();
    expect(registrarTurista).not.toHaveBeenCalled();
  });

  it("requires a password with at least one letter and one number", async () => {
    const user = userEvent.setup();

    renderRegister();
    await fillForm(user, { password: "sololetras" });
    await user.click(screen.getByRole("button", { name: "Registrarse" }));

    expect(
      screen.getByText(
        "La contraseña debe contener al menos una letra y un número"
      )
    ).toBeInTheDocument();
    expect(registrarTurista).not.toHaveBeenCalled();
  });

  it("rejects a non-positive age", async () => {
    const user = userEvent.setup();

    renderRegister();
    await fillForm(user, { edad: "0" });
    await user.click(screen.getByRole("button", { name: "Registrarse" }));

    expect(
      screen.getByText("Tu edad debe ser mayor que 0")
    ).toBeInTheDocument();
    expect(registrarTurista).not.toHaveBeenCalled();
  });

  it("trims userName and nombre, registers the tourist and redirects to login", async () => {
    const user = userEvent.setup();
    registrarTurista.mockResolvedValue({});

    renderRegister();
    await fillForm(user, {
      userName: "  maria  ",
      nombre: "  María Pérez  ",
    });
    await user.click(screen.getByRole("button", { name: "Registrarse" }));

    await waitFor(() =>
      expect(screen.getByTestId("location")).toHaveTextContent("/login")
    );
    expect(registrarTurista).toHaveBeenCalledWith({
      userName: "maria",
      nombre: "María Pérez",
      edad: "30",
      password: "secreta1",
    });
  });

  it("shows a specific message when the userName already exists", async () => {
    const user = userEvent.setup();
    const mensajeDuplicado =
      'El nombre de usuario "maria" ya está en uso. Elige otro.';
    registrarTurista.mockRejectedValue(new Error(mensajeDuplicado));

    renderRegister();
    await fillForm(user);
    await user.click(screen.getByRole("button", { name: "Registrarse" }));

    expect(await screen.findByText(mensajeDuplicado)).toBeInTheDocument();
    expect(screen.getByTestId("location")).toHaveTextContent("/register");
  });

  it("shows the registration error", async () => {
    const user = userEvent.setup();
    registrarTurista.mockRejectedValue(new Error("El usuario ya existe"));

    renderRegister();
    await fillForm(user);
    await user.click(screen.getByRole("button", { name: "Registrarse" }));

    expect(await screen.findByText("El usuario ya existe")).toBeInTheDocument();
    expect(screen.getByTestId("location")).toHaveTextContent("/register");
  });

  it("shows a fallback error when the failure has no message", async () => {
    const user = userEvent.setup();
    registrarTurista.mockRejectedValue({});

    renderRegister();
    await fillForm(user);
    await user.click(screen.getByRole("button", { name: "Registrarse" }));

    expect(
      await screen.findByText(
        "No se pudo completar el registro. Intenta nuevamente."
      )
    ).toBeInTheDocument();
  });

  it("shows a loading state while registering", async () => {
    const user = userEvent.setup();
    registrarTurista.mockReturnValue(new Promise(() => {}));

    renderRegister();
    await fillForm(user);
    await user.click(screen.getByRole("button", { name: "Registrarse" }));

    expect(
      screen.getByRole("button", { name: "Registrando..." })
    ).toBeDisabled();
  });

  it("clears the error when the user edits a field", async () => {
    const user = userEvent.setup();

    renderRegister();
    await user.click(screen.getByRole("button", { name: "Registrarse" }));
    expect(
      screen.getByText("Por favor, llena todos los campos")
    ).toBeInTheDocument();

    await user.type(screen.getByLabelText("Nombre de usuario"), "maria");
    expect(
      screen.queryByText("Por favor, llena todos los campos")
    ).not.toBeInTheDocument();
  });
});