using MailKit.Net.Smtp;
using MimeKit;

namespace MDM.BVCR.Dto.EmailService
{
    public class EmailSender(EmailConfiguration emailConfig) : IEmailSender
    {
        public async Task SendEmailAsync(Message message)
        {
            var mailMessage = CreateEmailMessage(message);

            await SendAsync(mailMessage);
        }

        private MimeMessage CreateEmailMessage(Message message)
        {
            var emailMessage = new MimeMessage();
            emailMessage.From.Add(new MailboxAddress(emailConfig.From, emailConfig.From));
            emailMessage.To.AddRange(message.To);
            emailMessage.Subject = message.Subject;
            var baseUrl = emailConfig.BaseUrl;
            var bodyBuilder = new BodyBuilder { HtmlBody = $"<h2 style='color:red;'>{baseUrl + message.Content}</h2>" };

            emailMessage.Body = bodyBuilder.ToMessageBody();
            return emailMessage;
        }

        private async Task SendAsync(MimeMessage mailMessage)
        {
            using var client = new SmtpClient();
            try
            {
                await client.ConnectAsync(emailConfig.SmtpServer, emailConfig.Port, true);

                client.AuthenticationMechanisms.Remove("XOAUTH2");
                await client.AuthenticateAsync(emailConfig.UserName, emailConfig.SmtpPassword);

                await client.SendAsync(mailMessage);
            }
            finally
            {
                await client.DisconnectAsync(true);
                client.Dispose();
            }
        }

        //public async Task SendEmailOrderSupplier(MessageOrderSupplier messageOrderSupplier)
        //{
        //    var mailMessage = CreateEmailMessage(messageOrderSupplier);

        //    await SendAsync(mailMessage);
        //}

        //private MimeMessage CreateEmailMessage(MessageOrderSupplier messageOrderSupplier)
        //{
        //    var emailMessage = new MimeMessage();
        //    emailMessage.From.Add(new MailboxAddress(_emailConfig.From));
        //    emailMessage.To.AddRange(messageOrderSupplier.To);
        //    emailMessage.Subject = messageOrderSupplier.Subject;
        //    string baseUrl = _emailConfig.BaseUrl;
        //    var bodyBuilder = new BodyBuilder
        //    {
        //        HtmlBody =
        //    "Kính gửi: " + messageOrderSupplier.Content.supplier_name + "," + " <br>" + " <br>" +

        //     "Hệ thống CDM thông báo đơn hàng từ " + messageOrderSupplier.Content.hospital_name + "" + " <br>" +
        //     (messageOrderSupplier.Content.update_date == null ?
        //     "- Thời gian tạo đơn: " : "- Phiếu gọi hàng: ") +
        //     (messageOrderSupplier.Content.update_date == null ?
        //     messageOrderSupplier.Content.order_date.Value.ToString("G", CultureInfo.CreateSpecificCulture("nl-BE")) : messageOrderSupplier.Content.order_supplier_name) + "<br>" +
        //     "- Đơn vị: " + messageOrderSupplier.Content.department_name + "<br>" +
        //     (messageOrderSupplier.Content.update_date == null ?
        //     "- Người gửi: " : "- Thời gian cập nhật: ") +
        //     (messageOrderSupplier.Content.update_date == null ?
        //     messageOrderSupplier.Content.stafforder_name : messageOrderSupplier.Content.update_date.Value.ToString("G", CultureInfo.CreateSpecificCulture("nl-BE"))) + "<br>" +
        //     "- Trạng thái: " + messageOrderSupplier.Content.status_name + "<br>" + "<br>" +

        //    "Tra cứu chi tiết đơn hàng và xác nhận tại: http://cdm.tekmedi.com/" + "<br>" +
        //    "- Chọn mục [Đăng nhập nhà cung cấp]" + "<br>" +
        //    "- Tài khoản: " + messageOrderSupplier.Content.supplier_username + "<br>" +
        //    "- Mật khẩu: ******" + "<br>" + "<br>" +

        //    "Để được hỗ trợ và giải đáp thắc mắc trong quá trình sử dụng, vui lòng liên hệ đơn vị gọi hàng hoặc truy cập: http://tekmedi.com" + "<br>" +
        //    "Trân trọng," + "<br>" + "<br>" +

        //    "___________________" + "<br>" + "<br>" +

        //    "Dear " + messageOrderSupplier.Content.supplier_name + "," + " <br>" + " <br>" +

        //     "CDM system notifies orders from " + messageOrderSupplier.Content.hospital_name + "" + " <br>" +
        //     (messageOrderSupplier.Content.update_date == null ?
        //     "- Order creation time: " : "- Order name: ") +
        //     (messageOrderSupplier.Content.update_date == null ?
        //     messageOrderSupplier.Content.order_date.Value.ToString("R", DateTimeFormatInfo.InvariantInfo) : messageOrderSupplier.Content.order_supplier_name) + "<br>" +
        //     "- Department: " + messageOrderSupplier.Content.department_name + "<br>" +
        //      (messageOrderSupplier.Content.update_date == null ?
        //     "- Sender: " : "- Update time: ") +
        //      (messageOrderSupplier.Content.update_date == null ?
        //     messageOrderSupplier.Content.stafforder_name : messageOrderSupplier.Content.update_date.Value.ToString("R", DateTimeFormatInfo.InvariantInfo)) + "<br>" +
        //     "- Order status: " + messageOrderSupplier.Content.status_name + "<br>" + "<br>" +

        //    "Look up order details and confirm at http://cdm.tekmedi.com/" + "<br>" +
        //    "- Select: [Đăng nhập nhà cung cấp]" + "<br>" +
        //    "- Username: " + messageOrderSupplier.Content.supplier_username + "<br>" +
        //    "- Password: ******" + "<br>" + "<br>" +

        //    "For support and answers to questions during use, please contact the ordering or access http://tekmedi.com" + "<br>" +
        //    "Thanks for your cooperation." + "<br>" +
        //    "Best Regards,"
        //    };

        //    emailMessage.Body = bodyBuilder.ToMessageBody();
        //    return emailMessage;
        //}
    }
}
