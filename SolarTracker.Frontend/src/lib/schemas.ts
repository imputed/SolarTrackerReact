import { z } from "zod";

const optionalTextSchema = z.string().trim().max(200);

export const lookupByIdFormSchema = z.object({
  id: z.coerce.number().int().positive(),
});

export type LookupByIdFormValues = z.infer<typeof lookupByIdFormSchema>;

export const hardwareTypeSchema = z.object({
  id: z.number().int(),
  displayName: z.string(),
  category: z.string(),
  description: z.string(),
});

export type HardwareType = z.infer<typeof hardwareTypeSchema>;

export const linearMotorSchema = z.object({
  id: z.number().int(),
  solarPanelId: z.number().int(),
  name: z.string().nullable(),
  moveUpGpioPin: z.number().int(),
  moveDownGpioPin: z.number().int(),
});

export type LinearMotor = z.infer<typeof linearMotorSchema>;

export const tiltMeasuringUnitSchema = z.object({
  id: z.number().int(),
  solarPanelId: z.number().int(),
  name: z.string().nullable(),
  gpioPin: z.number().int(),
});

export type TiltMeasuringUnit = z.infer<typeof tiltMeasuringUnitSchema>;

export const currentMeasuringUnitSchema = z.object({
  id: z.number().int(),
  solarPanelId: z.number().int(),
  name: z.string().nullable(),
  gpioPin: z.number().int(),
});

export type CurrentMeasuringUnit = z.infer<typeof currentMeasuringUnitSchema>;

export const solarPanelSchema = z.object({
  id: z.number().int(),
  installationSiteId: z.number().int(),
  serialNumber: z.string().nullable(),
  solarModuleGuid: z.string(),
  hardwareConfigurationGuid: z.string(),
  tiltMeasuringUnit: tiltMeasuringUnitSchema.nullable(),
  currentMeasuringUnit: currentMeasuringUnitSchema.nullable(),
  linearMotors: z.array(linearMotorSchema),
});

export type SolarPanel = z.infer<typeof solarPanelSchema>;

export const installationSiteSchema = z.object({
  id: z.number().int(),
  name: z.string(),
  latitude: z.number(),
  longitude: z.number(),
  solarPanels: z.array(solarPanelSchema),
});

export type InstallationSite = z.infer<typeof installationSiteSchema>;

export const solarTrackingConfigurationSchema = z.object({
  solarPanelId: z.number().int(),
  positionThresholdDegrees: z.number(),
  stepDurationMs: z.number().int(),
  maxAdjustmentSteps: z.number().int(),
  enabled: z.boolean(),
});

export type SolarTrackingConfiguration = z.infer<typeof solarTrackingConfigurationSchema>;

export const panelInstrumentationSampleSchema = z.object({
  id: z.number().int(),
  solarPanelId: z.number().int(),
  recordedAtUtc: z.string(),
  tiltDegrees: z.number(),
  currentMilliamps: z.number(),
});

export type PanelInstrumentationSample = z.infer<typeof panelInstrumentationSampleSchema>;

export const livePanelInstrumentationSchema = z.object({
  solarPanelId: z.number().int(),
  isComplete: z.boolean(),
  tiltDegrees: z.number().nullable(),
  currentMilliamps: z.number().nullable(),
  timestampUtc: z.string(),
});

export type LivePanelInstrumentation = z.infer<typeof livePanelInstrumentationSchema>;

export const solarOptimizationScheduleConfigurationSchema = z.object({
  intervalMinutes: z.number().int(),
});

export type SolarOptimizationScheduleConfiguration = z.infer<
  typeof solarOptimizationScheduleConfigurationSchema
>;

export const createInstallationSiteFormSchema = z.object({
  name: z.string().trim().min(1, "Name ist erforderlich."),
  latitude: z.coerce.number().min(-90).max(90),
  longitude: z.coerce.number().min(-180).max(180),
});

export type CreateInstallationSiteFormValues = z.infer<typeof createInstallationSiteFormSchema>;

export const createSolarPanelFormSchema = z.object({
  installationSiteId: z.coerce.number().int().positive(),
  serialNumber: optionalTextSchema.optional().or(z.literal("")),
});

export type CreateSolarPanelFormValues = z.infer<typeof createSolarPanelFormSchema>;

export const createLinearMotorFormSchema = z
  .object({
    name: optionalTextSchema.optional().or(z.literal("")),
    moveUpGpioPin: z.coerce.number().int().min(0).max(27),
    moveDownGpioPin: z.coerce.number().int().min(0).max(27),
  })
  .refine((value) => value.moveUpGpioPin !== value.moveDownGpioPin, {
    message: "Move-Up- und Move-Down-Pin müssen unterschiedlich sein.",
    path: ["moveDownGpioPin"],
  });

export type CreateLinearMotorFormValues = z.infer<typeof createLinearMotorFormSchema>;

export const panelUnitFormSchema = z.object({
  name: optionalTextSchema.optional().or(z.literal("")),
  gpioPin: z.coerce.number().int().min(0).max(27),
});

export type PanelUnitFormValues = z.infer<typeof panelUnitFormSchema>;

export const trackingConfigurationFormSchema = z.object({
  positionThresholdDegrees: z.coerce.number().positive(),
  stepDurationMs: z.coerce.number().int().positive(),
  maxAdjustmentSteps: z.coerce.number().int().positive(),
  enabled: z.boolean(),
});

export type TrackingConfigurationFormValues = z.infer<typeof trackingConfigurationFormSchema>;

export const optimizationScheduleFormSchema = z.object({
  intervalMinutes: z.coerce.number().int().positive(),
});

export type OptimizationScheduleFormValues = z.infer<typeof optimizationScheduleFormSchema>;

export const socDeviceSchema = z.object({
  id: z.number().int(),
  installationSiteId: z.number().int(),
  name: z.string(),
  createdAt: z.string(),
  lastSeenAt: z.string().nullable(),
  isActive: z.boolean(),
  isConnected: z.boolean(),
});

export type SoCDevice = z.infer<typeof socDeviceSchema>;

export const socDevicePairingPendingSchema = z.object({
  userCode: z.string(),
  formattedUserCode: z.string(),
  createdAt: z.string(),
  expiresAt: z.string(),
  hardwareConfigurationGuid: z.string(),
  solarModuleCount: z.number().int(),
});

export type SoCDevicePairingPending = z.infer<typeof socDevicePairingPendingSchema>;

export const approveSoCDevicePairingFormSchema = z.object({
  installationSiteId: z.coerce.number().int().positive(),
  name: z.string().trim().min(1, "Name ist erforderlich.").max(128),
});

export type ApproveSoCDevicePairingFormValues = z.infer<typeof approveSoCDevicePairingFormSchema>;
