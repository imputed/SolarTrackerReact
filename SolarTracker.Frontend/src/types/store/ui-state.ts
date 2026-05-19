import type { MainSectionId } from "@/types/store/main-section-id";

export type UIState = {
  sidebarOpen: boolean;
  activeMainSection: MainSectionId;
  toggleSidebar: () => void;
  setSidebarOpen: (open: boolean) => void;
  setActiveMainSection: (section: MainSectionId) => void;
};
