import { create } from "zustand";

export type MainSectionId =
  | "dashboard"
  | "installation-sites"
  | "configuration";

type UIState = {
  sidebarOpen: boolean;
  activeMainSection: MainSectionId;
  toggleSidebar: () => void;
  setSidebarOpen: (open: boolean) => void;
  setActiveMainSection: (section: MainSectionId) => void;
};

export const useUIStore = create<UIState>((set) => ({
  sidebarOpen: true,
  activeMainSection: "dashboard",
  toggleSidebar: () => set((s) => ({ sidebarOpen: !s.sidebarOpen })),
  setSidebarOpen: (open) => set({ sidebarOpen: open }),
  setActiveMainSection: (section) => set({ activeMainSection: section }),
}));
