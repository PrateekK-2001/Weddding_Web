using MimeKit;
using MailKit.Net.Smtp;
using MailKit.Security;

namespace WeddingMarketPlace.Services
{
    public class EmailService
    {
        private readonly string _smtpHost;
        private readonly int _smtpPort;
        private readonly string _smtpUser;
        private readonly string _smtpPass;
        private readonly string _fromEmail;
        private readonly string _fromName;

        public EmailService(IConfiguration config)
        {
            _smtpHost = config["Email:SmtpHost"]!;
            _smtpPort = int.Parse(config["Email:SmtpPort"]!);
            _smtpUser = config["Email:SmtpUser"]!;
            _smtpPass = config["Email:SmtpPass"]!;
            _fromEmail = config["Email:FromEmail"]!;
            _fromName = config["Email:FromName"]!;
        }

        // =============================================
        // CORE SEND METHOD (MailKit)
        // =============================================
        private async Task SendAsync(string toEmail,
            string toName, string subject, string htmlBody)
        {
            var message = new MimeMessage();
            message.From.Add(
                new MailboxAddress(_fromName, _fromEmail));
            message.To.Add(
                new MailboxAddress(toName, toEmail));
            message.Subject = subject;
            message.Body = new BodyBuilder
            {
                HtmlBody = htmlBody
            }.ToMessageBody();

            using var client = new SmtpClient();

            await client.ConnectAsync(
                _smtpHost, _smtpPort,
                SecureSocketOptions.StartTls);

            await client.AuthenticateAsync(
                _smtpUser, _smtpPass);

            await client.SendAsync(message);
            await client.DisconnectAsync(true);

            Console.WriteLine(
                $"✅ Email sent to {toEmail}");
        }

        // =============================================
        // HTML TEMPLATES
        // =============================================
        private string Header(string title, string subtitle)
        {
            return $@"
            <div style='background:linear-gradient(135deg,#1565C0,#1976D2);
                padding:40px 30px;text-align:center'>
                <h1 style='color:white;margin:0;font-size:28px;
                    font-family:Arial'>💒 WedMarketPlace</h1>
                <p style='color:rgba(255,255,255,0.85);margin:8px 0 0;
                    font-size:15px;font-family:Arial'>
                    India's Favourite Wedding Planning Platform</p>
            </div>
            <div style='background:#1565C0;padding:16px 30px;text-align:center'>
                <h2 style='color:white;margin:0;font-size:20px;
                    font-family:Arial'>{title}</h2>
                <p style='color:rgba(255,255,255,0.8);margin:4px 0 0;
                    font-size:13px;font-family:Arial'>{subtitle}</p>
            </div>";
        }

        private string Footer()
        {
            return $@"
            <div style='background:#f0f4f8;padding:24px 30px;
                text-align:center;border-top:1px solid #e0e0e0'>
                <p style='color:#666;font-size:12px;margin:0;
                    font-family:Arial'>
                    You are receiving this email because you are
                    registered on WedMarketPlace.</p>
                <p style='color:#666;font-size:12px;margin:8px 0 0;
                    font-family:Arial'>
                    &copy; {DateTime.Now.Year} WedMarketPlace
                    — India's Favourite Wedding Platform</p>
            </div>";
        }

        private string Button(string url, string text,
            string color = "#1976D2")
        {
            return $@"
            <div style='text-align:center;margin:24px 0'>
                <a href='{url}' style='background:{color};color:white;
                    padding:14px 32px;text-decoration:none;
                    border-radius:8px;font-size:15px;font-weight:bold;
                    font-family:Arial;display:inline-block'>{text}</a>
            </div>";
        }

        private string Wrap(string header, string content)
        {
            return $@"
            <div style='margin:0;padding:0;background:#f5f7fa'>
            <div style='max-width:600px;margin:0 auto;
                background:white;border-radius:12px;overflow:hidden'>
                {header}
                <div style='padding:32px 30px;background:white'>
                    {content}
                </div>
                {Footer()}
            </div></div>";
        }

