using System.Collections.ObjectModel;

namespace Kindling.Domain.Exceptions;

/// <summary>
/// The exception thrown when data given to an entity or value object breaks a validation rule.
/// </summary>
/// <remarks>
/// <para>
/// Errors are grouped by field name, so every problem with the data can be reported at once instead of the caller
/// fixing one, resubmitting, and finding the next.
/// </para>
/// <para>
/// Use the name of the property that failed as the field name, preferably through <see langword="nameof"/>, so
/// upper layers can match each error to the input it came from. The exception only carries the errors; how they
/// are shown to the user is decided by the upper layers.
/// </para>
/// <para>
/// The class is sealed because upper layers depend on its exact shape, and no other validation failure needs to
/// extend it.
/// </para>
/// </remarks>
/// <example>
/// <code language="csharp">
/// if (string.IsNullOrWhiteSpace(title))
/// {
///   throw new DomainValidationException(nameof(Title), "A snippet title is required.");
/// }
/// </code>
/// </example>
/// <seealso cref="DomainException"/>
public sealed class DomainValidationException : DomainException
{
  /// <summary>
  /// The message that every instance reports through <see cref="Exception.Message"/>.
  /// </summary>
  /// <remarks>
  /// The constructors do not accept a custom message, because the detail callers need is in <see cref="Errors"/>.
  /// </remarks>
  private const string DefaultMessage = "One or more validation errors occurred.";

  /// <summary>
  /// The validation errors, grouped by the name of the field they belong to.
  /// </summary>
  /// <value>A read-only map from each field name to one or more error messages. It is never empty.</value>
  /// <remarks>
  /// <para>
  /// Field names are compared ordinally, so they are case-sensitive and culture-insensitive.
  /// </para>
  /// <para>
  /// The exception holds its own copy of the errors and exposes it only through read-only types, so the errors
  /// cannot change after the exception is created, even if the caller later changes the collections it passed in.
  /// </para>
  /// </remarks>
  public IReadOnlyDictionary<string, IReadOnlyList<string>> Errors { get; }

  /// <summary>
  /// Initializes a new instance of the <see cref="DomainValidationException"/> class with a single error for one
  /// field.
  /// </summary>
  /// <param name="field">The name of the field that failed validation.</param>
  /// <param name="message">A description of the rule the field broke.</param>
  /// <exception cref="ArgumentNullException">
  /// Thrown when <paramref name="field"/> or <paramref name="message"/> is <see langword="null"/>.
  /// </exception>
  /// <exception cref="ArgumentException">
  /// Thrown when <paramref name="field"/> or <paramref name="message"/> is empty or consists only of white-space
  /// characters.
  /// </exception>
  /// <remarks>
  /// A shortcut for the common case of a single broken rule, so the caller does not have to build a dictionary for
  /// one error. It delegates to
  /// <see cref="DomainValidationException(IReadOnlyDictionary{string, IReadOnlyList{string}})"/>, so the same
  /// checks apply.
  /// </remarks>
  public DomainValidationException(string field, string message) : this(new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal) { [field] = [message] }) { }

  /// <summary>
  /// Initializes a new instance of the <see cref="DomainValidationException"/> class with errors for one or more
  /// fields.
  /// </summary>
  /// <param name="errors">The errors to report, mapping each field name to the messages for that field.</param>
  /// <exception cref="ArgumentNullException">
  /// Thrown when <paramref name="errors"/>, a field name, a message list, or a message is <see langword="null"/>.
  /// </exception>
  /// <exception cref="ArgumentException">
  /// Thrown when <paramref name="errors"/> is empty, a field has no messages, or a field name or message is empty
  /// or consists only of white-space characters.
  /// </exception>
  /// <remarks>
  /// The errors are copied rather than stored by reference, so later changes to the caller's collections do not
  /// affect <see cref="Errors"/>.
  /// </remarks>
  public DomainValidationException(IReadOnlyDictionary<string, IReadOnlyList<string>> errors) : base(DefaultMessage)
  {
    Errors = ValidateAndCopy(errors);
  }

  /// <summary>
  /// Validates the given errors and returns a read-only copy of them.
  /// </summary>
  /// <param name="errors">The errors to validate and copy.</param>
  /// <returns>
  /// A read-only dictionary with the same fields and messages, backed by new collections that the caller cannot
  /// reach.
  /// </returns>
  /// <exception cref="ArgumentNullException">
  /// Thrown when <paramref name="errors"/>, a field name, a message list, or a message is <see langword="null"/>.
  /// </exception>
  /// <exception cref="ArgumentException">
  /// Thrown when <paramref name="errors"/> is empty, a field has no messages, or a field name or message is empty
  /// or consists only of white-space characters.
  /// </exception>
  /// <remarks>
  /// Copying each message list is enough to make the result immutable, because the strings inside are already
  /// immutable.
  /// </remarks>
  private static ReadOnlyDictionary<string, IReadOnlyList<string>> ValidateAndCopy(IReadOnlyDictionary<string, IReadOnlyList<string>> errors)
  {
    // Reject a missing or empty error set; the exception would have nothing to report.
    ArgumentNullException.ThrowIfNull(errors);
    if (errors.Count == 0)
    {
      throw new ArgumentException("At least one error is required.", nameof(errors));
    }

    // Field names are identifiers, so they are compared ordinally: case-sensitive and culture-insensitive.
    Dictionary<string, IReadOnlyList<string>> copy = new(errors.Count, StringComparer.Ordinal);
    foreach (KeyValuePair<string, IReadOnlyList<string>> entry in errors)
    {
      // Each field needs a name and at least one message, and every message needs text.
      ArgumentException.ThrowIfNullOrWhiteSpace(entry.Key, nameof(errors));
      ArgumentNullException.ThrowIfNull(entry.Value, nameof(errors));
      if (entry.Value.Count == 0)
      {
        throw new ArgumentException("Each field must have at least one error message.", nameof(errors));
      }

      foreach (string message in entry.Value)
      {
        ArgumentException.ThrowIfNullOrWhiteSpace(message, nameof(errors));
      }

      // ToArray snapshots the caller's list, and AsReadOnly blocks writes to the snapshot.
      copy.Add(entry.Key, Array.AsReadOnly(entry.Value.ToArray()));
    }

    // Wrap the copy so the dictionary itself cannot be modified either.
    return new ReadOnlyDictionary<string, IReadOnlyList<string>>(copy);
  }
}
