import type { LinearMotorCommand } from "@/types/linear-motors/linear-motor-command";

export type LinearMotorPendingCommands = Partial<Record<number, LinearMotorCommand>>;
