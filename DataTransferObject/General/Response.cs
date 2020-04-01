
namespace DataTransferObject.General
{
    public class Response
    {
        public int Code { get; set; }
        public string Name { get; set; }
        public int Status { get; set; }
        public string Message { get; set; }
        public dynamic Data { get; set; }

        public Response()
        {
            Name = string.Empty;
            Message = string.Empty;
        }
    }
}