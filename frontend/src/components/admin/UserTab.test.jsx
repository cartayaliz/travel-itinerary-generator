import { render, screen } from "@testing-library/react";
import userEvent from "@testing-library/user-event";
import { describe, expect, it, vi } from "vitest";

import UserTab from "./UserTab";

vi.mock("./CreateUserTab", () => ({
  default: () => <div>create-user-tab</div>,
}));

vi.mock("./DeleteUserTab", () => ({
  default: () => <div>delete-user-tab</div>,
}));

describe("UserTab", () => {
  it("renderiza Users y muestra CreateUserTab por defecto", () => {
    render(<UserTab />);

    expect(screen.getByRole("heading", { name: "Users" })).toBeInTheDocument();
    expect(screen.getByText("create-user-tab")).toBeInTheDocument();
    expect(screen.queryByText("delete-user-tab")).not.toBeInTheDocument();
    expect(
      screen.getByRole("button", { name: "Create User" })
    ).toBeDisabled();
    expect(screen.getByRole("button", { name: "Delete User" })).toBeEnabled();
  });

  it("alterna entre Create User y Delete User", async () => {
    const user = userEvent.setup();
    render(<UserTab />);

    await user.click(screen.getByRole("button", { name: "Delete User" }));
    expect(screen.getByText("delete-user-tab")).toBeInTheDocument();
    expect(screen.queryByText("create-user-tab")).not.toBeInTheDocument();
    expect(
      screen.getByRole("button", { name: "Delete User" })
    ).toBeDisabled();
    expect(screen.getByRole("button", { name: "Create User" })).toBeEnabled();

    await user.click(screen.getByRole("button", { name: "Create User" }));
    expect(screen.getByText("create-user-tab")).toBeInTheDocument();
    expect(screen.queryByText("delete-user-tab")).not.toBeInTheDocument();
  });
});