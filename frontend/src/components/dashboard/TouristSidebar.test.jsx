import { render, screen } from "@testing-library/react";
import userEvent from "@testing-library/user-event";
import { describe, expect, it, vi } from "vitest";

import TouristSidebar from "./TouristSidebar";

describe("TouristSidebar", () => {
  it("muestra el menú y marca la pestaña activa", () => {
    render(
      <TouristSidebar
        activeTab="reviews"
        onTabChange={vi.fn()}
        onLogout={vi.fn()}
      />
    );

    expect(
      screen.getByRole("heading", { name: "Tourist Menu" })
    ).toBeInTheDocument();
    expect(
      screen.getByRole("button", { name: "My Reviews" })
    ).toHaveAttribute("aria-pressed", "true");
    expect(
      screen.getByRole("button", { name: "My Itinerary" })
    ).toHaveAttribute("aria-pressed", "false");
  });

  it("cambia de pestaña y cierra sesión", async () => {
    const user = userEvent.setup();
    const onTabChange = vi.fn();
    const onLogout = vi.fn();

    render(
      <TouristSidebar
        activeTab="itinerary"
        onTabChange={onTabChange}
        onLogout={onLogout}
      />
    );

    await user.click(screen.getByRole("button", { name: "Requests" }));
    expect(onTabChange).toHaveBeenCalledWith("requests");

    await user.click(screen.getByRole("button", { name: "My Itinerary" }));
    expect(onTabChange).toHaveBeenCalledWith("itinerary");

    await user.click(screen.getByRole("button", { name: "My Reviews" }));
    expect(onTabChange).toHaveBeenCalledWith("reviews");

    await user.click(screen.getByRole("button", { name: "Logout" }));
    expect(onLogout).toHaveBeenCalledTimes(1);
  });
});
