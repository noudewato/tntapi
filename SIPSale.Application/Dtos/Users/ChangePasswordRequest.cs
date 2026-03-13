namespace SIPSale.Application.Dtos.Users;

public class ChangePasswordRequest
{
        public int UserId { get; set; }
        public string CurrentPassword { get; set; }
        public string NewPassword { get; set; }

    // public class ResetPasswordRequest
    // {
    //     public string Email { get; set; }
    // }
}