        // =============================================
        // 1. FAMILY WELCOME EMAIL
        // =============================================
        public async Task SendFamilyWelcomeAsync(
            string toEmail, string name)
        {
            var content = $@"
                <p style='font-size:16px;color:#333;
                    font-family:Arial;margin:0 0 8px'>
                    Hello <strong>{name}</strong>,</p>
                <p style='font-size:15px;color:#555;
                    font-family:Arial;line-height:1.7;margin:0 0 20px'>
                    Welcome aboard! Your account has been created
                    successfully. We are excited to help you plan
                    your perfect wedding.</p>
                <div style='background:#E3F2FD;border-radius:10px;
                    padding:20px;margin:20px 0'>
                    <p style='font-weight:bold;color:#1565C0;
                        margin:0 0 12px;font-family:Arial;font-size:15px'>
                        What you can do now:</p>
                    <p style='font-family:Arial;font-size:14px;
                        color:#333;margin:0;line-height:1.8'>
                        ✅ Browse 500+ verified vendors<br>
                        ✅ Send inquiries directly to vendors<br>
                        ✅ Save your favourite vendors<br>
                        ✅ Read and write reviews<br>
                        ✅ Chat directly via WhatsApp</p>
                </div>
                {Button("https://yourwebsite.com/Vendor/List",
                    "Start Finding Vendors →")}";

            var body = Wrap(
                Header("Welcome to WedMarketPlace! 🎊",
                    "Your wedding planning journey starts here"),
                content);

            await SendAsync(toEmail, name,
                $"Welcome to WedMarketPlace, {name}! 🎊", body);
        }

        // =============================================
        // 2. VENDOR REGISTRATION EMAIL
        // =============================================
        public async Task SendVendorRegistrationAsync(
            string toEmail, string businessName,
            string city, string category)
        {
            var content = $@"
                <p style='font-size:16px;color:#333;
                    font-family:Arial;margin:0 0 8px'>
                    Hello <strong>{businessName}</strong>,</p>
                <p style='font-size:15px;color:#555;
                    font-family:Arial;line-height:1.7;margin:0 0 20px'>
                    Thank you for registering on WedMarketPlace!
                    Our team will review your profile within
                    <strong>24-48 hours</strong>.</p>
                <div style='background:#f9f9f9;border-radius:10px;
                    padding:20px;margin:20px 0;border:1px solid #e0e0e0'>
                    <p style='font-weight:bold;color:#333;margin:0 0 12px;
                        font-family:Arial;font-size:14px'>
                        Your submission details:</p>
                    <p style='font-family:Arial;font-size:14px;color:#333;
                        margin:0;line-height:1.8'>
                        Business: <strong>{businessName}</strong><br>
                        Category: <strong>{category}</strong><br>
                        City: <strong>{city}</strong><br>
                        Status: <span style='background:#FFF8E1;color:#F57F17;
                            padding:2px 10px;border-radius:12px;font-size:12px;
                            font-weight:bold'>Under Review</span></p>
                </div>
                <div style='background:#E8F5E9;border-radius:10px;
                    padding:20px;margin:20px 0'>
                    <p style='font-weight:bold;color:#2E7D32;margin:0 0 12px;
                        font-family:Arial;font-size:15px'>
                        What happens next:</p>
                    <p style='margin:0;font-size:14px;font-family:Arial;
                        color:#333;line-height:1.8'>
                        1. Our team reviews your profile (24-48 hours)<br>
                        2. You receive approval email<br>
                        3. Your profile goes live!</p>
                </div>";

            var body = Wrap(
                Header("Registration Submitted! 📋",
                    "We have received your business profile"),
                content);

            await SendAsync(toEmail, businessName,
                $"Registration Received — {businessName}", body);
        }

