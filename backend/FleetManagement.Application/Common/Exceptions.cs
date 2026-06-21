namespace FleetManagement.Application.Common;

/// <summary>Thrown when a requested entity does not exist. Maps to HTTP 404.</summary>
public class NotFoundException : Exception
{
    public NotFoundException(string message) : base(message) { }
}

/// <summary>Thrown when a request conflicts with current state (e.g. duplicate VIN). Maps to HTTP 409.</summary>
public class ConflictException : Exception
{
    public ConflictException(string message) : base(message) { }
}

/// <summary>Thrown for failed authentication. Maps to HTTP 401.</summary>
public class AuthenticationException : Exception
{
    public AuthenticationException(string message) : base(message) { }
}
