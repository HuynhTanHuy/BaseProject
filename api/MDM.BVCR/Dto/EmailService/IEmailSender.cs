namespace MDM.BVCR.Dto.EmailService
{
    public interface IEmailSender
    {
        Task SendEmailAsync(Message message);
        //public Task SendEmailOrderSupplier(MessageOrderSupplier messageOrderSupplier);
    }
}