        // =============================================
        // 3. VENDOR APPROVED EMAIL
        // =============================================
        public async Task SendVendorApprovedAsync(
            string toEmail, string businessName,
            int vendorId)
        {
            var content = $@"
                <p style='font-size:16px;color:#333;
                    font-family:Arial;margin:0 0 8px'>
                    Congratulations <strong>{businessName}</strong>!</p>
                <p style='font-size:15px;color:#555;
                    font-family:Arial;line-height:1.7;margin:0 0 20px'>
                    Your business profile has been
                    <strong style='color:#2E7D32'>approved</strong>
                    and is now LIVE on WedMarketPlace!</p>
                <div style='background:#E8F5E9;border-radius:10px;
                    padding:20px;margin:20px 0;border:1px solid #A5D6A7'>
                    <p style='font-weight:bold;color:#2E7D32;margin:0;
                        font-family:Arial;font-size:15px'>
                        ✅ Profile Status: APPROVED & LIVE</p>
                </div>
                {Button("https://yourwebsite.com/Account/VendorLogin",
                    "Login to Dashboard →")}";

            var body = Wrap(
                Header("Your Profile is LIVE! 🎉",
                    "Families can now find and contact you"),
                content);

            await SendAsync(toEmail, businessName,
                $"🎉 Your profile is LIVE! — {businessName}", body);
        }

        // =============================================
        // 4. NEW INQUIRY — to vendor
        // =============================================
        public async Task SendInquiryToVendorAsync(
            string vendorEmail, string businessName,
            string familyName, string familyPhone,
            string familyEmail, string message,
            DateTime? eventDate, int? guestCount)
        {
            var eventInfo = eventDate.HasValue
                ? eventDate.Value.ToString("dd MMM yyyy")
                : "Not specified";
            var guestInfo = guestCount.HasValue
                ? guestCount.Value.ToString()
                : "Not specified";

            var content = $@"
                <p style='font-size:16px;color:#333;
                    font-family:Arial;margin:0 0 8px'>
                    Hello <strong>{businessName}</strong>,</p>
                <p style='font-size:15px;color:#555;
                    font-family:Arial;line-height:1.7;margin:0 0 20px'>
                    Great news! A family sent you an inquiry.</p>
                <div style='background:#E3F2FD;border-radius:10px;
                    padding:20px;margin:20px 0;
                    border-left:4px solid #1976D2'>
                    <p style='font-weight:bold;color:#1565C0;
                        margin:0 0 14px;font-family:Arial;font-size:15px'>
                        Family Contact Details:</p>
                    <p style='font-family:Arial;font-size:14px;color:#333;
                        margin:0;line-height:1.9'>
                        Name: <strong>{familyName}</strong><br>
                        Phone: <strong>📞 {familyPhone}</strong><br>
                        Email: <strong>{familyEmail}</strong><br>
                        Event Date: 📅 {eventInfo}<br>
                        Guests: 👥 {guestInfo}</p>
                </div>
                <div style='background:#f9f9f9;border-radius:10px;
                    padding:20px;margin:20px 0;
                    border-left:4px solid #666'>
                    <p style='font-weight:bold;color:#333;margin:0 0 10px;
                        font-family:Arial;font-size:14px'>Their Message:</p>
                    <p style='font-size:15px;color:#444;font-family:Arial;
                        line-height:1.7;margin:0;font-style:italic'>
                        &ldquo;{message}&rdquo;</p>
                </div>
                <div style='background:#FFF8E1;border-radius:10px;
                    padding:16px;margin:20px 0;text-align:center'>
                    <p style='font-size:14px;color:#F57F17;font-family:Arial;
                        margin:0;font-weight:bold'>
                        ⚡ Respond within 2 hours for best results!</p>
                </div>
                {Button("https://yourwebsite.com/Account/VendorLogin",
                    "Login & Reply Now →")}";

            var body = Wrap(
                Header("New Inquiry Received! 📩",
                    "A family is interested in your services"),
                content);

            await SendAsync(vendorEmail, businessName,
                $"📩 New Inquiry from {familyName}", body);
        }

