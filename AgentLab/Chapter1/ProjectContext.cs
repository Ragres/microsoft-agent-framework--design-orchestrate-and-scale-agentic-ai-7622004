using System.ComponentModel;

namespace AgentLab.Chapter1;

/// Summary
/// Project context acumulated across conversation turns
/// 

public sealed record ProjectContext(
    string? ProductName,
    string? TechStack,
    [property: Description ("The full feature specification in markdown. Always required - use empty string if none")]
    string Feature ="")

{
    public static ProjectContext Empty => new(null, null ,"");
}

/// Summary
/// Delta extracted each turn by the LLM
/// Null fields mean "no new info".

public sealed record ProjectContextDelta(
    string? ProductName,
    string? TechStack,
    [property: Description ("The full feature specification in markdown. Always required - use empty string if none")]
    string Feature="");