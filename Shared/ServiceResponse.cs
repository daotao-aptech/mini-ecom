namespace mini_ecom.Shared
{
    /// <summary>
    /// Represents a standardized response from a service operation.
    /// </summary>
    /// <typeparam name="T">The type of data returned by the service operation.</typeparam>
    public class ServiceResponse<T>
    {
        /// <summary>
        /// Gets or sets the data returned by the service operation.
        /// </summary>
        public T? Data { get; set; }
        /// <summary>
        /// Gets or sets a value indicating whether the service operation was successful.
        /// </summary>
        public bool Success { get; set; } = true;
        /// <summary>
        /// Gets or sets a message providing additional information about the service operation.
        /// </summary>
        public string Message { get; set; } = string.Empty;
    }
}