"use client";

import { useEffect } from "react";
import { useUIStore, type MainSectionId } from "@/store/uiStore";

const homeSections: readonly MainSectionId[] = ["dashboard", "installation-sites", "configuration"];

export function useHomeMainSectionScroll() {
  const setActiveMainSection = useUIStore((state) => state.setActiveMainSection);

  useEffect(() => {
    const scrollContainer = document.querySelector<HTMLElement>("[data-main-scroll-container]");
    const sectionElements = homeSections
      .map((sectionId) => document.getElementById(sectionId))
      .filter((element): element is HTMLElement => element !== null);

    const updateActiveSection = () => {
      if (scrollContainer === null || sectionElements.length === 0) {
        return;
      }

      const activationLine = scrollContainer.scrollTop + scrollContainer.clientHeight * 0.3;
      const activeSection =
        sectionElements.findLast((sectionElement) => sectionElement.offsetTop <= activationLine) ??
        sectionElements[0];

      if (homeSections.includes(activeSection.id as MainSectionId)) {
        setActiveMainSection(activeSection.id as MainSectionId);
      }
    };

    const initialHashSection = window.location.hash.slice(1);
    if (homeSections.includes(initialHashSection as MainSectionId)) {
      setActiveMainSection(initialHashSection as MainSectionId);
    } else {
      setActiveMainSection("dashboard");
    }

    updateActiveSection();

    scrollContainer?.addEventListener("scroll", updateActiveSection, { passive: true });
    window.addEventListener("resize", updateActiveSection);
    window.addEventListener("hashchange", updateActiveSection);

    return () => {
      scrollContainer?.removeEventListener("scroll", updateActiveSection);
      window.removeEventListener("resize", updateActiveSection);
      window.removeEventListener("hashchange", updateActiveSection);
    };
  }, [setActiveMainSection]);
}
