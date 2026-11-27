namespace Kindling.Domain.Primitives;

/// <summary>
/// The base class for aggregate roots in the domain layer.
/// </summary>
/// <typeparam name="TId">The aggregate root's id type.</typeparam>
/// <remarks>
/// An aggregate root serves as an interface which manages the lifecycle of an aggregate and provides access to a group of related entities and value objects, collectively known as an aggregate.
/// Aggregate roots are identified and compared based on their id, which is inherited from the <see cref="Entity{TId}"/> base class.
/// Aggregate roots are responsible for maintaining the integrity and consistency of the entities within the aggregate and enforcing the business rules of the domain context.
/// Entities within an aggregate are guarded and can only be orchestrated by the aggregate root; they should not be accessed or called directly externally.
/// </remarks>
/// <seealso cref="Entity{TId}"/>
public abstract class AggregateRoot<TId> : Entity<TId> where TId : notnull
{

  /// <summary>
  /// A property used to manage concurrency across lifecycles.
  /// </summary>
  /// <value>The current version of a given aggregate root.</value>
  /// <remarks>
  /// Used for optimistic concurrency. The domain never modifies this value; it is only updated by the persistence layer when the aggregate root is saved.
  /// The version is incremented each time the aggregate root is persisted, eliminating the potential of a stale copy overwriting a newer one.
  /// </remarks>
  public long Version { get; }

  /// <summary>
  /// Initializes the <see cref="AggregateRoot{TId}"/> with a unique id and version.
  /// </summary>
  /// <param name="id">The id of the aggregate root.</param>
  /// <param name="version">The initial version (<c>0</c>), or the stored version of the aggregate root.</param>
  /// <exception cref="ArgumentOutOfRangeException">
  /// Thrown when <paramref name="version"/> is negative.
  /// </exception>
  protected AggregateRoot(TId id, long version) : base(id)
  {
    // Validate that the version is not negative.
    ArgumentOutOfRangeException.ThrowIfNegative(version);
    Version = version;
  }
}
