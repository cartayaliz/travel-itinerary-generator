import { render, screen } from "@testing-library/react";
import userEvent from "@testing-library/user-event";
import { describe, expect, it, vi } from "vitest";

import ConfirmModal from "./ConfirmModal";

describe("ConfirmModal", () => {
  it("muestra el título por defecto y el mensaje", () => {
    render(
      <ConfirmModal
        message="¿Seguro que deseas continuar?"
        onConfirm={vi.fn()}
        onCancel={vi.fn()}
      />
    );

    expect(
      screen.getByRole("heading", { name: "¿Estás seguro?" })
    ).toBeInTheDocument();
    expect(
      screen.getByText("¿Seguro que deseas continuar?")
    ).toBeInTheDocument();
  });

  it("usa título y textos personalizados", () => {
    render(
      <ConfirmModal
        title="Eliminar"
        message="No se puede deshacer"
        confirmText="Borrar"
        cancelText="Volver"
        onConfirm={vi.fn()}
        onCancel={vi.fn()}
      />
    );

    expect(screen.getByRole("heading", { name: "Eliminar" })).toBeInTheDocument();
    expect(screen.getByRole("button", { name: "Borrar" })).toBeInTheDocument();
    expect(screen.getByRole("button", { name: "Volver" })).toBeInTheDocument();
  });

  it("renderiza children en lugar del mensaje", () => {
    render(
      <ConfirmModal
        title="Aviso"
        message="este no debe verse"
        onConfirm={vi.fn()}
        onCancel={vi.fn()}
      >
        <p>contenido personalizado</p>
      </ConfirmModal>
    );

    expect(screen.getByText("contenido personalizado")).toBeInTheDocument();
    expect(screen.queryByText("este no debe verse")).not.toBeInTheDocument();
  });

  it("llama a confirmar y cancelar", async () => {
    const user = userEvent.setup();
    const onConfirm = vi.fn();
    const onCancel = vi.fn();

    render(
      <ConfirmModal message="msg" onConfirm={onConfirm} onCancel={onCancel} />
    );

    await user.click(screen.getByRole("button", { name: "Sí, continuar" }));
    expect(onConfirm).toHaveBeenCalledTimes(1);

    await user.click(screen.getByRole("button", { name: "Cancelar" }));
    expect(onCancel).toHaveBeenCalledTimes(1);
  });

  it("usa la clase destructiva cuando se pide", () => {
    render(
      <ConfirmModal
        message="msg"
        onConfirm={vi.fn()}
        onCancel={vi.fn()}
        isDestructive
        confirmText="Eliminar"
      />
    );

    expect(screen.getByRole("button", { name: "Eliminar" })).toHaveClass(
      "btn-delete"
    );
  });

  it("usa la clase primaria por defecto", () => {
    render(<ConfirmModal message="msg" onConfirm={vi.fn()} onCancel={vi.fn()} />);

    expect(
      screen.getByRole("button", { name: "Sí, continuar" })
    ).toHaveClass("btn-primary");
  });
});
