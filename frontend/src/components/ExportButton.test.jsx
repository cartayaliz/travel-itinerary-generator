import { render, screen, waitFor } from "@testing-library/react";
import userEvent from "@testing-library/user-event";
import { beforeEach, describe, expect, it, vi } from "vitest";

import ExportButton from "./ExportButton";

const { html2canvasMock, saveMock, addImageMock, jsPDFMock, canvasMock } =
  vi.hoisted(() => ({
    html2canvasMock: vi.fn(),
    saveMock: vi.fn(),
    addImageMock: vi.fn(),
    canvasMock: {
      width: 400,
      height: 800,
      toDataURL: () => "data:image/png;base64,abc",
    },
    jsPDFMock: vi.fn(),
  }));

vi.mock("jspdf", () => ({
  default: jsPDFMock,
}));

vi.mock("html2canvas", () => ({
  default: html2canvasMock,
}));

beforeEach(() => {
  jsPDFMock.mockImplementation(function JsPdfMock() {
    return {
      internal: { pageSize: { getWidth: () => 210 } },
      addImage: addImageMock,
      save: saveMock,
    };
  });
  html2canvasMock.mockResolvedValue(canvasMock);
});

describe("ExportButton", () => {
  it("renders an accessible export button", () => {
    render(<ExportButton elementId="report" />);

    expect(
      screen.getByRole("button", { name: "⬇️" })
    ).toHaveAttribute("title", "Export to PDF");
  });

  it("does nothing when the target element does not exist", async () => {
    const user = userEvent.setup();

    render(<ExportButton elementId="missing" />);
    await user.click(screen.getByRole("button", { name: "⬇️" }));

    expect(html2canvasMock).not.toHaveBeenCalled();
    expect(saveMock).not.toHaveBeenCalled();
  });

  it("captures the target element and saves a PDF", async () => {
    const user = userEvent.setup();
    const target = document.createElement("div");
    target.id = "report";
    document.body.appendChild(target);

    render(<ExportButton elementId="report" />);
    await user.click(screen.getByRole("button", { name: "⬇️" }));

    await waitFor(() => expect(saveMock).toHaveBeenCalledWith("report.pdf"));
    expect(html2canvasMock).toHaveBeenCalledWith(
      target,
      expect.objectContaining({ scale: 2 })
    );
    expect(addImageMock).toHaveBeenCalledWith(
      "data:image/png;base64,abc",
      "PNG",
      0,
      0,
      210,
      expect.any(Number)
    );

    target.remove();
  });

  it("uses a custom file name", async () => {
    const user = userEvent.setup();
    const target = document.createElement("div");
    target.id = "custom";
    document.body.appendChild(target);

    render(<ExportButton elementId="custom" fileName="informe.pdf" />);
    await user.click(screen.getByRole("button", { name: "⬇️" }));

    await waitFor(() => expect(saveMock).toHaveBeenCalledWith("informe.pdf"));

    target.remove();
  });

  it("ignores export buttons while capturing", async () => {
    const user = userEvent.setup();
    const target = document.createElement("div");
    target.id = "report";
    document.body.appendChild(target);

    render(<ExportButton elementId="report" />);
    await user.click(screen.getByRole("button", { name: "⬇️" }));

    const options = html2canvasMock.mock.calls[0][1];
    const exportButton = document.createElement("button");
    exportButton.classList.add("btn-export-icon");
    const ignoredButton = document.createElement("button");
    ignoredButton.classList.add("btn-ignore-pdf");
    const normalButton = document.createElement("button");

    expect(options.ignoreElements(exportButton)).toBe(true);
    expect(options.ignoreElements(ignoredButton)).toBe(true);
    expect(options.ignoreElements(normalButton)).toBe(false);

    target.remove();
  });
});
