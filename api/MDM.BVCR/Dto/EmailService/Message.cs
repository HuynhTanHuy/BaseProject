using MimeKit;

namespace MDM.BVCR.Dto.EmailService
{
    public class Message
    {
        public List<MailboxAddress> To { get; set; }
        public string Subject { get; set; }
        public string Content { get; set; }

        public IFormFileCollection Attachments { get; set; }

        public Message(IEnumerable<string> to, string subject, string content, IFormFileCollection attachments)
        {
            To = [.. to.Select(x => new MailboxAddress(x, x))];
            Subject = subject;
            Content = content;
            Attachments = attachments;
        }

        public class ResponseExceptionViewModel
        {
            public string SupplierName { get; set; }
            public string SupplierUserName { get; set; }
            public string SupplierEmail { get; set; }
            public string Error { get; set; }
        }

        //public class MessageOrderSupplier
        //{
        //    public List<MailboxAddress> To { get; set; }
        //    public string Subject { get; set; }
        //    public OrderSupplierSendMailViewModel Content { get; set; }

        //    public IFormFileCollection Attachments { get; set; }
        //    public bool MailboxAddress { get; internal set; }

        //    public MessageOrderSupplier(IEnumerable<string> to, string subject, OrderSupplierSendMailViewModel content, IFormFileCollection attachments)
        //    {
        //        var listResponse = new List<ResponseExceptionViewModel>();
        //        To = new List<MailboxAddress>();
        //        try
        //        {
        //            To.AddRange(to.Select(x => new MailboxAddress(x)));
        //            Subject = subject;
        //            Content = content;
        //            Attachments = attachments;
        //        }
        //        catch
        //        {
        //            To = null;
        //        }
        //    }
        //}
    }
}
