import { Suspense } from "react";
import { SolarPanelsView } from "@/views/SolarPanelsView";

export const dynamic = "force-dynamic";

export default function Page() {
  return (
    <Suspense fallback={null}>
      <SolarPanelsView />
    </Suspense>
  );
}
