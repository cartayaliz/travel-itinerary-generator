import { render, screen } from "@testing-library/react";
import { describe, expect, it, vi } from "vitest";

import App from "./App";

vi.mock("./router/AppRouter", () => ({
  default: () => <div>app-router</div>,
}));

vi.mock("react-router-dom", async (importOriginal) => {
  const actual = await importOriginal();
  return {
    ...actual,
    BrowserRouter: ({ children }) => <div data-testid="browser-router">{children}</div>,
  };
});

describe("App", () => {
  it("monta el router dentro del BrowserRouter", () => {
    render(<App />);

    expect(screen.getByTestId("browser-router")).toBeInTheDocument();
    expect(screen.getByText("app-router")).toBeInTheDocument();
  });
});
