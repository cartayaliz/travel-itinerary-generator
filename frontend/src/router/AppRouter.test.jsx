import { render, screen } from "@testing-library/react";
import userEvent from "@testing-library/user-event";
import { MemoryRouter, Outlet } from "react-router-dom";
import { describe, expect, it, vi } from "vitest";

import AppRouter from "./AppRouter";

vi.mock("./ProtectedRoute", () => ({
  default: ({ allowedRoles = [] }) => (
    <>
      <span data-testid="allowed-roles">{allowedRoles.join(",")}</span>
      <Outlet />
    </>
  ),
}));

vi.mock("../views/public/HomeView", () => ({
  default: () => <div>home-view</div>,
}));
vi.mock("../views/auth/LoginView", () => ({
  default: () => <div>login-view</div>,
}));
vi.mock("../views/auth/RegisterView", () => ({
  default: () => <div>register-view</div>,
}));
vi.mock("../views/guide/GuideDashboardView", () => ({
  default: () => <div>guide-dashboard</div>,
}));
vi.mock("../views/guide/ItineraryDetailView", () => ({
  default: () => <div>itinerary-detail</div>,
}));
vi.mock("../views/guide/OtherGuidesView", () => ({
  default: () => <div>other-guides</div>,
}));
vi.mock("../views/tourist/TouristDashboardView", () => ({
  default: () => <div>tourist-dashboard</div>,
}));
vi.mock("../views/jefe/JefeDashboardView", () => ({
  default: () => <div>jefe-dashboard</div>,
}));
vi.mock("../views/jefe/ReportsView", () => ({
  default: () => <div>reports-view</div>,
}));
vi.mock("../views/admin/AdminDashboardView", () => ({
  default: () => <div>admin-dashboard</div>,
}));
vi.mock("../components/tourist/TouristReview", () => ({
  default: ({ onCancel }) => (
    <button type="button" onClick={onCancel}>
      review-cancel
    </button>
  ),
}));

function renderAt(path) {
  return render(
    <MemoryRouter initialEntries={[path]}>
      <AppRouter />
    </MemoryRouter>
  );
}

describe("AppRouter", () => {
  it.each([
    ["/", "home-view"],
    ["/login", "login-view"],
    ["/register", "register-view"],
  ])("renderiza la ruta pública %s", (path, expected) => {
    renderAt(path);

    expect(screen.getByText(expected)).toBeInTheDocument();
    expect(screen.queryByTestId("allowed-roles")).not.toBeInTheDocument();
  });

  it.each([
    ["/guia/dashboard", "guide-dashboard"],
    ["/guia/itinerary/5", "itinerary-detail"],
    ["/guia/other-guides", "other-guides"],
  ])("protege la ruta del guía %s", (path, expected) => {
    renderAt(path);

    expect(screen.getByText(expected)).toBeInTheDocument();
    expect(screen.getByTestId("allowed-roles")).toHaveTextContent(
      "guiaturistico"
    );
  });

  it("protege la ruta del turista y su dashboard", () => {
    renderAt("/turista/dashboard");

    expect(screen.getByText("tourist-dashboard")).toBeInTheDocument();
    expect(screen.getByTestId("allowed-roles")).toHaveTextContent("turista");
  });

  it("protege las rutas del jefe de operaciones", () => {
    renderAt("/jefe/dashboard");
    expect(screen.getByText("jefe-dashboard")).toBeInTheDocument();
    expect(screen.getByTestId("allowed-roles")).toHaveTextContent(
      "jefeoperaciones"
    );
  });

  it("protege los reportes para el jefe de operaciones", () => {
    renderAt("/reports");
    expect(screen.getByText("reports-view")).toBeInTheDocument();
    expect(screen.getByTestId("allowed-roles")).toHaveTextContent(
      "jefeoperaciones"
    );
  });

  it("protege el dashboard del administrador", () => {
    renderAt("/admin/dashboard");
    expect(screen.getByText("admin-dashboard")).toBeInTheDocument();
    expect(screen.getByTestId("allowed-roles")).toHaveTextContent("admin");
  });

  it("cancela la reseña y vuelve al dashboard del turista", async () => {
    const user = userEvent.setup();
    renderAt("/Review");

    await user.click(screen.getByRole("button", { name: "review-cancel" }));

    expect(screen.getByText("tourist-dashboard")).toBeInTheDocument();
  });
});
