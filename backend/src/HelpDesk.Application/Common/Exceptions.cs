namespace HelpDesk.Application.Common;

public class NotFoundException(string message) : Exception(message);

public class UnauthenticatedException(string message) : Exception(message);
