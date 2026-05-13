# Reference paths (analyze vertical slice)

Use these as templates; names differ per feature.

| Layer | Example |
|-------|---------|
| Analyze model | `SolarTracker.Application/Analysis/InstrumentationSamples/` |
| Query handler interface | `SolarTracker.Application/Interfaces/QueryHandlers/IPanelInstrumentationSampleQueryHandler.cs` |
| DTOs + mapping | `SolarTracker.Application/Dtos/PanelInstrumentationSample/`, `Mapping/PanelInstrumentationSampleMapping.cs` |
| Persistence | `SolarTracker.Infrastructure/Persistence/Entities/PanelInstrumentationSampleDb.cs`, `Configurations/`, `Mapping/` |
| Repository | `SolarTracker.Infrastructure/Repositories/Concrete/PanelInstrumentationSampleRepository.cs` |
| Analysis EF | `SolarTracker.Infrastructure/Analysis/InstrumentationSamples/` |
| Query handler impl | `SolarTracker.Infrastructure/QueryHandlers/InstrumentationSampleQueries/PanelInstrumentationSampleQueryHandler.cs` |
| API | `SolarTracker.Api/Endpoints/PanelInstrumentationSamples/` |
| Analyze validator | `SolarTracker.Api/Validation/Analyze/InstrumentationSampleAnalyzeRequestValidator.cs` |
| Registration | `SolarTracker.Api/Endpoints/ApiEndpointRegistration.cs`, `SolarTracker.IoC/InfrastructureDependencyInjection.cs` |

Related rules: `20-analysis-filtering.mdc`, `13-layer-infrastructure-queryhandlers.mdc`, `30-layer-presentation.mdc`.
