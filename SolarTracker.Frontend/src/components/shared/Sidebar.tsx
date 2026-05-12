import { NavLink } from "react-router-dom";
import { LayoutDashboard, MapPinned, SunMedium, Settings, Sun } from "lucide-react";
import { cn } from "@/lib/utils";
import { Separator } from "@/components/ui/separator";

const navItems = [
  { to: "/", icon: LayoutDashboard, label: "Dashboard", end: true },
  { to: "/installation-sites", icon: MapPinned, label: "Installationsorte" },
  { to: "/solar-panels", icon: SunMedium, label: "Solarpanels" },
  { to: "/configuration", icon: Settings, label: "Konfiguration" },
];

export function Sidebar() {
  return (
    <aside className="flex h-screen w-60 flex-col border-r bg-card">
      {/* Logo */}
      <div className="flex items-center gap-2 px-6 py-5">
        <Sun className="h-6 w-6 text-primary" />
        <span className="font-bold text-lg tracking-tight">SolarTracker</span>
      </div>

      <Separator />

      {/* Navigation */}
      <nav className="flex flex-col gap-1 p-3 flex-1">
        {navItems.map(({ to, icon: Icon, label, end }) => (
          <NavLink
            key={to}
            to={to}
            end={end}
            className={({ isActive }) =>
              cn(
                "flex items-center gap-3 rounded-md px-3 py-2 text-sm font-medium transition-colors",
                isActive
                  ? "bg-primary text-primary-foreground"
                  : "text-muted-foreground hover:bg-accent hover:text-accent-foreground"
              )
            }
          >
            <Icon className="h-4 w-4 shrink-0" />
            {label}
          </NavLink>
        ))}
      </nav>

      {/* Footer */}
      <div className="p-4 text-xs text-muted-foreground">
        <p>© {new Date().getFullYear()} SolarTracker</p>
      </div>
    </aside>
  );
}
