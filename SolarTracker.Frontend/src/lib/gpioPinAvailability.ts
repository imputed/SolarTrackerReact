import type { InstallationSite } from "@/lib/schemas";

export type GpioPinOwnerKind = "LinearMotor" | "TiltMeasuringUnit" | "CurrentMeasuringUnit";

export interface GpioPinAssignment {
  pin: number;
  ownerKind: GpioPinOwnerKind;
  ownerEntityId: number;
}

export interface GpioPinConflict {
  pin: number;
  existingOwnerKind: GpioPinOwnerKind;
  existingOwnerEntityId: number;
}

export interface GpioPinOwnerExclusion {
  ownerKind: GpioPinOwnerKind;
  ownerEntityId: number;
}

export function collectGpioPinAssignments(site: InstallationSite | null | undefined): GpioPinAssignment[] {
  if (!site) {
    return [];
  }

  const assignments: GpioPinAssignment[] = [];
  for (const panel of site.solarPanels) {
    for (const motor of panel.linearMotors) {
      assignments.push({ pin: motor.moveUpGpioPin, ownerKind: "LinearMotor", ownerEntityId: motor.id });
      assignments.push({ pin: motor.moveDownGpioPin, ownerKind: "LinearMotor", ownerEntityId: motor.id });
    }
    if (panel.tiltMeasuringUnit) {
      assignments.push({
        pin: panel.tiltMeasuringUnit.gpioPin,
        ownerKind: "TiltMeasuringUnit",
        ownerEntityId: panel.tiltMeasuringUnit.id,
      });
    }
    if (panel.currentMeasuringUnit) {
      assignments.push({
        pin: panel.currentMeasuringUnit.gpioPin,
        ownerKind: "CurrentMeasuringUnit",
        ownerEntityId: panel.currentMeasuringUnit.id,
      });
    }
  }

  return assignments;
}

export function findGpioPinConflict(
  pin: number,
  assignments: readonly GpioPinAssignment[],
  exclusion?: GpioPinOwnerExclusion,
): GpioPinConflict | null {
  for (const assignment of assignments) {
    if (assignment.pin !== pin) {
      continue;
    }
    if (
      exclusion &&
      assignment.ownerKind === exclusion.ownerKind &&
      assignment.ownerEntityId === exclusion.ownerEntityId
    ) {
      continue;
    }
    return {
      pin: assignment.pin,
      existingOwnerKind: assignment.ownerKind,
      existingOwnerEntityId: assignment.ownerEntityId,
    };
  }
  return null;
}

const OWNER_LABELS: Record<GpioPinOwnerKind, string> = {
  LinearMotor: "Linearmotor",
  TiltMeasuringUnit: "Neigungssensor",
  CurrentMeasuringUnit: "Stromsensor",
};

export function formatGpioPinConflictMessage(conflict: GpioPinConflict): string {
  const label = OWNER_LABELS[conflict.existingOwnerKind] ?? conflict.existingOwnerKind;
  return `GPIO Pin ${conflict.pin} ist bereits am ${label} #${conflict.existingOwnerEntityId} dieses Standorts vergeben.`;
}
