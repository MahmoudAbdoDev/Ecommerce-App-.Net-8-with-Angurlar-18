namespace Ecom.API.Helper
{
    public class APiExceptions : ResponseAPI
    {
        public APiExceptions(int statusCode, string? message = null,string details = null) : base(statusCode, message)
        {
            Details = details;
        }

        public string  Details { get; set; }
    }
}
