namespace CarRentProject.Services
{
    public enum ServiceStatus
    {
        Success,
        NotFound,
        Invalid,
        Conflict,
        Unauthorized
    }

    /// <summary>Outcome of a service call, so services don't need to know about HTTP.</summary>
    public class ServiceResult
    {
        public ServiceStatus Status { get; init; }
        public string? Error { get; init; }

        public static ServiceResult Ok() => new() { Status = ServiceStatus.Success };
        public static ServiceResult NotFound() => new() { Status = ServiceStatus.NotFound };
        public static ServiceResult Invalid(string error) => new() { Status = ServiceStatus.Invalid, Error = error };
        public static ServiceResult Conflict(string error) => new() { Status = ServiceStatus.Conflict, Error = error };
    }

    public class ServiceResult<T> : ServiceResult
    {
        public T? Value { get; init; }

        public static ServiceResult<T> Ok(T value) => new() { Status = ServiceStatus.Success, Value = value };
        public static new ServiceResult<T> NotFound() => new() { Status = ServiceStatus.NotFound };
        public static new ServiceResult<T> Invalid(string error) => new() { Status = ServiceStatus.Invalid, Error = error };
        public static new ServiceResult<T> Conflict(string error) => new() { Status = ServiceStatus.Conflict, Error = error };
        public static ServiceResult<T> Unauthorized(string error) => new() { Status = ServiceStatus.Unauthorized, Error = error };
    }
}
