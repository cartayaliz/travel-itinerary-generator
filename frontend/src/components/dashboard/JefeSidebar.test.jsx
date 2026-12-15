import { render, screen } from "@testing-library/react";
import userEvent from "@testing-library/user-event";
import { MemoryRouter } from "react-router-dom";
import { describe, expect, it, vi } from "vitest";

import JefeSidebar from "./JefeSidebar";

const mocks = vi.hoisted(() => ({ navigate: vi.fn() }));

vi.mock("react-router-dom", async (importOriginal) => {
  const actual = await importOriginal();
  return {
    ...actual,
    useNavigate: () => mocks.navigate,
  };
});

function renderSidebar(props = {}) {
  return render(
    <MemoryRouter>
      <JefeSidebar
        activeTab="validate"
        onTabChange={vi.fn()}
        onLogout={vi.fn()}
        {...props}
      />
    </MemoryRouter>
  );
}

describe("JefeSidebar", () => {
  it("muestra el menú y marca la pestaña activa", () => {
    renderSidebar();

    expect(
      screen.getByRole("heading", { name: "Chief Operations" })
    ).toBeInTheDocument();
    expect(
      screen.getByRole("button", { name: "Validate Itineraries" })
    ).toHaveAttribute("aria-pressed", "true");
    expect(
      screen.getByRole("button", { name: "Create Itinerary" })
    ).toHaveAttribute("aria-pressed", "false");
  });

  it("cambia de pestaña y cierra sesión", async () => {
    const user = userEvent.setup();
    const onTabChange = vi.fn();
    const onLogout = vi.fn();

    renderSidebar({ onTabChange, onLogout });

    await user.click(screen.getByRole("button", { name: "Authorize Guides" }));
    expect(onTabChange).toHaveBeenCalledWith("authorize");

    await user.click(screen.getByRole("button", { name: "Create Itinerary" }));
    expect(onTabChange).toHaveBeenCalledWith("create-itinerary");

    await user.click(screen.getByRole("button", { name: "Validate Itineraries" }));
    expect(onTabChange).toHaveBeenCalledWith("validate");

    await user.click(screen.getByRole("button", { name: "Create Package" }));
    expect(onTabChange).toHaveBeenCalledWith("create-package");

    await user.click(screen.getByRole("button", { name: "Create Category" }));
    expect(onTabChange).toHaveBeenCalledWith("create-category");

    await user.click(screen.getByRole("button", { name: "Logout" }));
    expect(onLogout).toHaveBeenCalledTimes(1);
  });

  it("navega a los reportes", async () => {
    const user = userEvent.setup();

    renderSidebar();

    await user.click(screen.getByRole("button", { name: "Reports" }));
    expect(mocks.navigate).toHaveBeenCalledWith("/reports");
  });
});
