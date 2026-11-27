namespace Kindling.Domain.Primitives;

/// <summary>
/// The base class for domain objects whose identity is their id rather than their state.
/// </summary>
/// <typeparam name="TId">A strongly typed id, such as <c>UserId</c> or <c>SnippetId</c>.</typeparam>
/// <remarks>
/// An entity is defined by its identity, which is represented by the <see cref="Id"/> property.
/// The equality of entities is based on their identity.
/// Two entities are considered equal if they have the same <see cref="Id"/> and are of the same type.
/// The equality operators and <see cref="GetHashCode"/> follow this principle and ensure that entities can be used effectively in collections and comparisons.
/// </remarks>
/// <seealso cref="AggregateRoot{TId}"/>
public abstract class Entity<TId> : IEquatable<Entity<TId>> where TId : notnull
{
  /// <summary>
  /// The entity's unique identifier, which does not change after the entity is created.
  /// </summary>
  /// <value>The entity's id.</value>
  public TId Id { get; }

  /// <summary>
  /// Initializes the entity with a unique id.
  /// </summary>
  /// <param name="id">The entity's id. It must not be the default value of <typeparamref name="TId"/>.</param>
  /// <exception cref="ArgumentException">
  /// Thrown when <paramref name="id"/> is the default value of <typeparamref name="TId"/>.
  /// </exception>
  protected Entity(TId id)
  {
    // reject the default value, so that the entity is always initialized with a valid id.
    if (EqualityComparer<TId>.Default.Equals(id, default)) // default(TId) skips a struct id's own constructor guard.
    {
      throw new ArgumentException("An entity id must not be the default value.", nameof(id));
    }

    Id = id;
  }

  /// <summary>
  /// Determines whether two entities are equal based on their type and id.
  /// </summary>
  /// <param name="left">The first entity, or <see langword="null"/>.</param>
  /// <param name="right">The second entity, or <see langword="null"/>.</param>
  /// <returns>
  /// <see langword="true"/> if both are <see langword="null"/> or both are the same entity, or <see langword="false"/> otherwise.
  /// </returns>
  public static bool operator ==(Entity<TId>? left, Entity<TId>? right)
  {
    // The 'is' operator checks for null without invoking any overridden equality operators so that the comparison is based solely on reference equality.
    // 'is null' is used instead of '== null' to avoid infinite recursion where '== null' would refer back to this operator overload, leading to a stack overflow.
    return left is null ? right is null : left.Equals(right);
  }

  /// <summary>
  /// Determines whether two entities differ in their runtime types or id.
  /// </summary>
  /// <param name="left">The first entity, or <see langword="null"/>.</param>
  /// <param name="right">The second entity, or <see langword="null"/>.</param>
  /// <returns>The negated result of <see cref="op_Equality"/>.</returns>
  public static bool operator !=(Entity<TId>? left, Entity<TId>? right)
  {
    return !(left == right);
  }

  /// <summary>
  /// Determines whether <paramref name="other"/> is considered equivalent to the current instance.
  /// </summary>
  /// <param name="other">The entity to compare with, or <see langword="null"/>.</param>
  /// <returns>
  /// <see langword="true"/> if <paramref name="other"/> is not null and has the same type and id as the current entity, and <see langword="false"/> otherwise.
  /// </returns>
  public bool Equals(Entity<TId>? other)
  {
    if (other is null)
    {
      return false;
    }

    if (ReferenceEquals(this, other))
    {
      return true;
    }

    // A type match is required to ensure that two entities of different types that share the same id are not considered equal.
    // This is important to maintain the integrity of the domain model and its invariants, as different entity types adhere to different business
    // rules and behaviours, even if they share the same id, as doing so nullifies the risk that they could be incorreclty used interchangeably.
    return GetType() == other.GetType() && EqualityComparer<TId>.Default.Equals(Id, other.Id);
  }

  /// <inheritdoc/>
  public override bool Equals(object? obj)
  {
    return obj is Entity<TId> other && Equals(other);
  }

  /// <inheritdoc/>
  public override int GetHashCode()
  {
    // Combines the same values Equals compares to ensure that two equal entities will always have the same hash code.
    return HashCode.Combine(GetType(), Id);
  }


}
