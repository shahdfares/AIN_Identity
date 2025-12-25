using AIN.Core.Entities.Enums;
//using AIN.Core.Entities.Identity;
using System.ComponentModel.DataAnnotations.Schema;

namespace AIN.Core.Entities.Communities
{
    public class CommunityInvitation : BaseEntity<Guid>
    {
        public Guid CommunityId { get; set; }
        public virtual required Community Community { get; set; }

         public required string SenderId { get; set; } 
        // public virtual required ApplicationUser Sender { get; set; }
        
         public string? ReceiverId { get; set; }
        // public virtual ApplicationUser Receiver { get; set; } = null!;

        public string? Email { get; set; }    // For Member Outside The Application

        public InvitationStatus Status { get; set; } = InvitationStatus.Pending;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? RespondedAt { get; set; } 
    }
}
