import { create } from "zustand";
import type { UIState } from "@/types/store/ui-state";

export type { MainSectionId } from "@/types/store/main-section-id";

export const useUIStore = create<UIState>((set) => ({
  sidebarOpen: true,
  activeMainSection: "dashboard",
  toggleSidebar: () => set((s) => ({ sidebarOpen: !s.sidebarOpen })),
  setSidebarOpen: (open) => set({ sidebarOpen: open }),
  setActiveMainSection: (section) => set({ activeMainSection: section }),
}));
