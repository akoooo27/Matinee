using System.Diagnostics.CodeAnalysis;

namespace SharedKernel;

[SuppressMessage(
    "Design",
    "CA1040:Avoid empty interfaces",
    Justification = "Marker interface for aggregate roots; repositories constrain on it, which an attribute cannot express.")]
public interface IAggregateRoot
{
}
