namespace Kindling.Domain.Exceptions;

/// <summary>
/// The base class for exceptions thrown by the domain layer.
/// </summary>
/// <remarks>
/// <para>
/// Each kind of domain failure has its own subclass, such as <see cref="DomainValidationException"/> for data that
/// breaks a validation rule. Upper layers can catch <see cref="DomainException"/> to handle every domain failure in
/// one place, or catch a subclass to handle one kind of failure on its own.
/// </para>
/// <para>
/// The class is abstract and its constructors are protected, so only a specific subclass can be created and thrown.
/// </para>
/// </remarks>
/// <seealso cref="DomainValidationException"/>
public abstract class DomainException : Exception
{
  /// <summary>
  /// Initializes a new instance of the <see cref="DomainException"/> class.
  /// </summary>
  protected DomainException() { }

  /// <summary>
  /// Initializes a new instance of the <see cref="DomainException"/> class with a specified error message.
  /// </summary>
  /// <param name="message">The message that describes the error.</param>
  protected DomainException(string message) : base(message) { }

  /// <summary>
  /// Initializes a new instance of the <see cref="DomainException"/> class with a specified error message and a
  /// reference to the exception that caused it.
  /// </summary>
  /// <param name="message">The message that describes the error.</param>
  /// <param name="innerException">The exception that is the cause of the current exception.</param>
  /// <remarks>
  /// Use this constructor to wrap a lower-level exception in a domain exception without losing its details or
  /// stack trace, which stay available through <see cref="Exception.InnerException"/>.
  /// </remarks>
  protected DomainException(string message, Exception innerException) : base(message, innerException) { }
}
