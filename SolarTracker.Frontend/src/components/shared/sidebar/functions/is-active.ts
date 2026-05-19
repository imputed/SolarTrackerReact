import type { MainSectionId } from "@/store/uiStore";

export function isActive(
  pathname: string,
  route: string,
  sectionId: MainSectionId,
  activeSection: MainSectionId,
): boolean {
  if (pathname === "/") {
    return activeSection === sectionId;
  }

  return pathname === route || pathname.startsWith(`${route}/`);
}
