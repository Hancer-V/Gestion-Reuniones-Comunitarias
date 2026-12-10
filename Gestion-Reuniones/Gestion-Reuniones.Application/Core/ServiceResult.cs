namespace Gestion_Reuniones.Application.Core
{
    public class ServiceResult<T>
    {
        public bool Success { get; set; } = true;
        public string Message { get; set; } = string.Empty;
        public T? Data { get; set; }

        public static ServiceResult<T> Ok(T data, string message = "Operación exitosa.") =>
            new() { Success = true, Message = message, Data = data };

        public static ServiceResult<T> Fail(string message) =>
            new() { Success = false, Message = message, Data = default };
    }
}