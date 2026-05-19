import type { LucideIcon } from "lucide-react";
import type { MainSectionId } from "@/types/store/main-section-id";

export type NavItem = {
  href: `/#${MainSectionId}`;
  icon: LucideIcon;
  label: string;
  sectionId: MainSectionId;
  route: "/" | "/installation-sites" | "/configuration";
};