        // =============================================
        // 5. INQUIRY CONFIRMATION — to family
        // =============================================
        public async Task SendInquiryConfirmationAsync(
            string familyEmail, string familyName,
            string businessName, string vendorCity)
        {
            var content = $@"
                <p style='font-size:16px;color:#333;
                    font-family:Arial;margin:0 0 8px'>
                    Hello <strong>{familyName}</strong>,</p>
                <p style='font-size:15px;color:#555;
                    font-family:Arial;line-height:1.7;margin:0 0 20px'>
                    Your inquiry has been sent to
                    <strong>{businessName}</strong> in {vendorCity}.
                    They will respond to you shortly.</p>
                <div style='background:#E8F5E9;border-radius:10px;
                    padding:20px;margin:20px 0'>
                    <p style='font-weight:bold;color:#2E7D32;
                        margin:0 0 8px;font-family:Arial;font-size:15px'>
                        ✅ What happens now:</p>
                    <p style='font-size:14px;color:#555;font-family:Arial;
                        line-height:1.7;margin:0'>
                        The vendor will review your message and reply
                        within <strong>24 hours</strong>.</p>
                </div>
                {Button("https://yourwebsite.com/Dashboard",
                    "View My Dashboard →")}";

            var body = Wrap(
                Header("Inquiry Sent Successfully! ✅",
                    "The vendor has been notified"),
                content);

            await SendAsync(familyEmail, familyName,
                $"Inquiry sent to {businessName}!", body);
        }

        // =============================================
        // 6. VENDOR REPLY — to family
        // =============================================
        public async Task SendVendorReplyAsync(
            string familyEmail, string familyName,
            string businessName, string originalMessage,
            string vendorReply, string vendorPhone)
        {
            var content = $@"
                <p style='font-size:16px;color:#333;
                    font-family:Arial;margin:0 0 8px'>
                    Hello <strong>{familyName}</strong>,</p>
                <p style='font-size:15px;color:#555;
                    font-family:Arial;line-height:1.7;margin:0 0 20px'>
                    <strong>{businessName}</strong> has replied
                    to your inquiry:</p>
                <div style='background:#f9f9f9;border-radius:10px;
                    padding:20px;margin:20px 0;
                    border-left:4px solid #9E9E9E'>
                    <p style='font-weight:bold;color:#666;margin:0 0 8px;
                        font-family:Arial;font-size:13px'>
                        YOUR ORIGINAL MESSAGE:</p>
                    <p style='font-size:14px;color:#666;font-family:Arial;
                        line-height:1.7;margin:0;font-style:italic'>
                        &ldquo;{originalMessage}&rdquo;</p>
                </div>
                <div style='background:#E3F2FD;border-radius:10px;
                    padding:20px;margin:20px 0;
                    border-left:4px solid #1976D2'>
                    <p style='font-weight:bold;color:#1565C0;
                        margin:0 0 8px;font-family:Arial;font-size:13px'>
                        {businessName.ToUpper()}'S REPLY:</p>
                    <p style='font-size:15px;color:#333;font-family:Arial;
                        line-height:1.7;margin:0'>{vendorReply}</p>
                </div>
                <div style='background:#E8F5E9;border-radius:10px;
                    padding:16px;margin:20px 0;text-align:center'>
                    <p style='font-size:14px;color:#2E7D32;font-family:Arial;
                        margin:0 0 8px;font-weight:bold'>
                        Want to talk directly?</p>
                    <p style='font-size:15px;color:#1976D2;font-family:Arial;
                        margin:0;font-weight:bold'>
                        📞 Call/WhatsApp: {vendorPhone}</p>
                </div>
                {Button("https://yourwebsite.com/Dashboard/Inquiries",
                    "View All Inquiries →")}";

            var body = Wrap(
                Header($"{businessName} Replied! 💬",
                    "You have a new message from the vendor"),
                content);

            await SendAsync(familyEmail, familyName,
                $"💬 {businessName} replied to your inquiry!", body);
        }

