import { render, screen } from "@testing-library/react";
import userEvent from "@testing-library/user-event";
import { describe, expect, it, vi } from "vitest";

import AdminSidebar from "./AdminSidebar";

describe("AdminSidebar", () => {
  it("muestra el menú y marca la pestaña activa", () => {
    render(
      <AdminSidebar
        activeTab="create-guia"
        onTabChange={vi.fn()}
        onLogout={vi.fn()}
      />
    );

    expect(
      screen.getByRole("heading", { name: "Admin Menu" })
    ).toBeInTheDocument();
    expect(
      screen.getByRole("button", { name: "Create Jefe de Operaciones" })
    ).toHaveAttribute("aria-pressed", "false");
    expect(
      screen.getByRole("button", { name: "Create Guia Turistico" })
    ).toHaveAttribute("aria-pressed", "true");
  });

  it("cambia de pestaña y cierra sesión", async () => {
    const user = userEvent.setup();
    const onTabChange = vi.fn();
    const onLogout = vi.fn();

    render(
      <AdminSidebar
        activeTab="create-jefe"
        onTabChange={onTabChange}
        onLogout={onLogout}
      />
    );

    await user.click(
      screen.getByRole("button", { name: "Create Guia Turistico" })
    );
    expect(onTabChange).toHaveBeenCalledWith("create-guia");

    await user.click(
      screen.getByRole("button", { name: "Create Jefe de Operaciones" })
    );
    expect(onTabChange).toHaveBeenCalledWith("create-jefe");

    await user.click(screen.getByRole("button", { name: "Logout" }));
    expect(onLogout).toHaveBeenCalledTimes(1);
  });
});
