import { describe, expect, it } from "vitest";

import { hashearPasswordSHA256 } from "./crypto";

describe("hashearPasswordSHA256", () => {
  it("returns the lowercase hex SHA-256 digest", async () => {
    await expect(hashearPasswordSHA256("abc")).resolves.toBe(
      "ba7816bf8f01cfea414140de5dae2223b00361a396177a9cb410ff61f20015ad"
    );
  });

  it("produces different hashes for different inputs", async () => {
    const first = await hashearPasswordSHA256("secreta1");
    const second = await hashearPasswordSHA256("secreta2");

    expect(first).not.toBe(second);
    expect(first).toHaveLength(64);
  });

  it("hashes the empty string deterministically", async () => {
    await expect(hashearPasswordSHA256("")).resolves.toBe(
      "e3b0c44298fc1c149afbf4c8996fb92427ae41e4649b934ca495991b7852b855"
    );
  });
});
