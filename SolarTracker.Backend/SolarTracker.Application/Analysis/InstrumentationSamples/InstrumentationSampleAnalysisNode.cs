using System.Text.Json.Serialization;

namespace SolarTracker.Application.Analysis.InstrumentationSamples;

[JsonPolymorphic(TypeDiscriminatorPropertyName = "kind")]
[JsonDerivedType(typeof(InstrumentationSampleLeafPredicate), "predicate")]
[JsonDerivedType(typeof(InstrumentationSampleAllNode), "all")]
[JsonDerivedType(typeof(InstrumentationSampleAnyNode), "any")]
public abstract record InstrumentationSampleAnalysisNode;
