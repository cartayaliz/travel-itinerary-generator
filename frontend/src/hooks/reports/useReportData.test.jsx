import { renderHook, waitFor } from "@testing-library/react";
import { describe, expect, it, vi } from "vitest";

import { useReportData } from "./useReportData";

describe("useReportData", () => {
  it("carga una lista y apaga el loading", async () => {
    const loader = vi.fn().mockResolvedValue([{ id: 1 }]);

    const { result } = renderHook(() => useReportData(loader));

    expect(result.current.loading).toBe(true);
    await waitFor(() => expect(result.current.loading).toBe(false));

    expect(result.current.data).toEqual([{ id: 1 }]);
    expect(result.current.error).toBe("");
  });

  it("normaliza a lista vacía si la respuesta no es un arreglo", async () => {
    const loader = vi.fn().mockResolvedValue({ items: [] });

    const { result } = renderHook(() => useReportData(loader));

    await waitFor(() => expect(result.current.loading).toBe(false));

    expect(result.current.data).toEqual([]);
  });

  it("conserva el valor inicial cuando los datos no son una lista", async () => {
    const loader = vi.fn().mockResolvedValue(null);

    const { result } = renderHook(() =>
      useReportData(loader, { total: 0 })
    );

    await waitFor(() => expect(result.current.loading).toBe(false));

    expect(result.current.data).toEqual({ total: 0 });
  });

  it("expone el mensaje de error del loader", async () => {
    const loader = vi.fn().mockRejectedValue(new Error("sin datos"));

    const { result } = renderHook(() => useReportData(loader));

    await waitFor(() => expect(result.current.loading).toBe(false));

    expect(result.current.error).toBe("sin datos");
    expect(result.current.data).toEqual([]);
  });

  it("usa un mensaje de error por defecto", async () => {
    const loader = vi.fn().mockRejectedValue({});

    const { result } = renderHook(() => useReportData(loader));

    await waitFor(() => expect(result.current.loading).toBe(false));

    expect(result.current.error).toBe("Could not load report data.");
  });

  it("vuelve a cargar cuando cambia el loader", async () => {
    const first = vi.fn().mockResolvedValue([{ id: 1 }]);
    const second = vi.fn().mockResolvedValue([{ id: 2 }]);

    const { result, rerender } = renderHook(
      ({ loader }) => useReportData(loader),
      { initialProps: { loader: first } }
    );

    await waitFor(() => expect(result.current.data).toEqual([{ id: 1 }]));

    rerender({ loader: second });

    await waitFor(() => expect(result.current.data).toEqual([{ id: 2 }]));
    expect(second).toHaveBeenCalledTimes(1);
  });
});
