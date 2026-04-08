namespace TaskFlowAPI.Domain.Exceptions;

public class InvalidTaskStateException(string message) : DomainException(message);