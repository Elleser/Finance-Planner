namespace FinancePlanner.Api.Domain.Exceptions;

public class UserAlreadyExistsException(string message) : Exception(message);