using MedicalServicePlatform.Modules.Us;

namespace MedicalServicePlatform.Helpers.Email
{
    public static class EmailTemplates
    {
        public static EmailMessage NewUserRegistered(User user)
        {
            return new EmailMessage
            {
                Subject = "New User Registered",
                Body = $"User: {user.UserName}, Email: {user.Email}, Role: {user.Role}"
            };
        }
    }
}