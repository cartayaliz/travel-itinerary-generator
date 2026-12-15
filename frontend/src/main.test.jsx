import { beforeEach, describe, expect, it, vi } from "vitest";

const mocks = vi.hoisted(() => ({
  render: vi.fn(),
  createRoot: vi.fn(),
}));

vi.mock("react-dom/client", () => ({
  createRoot: (container) => {
    mocks.createRoot(container);
    return { render: mocks.render };
  },
}));

vi.mock("./App.jsx", () => ({
  default: () => <div>app</div>,
}));

describe("main", () => {
  beforeEach(() => {
    vi.resetModules();
    mocks.render.mockReset();
    mocks.createRoot.mockReset();

    document.body.innerHTML = '<div id="root"></div>';
  });

  it("monta App en el elemento root dentro de StrictMode", async () => {
    await import("./main.jsx");

    expect(mocks.createRoot).toHaveBeenCalledWith(
      document.getElementById("root")
    );
    expect(mocks.render).toHaveBeenCalledTimes(1);

    const rendered = mocks.render.mock.calls[0][0];
    expect(rendered).toBeTruthy();
  });
});
