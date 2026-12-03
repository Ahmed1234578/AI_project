using GymManagement.Entities.Enums;

namespace GymManagement.Entities
{
    public class Member
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public DateOnly DateOfBirth { get; set; }
        public Gender Gender { get; set; }
        public int BuildingNumber { get; set; }
        public string Street { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;

        
        public string? PlanName { get; set; }
        public string? MembershipStatus { get; set; }
        public DateOnly? MembershipStartDate { get; set; }
        public DateOnly? MembershipEndDate { get; set; }
    }
}