namespace DevHabit.Api.Services;

public sealed class SortMappingDefinition<TSource, TDestination> : ISortMappingDefinition
{
    public Type SourceType => typeof(TSource);
    public Type DestinationType => typeof(TDestination);
    public required SortMapping[] Mappings { get; init; }
}
