"use client";

import Link from "next/link";
import { usePathname } from "next/navigation";
import {
  LayoutDashboard,
  MapPinned,
  Settings,
  Sun,
  type LucideIcon,
} from "lucide-react";
import { cn } from "@/lib/utils";
import { Separator } from "@/components/ui/separator";
import { useUIStore, type MainSectionId } from "@/store/uiStore";

type NavItem = {
  href: `/#${MainSectionId}`;
  icon: LucideIcon;
  label: string;
  sectionId: MainSectionId;
  route: "/" | "/installation-sites" | "/configuration";
};

const navItems: readonly NavItem[] = [
  {
    href: "/#dashboard",
    icon: LayoutDashboard,
    label: "Dashboard",
    sectionId: "dashboard",
    route: "/",
  },
  {
    href: "/#installation-sites",
    icon: MapPinned,
    label: "Installationsorte",
    sectionId: "installation-sites",
    route: "/installation-sites",
  },
  {
    href: "/#configuration",
    icon: Settings,
    label: "Konfiguration",
    sectionId: "configuration",
    route: "/configuration",
  },
];

function isActive(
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

export function Sidebar() {
  const pathname = usePathname();
  const activeSection = useUIStore((state) => state.activeMainSection);
  const setActiveSection = useUIStore((state) => state.setActiveMainSection);

  return (
    <aside className="flex h-screen w-60 flex-col border-r bg-card">
      <div className="flex items-center gap-2 px-6 py-5">
        <Sun className="h-6 w-6 text-primary" />
        <span className="font-bold text-lg tracking-tight">SolarTracker</span>
      </div>

      <Separator />

      <nav className="flex flex-col gap-1 p-3 flex-1">
        {navItems.map(({ href, icon: Icon, label, route, sectionId }) => {
          const active = isActive(pathname, route, sectionId, activeSection);
          return (
            <Link
              key={href}
              href={href}
              onClick={() => setActiveSection(sectionId)}
              className={cn(
                "flex items-center gap-3 rounded-md px-3 py-2 text-sm font-medium transition-colors",
                active
                  ? "bg-primary text-primary-foreground"
                  : "text-muted-foreground hover:bg-accent hover:text-accent-foreground",
              )}
            >
              <Icon className="h-4 w-4 shrink-0" />
              {label}
            </Link>
          );
        })}
      </nav>

      <div className="p-4 text-xs text-muted-foreground">
        <p>(c) {new Date().getFullYear()} SolarTracker</p>
      </div>
    </aside>
  );
}
