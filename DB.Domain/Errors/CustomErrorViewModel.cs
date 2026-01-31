namespace DB.Domain.Errors
{
    public class CustomErrorViewModel
    {
        public List<string> ErrorMessage { get; set; } = new List<string>();
        public Dictionary<string, List<ErrorMessage>> ErrorList { get; set; } = new Dictionary<string, List<ErrorMessage>>();
        public CustomErrorViewModel(CustomError error)
        {
            this.ErrorMessage = error.ErrorMessage;
            this.ErrorList = error.ErrorList;
        }
    }
}
