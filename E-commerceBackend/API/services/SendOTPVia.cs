
// using Twilio;
// using Twilio.Rest.Api.V2010.Account;
// using Twilio.Types;

// namespace API.services
// {
//     public class SendOTPVia
//     {
//         public async Task<bool> SendOTPViaSMS(string phoneNumber, string otp)
//         {
//             try
//             {
//                 TwilioClient.Init(accountSid, authToken);

//                 var message = await MessageResource.CreateAsync(
//                     body: $"Your Vodafone Cash OTP is: {otp}",
//                     from: new PhoneNumber("+1234567890"), // Your Twilio number
//                     to: new PhoneNumber(phoneNumber)
//                 );

//                 return message.Status != MessageResource.StatusEnum.Failed;
//             }
//             catch (Exception ex)
//             {
//                 _logger.LogError($"Failed to send SMS: {ex.Message}");
//                 return false;
//             }
//         }
//     }
// }