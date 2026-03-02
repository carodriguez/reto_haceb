namespace gestion.demanda.haceb.domain.Common
{
    /// <summary>
    /// Clase base para resultados de operación que encapsula el estado y un mensaje.
    /// </summary>
    public abstract class ResultBase
    {
        /// <summary>
        /// Indica si la operación fue exitosa.
        /// </summary>
        public bool IsSuccess { get; }

        /// <summary>
        /// Indica si la operación produjo una advertencia (no es un error crítico).
        /// </summary>
        public bool IsWarning { get; }

        /// <summary>
        /// Indica si la operación produjo un error.
        /// </summary>
        public bool IsError { get; }

        /// <summary>
        /// Indica si el resultado es informativo (ni éxito ni error).
        /// </summary>
        public bool IsInfo { get; }

        /// <summary>
        /// Diccionario de metadatos arbitrarios asociados al resultado.
        /// </summary>
        public Dictionary<string, object> Metadatos { get; } = new();

        /// <summary>
        /// Mensaje descriptivo del resultado (puede contener detalles, motivo o contexto).
        /// </summary>
        public string Message { get; }

        /// <summary>
        /// Constructor protegido para inicializar un resultado base.
        /// </summary>
        /// <param name="isSuccess">True si es éxito.</param>
        /// <param name="isWarning">True si es advertencia.</param>
        /// <param name="isError">True si es error.</param>
        /// <param name="isInfo">True si es informativo.</param>
        /// <param name="message">Mensaje descriptivo del resultado.</param>
        protected ResultBase(bool isSuccess, bool isWarning, bool isError, bool isInfo, string message)
        {
            IsSuccess = isSuccess;
            IsWarning = isWarning;
            IsError = isError;
            IsInfo = isInfo;
            Message = message;
        }
    }

    /// <summary>
    /// Resultado tipado que puede contener un valor de tipo <typeparamref name="T"/>.
    /// Provee fábricas estáticas para los distintos estados (Success, Warning, Error, Info).
    /// </summary>
    /// <typeparam name="T">Tipo del valor retornado por la operación.</typeparam>
    public class Result<T> : ResultBase
    {
        /// <summary>
        /// Valor devuelto por la operación. Será null cuando el resultado no incluya valor.
        /// </summary>
        public T? Value { get; }

        /// <summary>
        /// Constructor protegido usado por las fábricas estáticas.
        /// </summary>
        protected Result(T value, bool isSuccess, bool isWarning, bool isError, bool isInfo, string message)
            : base(isSuccess, isWarning, isError, isInfo, message)
        {
            Value = value;
        }

        /// <summary>
        /// Crea un resultado exitoso con valor y mensaje.
        /// </summary>
        public static Result<T> Success(T value, string message) => new(value, true, false, false, false, message);

        /// <summary>
        /// Crea un resultado de advertencia sin valor.
        /// </summary>
        public static Result<T> Warning(string message) => new(default!, false, true, false, false, message);

        /// <summary>
        /// Crea un resultado de advertencia con valor.
        /// </summary>
        public static Result<T> Warning(T value, string message) => new(value, false, true, false, false, message);

        /// <summary>
        /// Crea un resultado de error sin valor.
        /// </summary>
        public static Result<T> Error(string message) => new(default!, false, false, true, false, message);

        /// <summary>
        /// Crea un resultado informativo sin valor.
        /// </summary>
        public static Result<T> Info(string message) => new(default!, false, false, false, true, message);

        /// <summary>
        /// Crea un resultado informativo con valor.
        /// </summary>
        public static Result<T> Info(T value, string message) => new(value, false, false, false, true, message);

        /// <summary>
        /// Agrega o actualiza un metadato y devuelve el mismo resultado para encadenamiento.
        /// </summary>
        /// <param name="clave">Clave del metadato.</param>
        /// <param name="valor">Valor del metadato.</param>
        /// <returns>El mismo <see cref="Result{T}"/> para permitir llamadas encadenadas.</returns>
        public Result<T> ConMetadatos(string clave, object valor)
        {
            Metadatos[clave] = valor;
            return this;
        }
    }

    /// <summary>
    /// Resultado no tipado útil para operaciones que solo devuelven estado y mensaje.
    /// </summary>
    public class Result : ResultBase
    {
        /// <summary>
        /// Constructor protegido usado por las fábricas estáticas.
        /// </summary>
        protected Result(bool isSuccess, bool isWarning, bool isError, bool isInfo, string message)
            : base(isSuccess, isWarning, isError, isInfo, message)
        {
        }

        /// <summary>
        /// Crea un resultado exitoso.
        /// </summary>
        public static Result Success(string message) => new(true, false, false, false, message);

        /// <summary>
        /// Crea un resultado de advertencia.
        /// </summary>
        public static Result Warning(string message) => new(false, true, false, false, message);

        /// <summary>
        /// Crea un resultado de error.
        /// </summary>
        public static Result Error(string message) => new(false, false, true, false, message);

        /// <summary>
        /// Crea un resultado informativo.
        /// </summary>
        public static Result Info(string message) => new(false, false, false, true, message);
    }
}