        // =============================================
        // 7. NEW REVIEW — to vendor
        // =============================================
        public async Task SendReviewNotificationAsync(
            string vendorEmail, string businessName,
            string reviewerName, int rating,
            string reviewText)
        {
            var stars = string.Empty;
            for (int i = 1; i <= 5; i++)
                stars += i <= rating
                    ? "<span style='color:#FFC107'>★</span>"
                    : "<span style='color:#E0E0E0'>★</span>";

            var content = $@"
                <p style='font-size:16px;color:#333;
                    font-family:Arial;margin:0 0 8px'>
                    Hello <strong>{businessName}</strong>,</p>
                <p style='font-size:15px;color:#555;
                    font-family:Arial;line-height:1.7;margin:0 0 20px'>
                    You received a new review!</p>
                <div style='background:#FFFDE7;border-radius:10px;
                    padding:24px;margin:20px 0;border:1px solid #FFF176;
                    text-align:center'>
                    <p style='font-weight:bold;color:#333;margin:0 0 4px;
                        font-family:Arial;font-size:16px'>
                        {reviewerName}</p>
                    <div style='font-size:26px;margin:8px 0'>{stars}</div>
                    <p style='font-size:15px;color:#444;font-family:Arial;
                        line-height:1.7;margin:12px 0 0;font-style:italic'>
                        &ldquo;{reviewText}&rdquo;</p>
                </div>
                {Button("https://yourwebsite.com/Account/VendorLogin",
                    "Reply to Review →")}";

            var body = Wrap(
                Header($"New {rating}-Star Review! ⭐",
                    "A customer shared their experience"),
                content);

            await SendAsync(vendorEmail, businessName,
                $"⭐ New {rating}-star review!", body);
        }

        // =============================================
        // 8. PASSWORD RESET EMAIL
        // =============================================
        public async Task SendPasswordResetAsync(
            string toEmail, string name, string resetLink)
        {
            var content = $@"
                <p style='font-size:16px;color:#333;
                    font-family:Arial;margin:0 0 8px'>
                    Hello <strong>{name}</strong>,</p>
                <p style='font-size:15px;color:#555;
                    font-family:Arial;line-height:1.7;margin:0 0 20px'>
                    We received a request to reset your password.
                    Click the button below to create a new password.</p>
                <div style='background:#FFF8E1;border-radius:10px;
                    padding:16px;margin:20px 0;border:1px solid #FFF176'>
                    <p style='font-size:14px;color:#F57F17;font-family:Arial;
                        margin:0;font-weight:bold'>
                        ⚠️ This link expires in 24 hours.
                        If you did not request this, ignore this email.</p>
                </div>
                {Button(resetLink, "Reset My Password →", "#C62828")}
                <p style='font-size:13px;color:#888;font-family:Arial;
                    text-align:center;margin:16px 0 0'>
                    If the button doesn't work, copy and paste this link:<br>
                    <span style='color:#1976D2;word-break:break-all;
                        font-size:12px'>{resetLink}</span></p>
                <div style='background:#FFEBEE;border-radius:10px;
                    padding:16px;margin:20px 0'>
                    <p style='font-size:13px;color:#C62828;font-family:Arial;
                        margin:0'>
                        🔒 <strong>Security tip:</strong> Never share this
                        link with anyone. WedMarketPlace will never ask
                        for your password via email or phone.</p>
                </div>";

            var body = Wrap(
                Header("Reset Your Password 🔒",
                    "You requested a password reset"),
                content);

            await SendAsync(toEmail, name,
                "Reset Your Password — WedMarketPlace", body);
        }
    }
}