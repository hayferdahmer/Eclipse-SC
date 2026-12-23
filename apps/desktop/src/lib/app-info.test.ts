import { describe, expect, it } from "vitest";
import { connectionLabel } from "./app-info";

describe("connectionLabel", () => {
  it("reports a connected native core", () => {
    expect(connectionLabel(true)).toBe("Native core connected");
  });

  it("identifies browser preview without claiming native access", () => {
    expect(connectionLabel(false)).toBe("Preview mode");
  });
});
