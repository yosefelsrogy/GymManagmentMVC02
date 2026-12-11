using GymManagmentMVC02.Models.Enums;

namespace GymManagmentMVC02.Models
{
    public class Human:BaseEntity
    {
        public string Name { get; set; } = default!;
        public string Email { get; set; } = default!; 
        public string? Phone { get; set; }
        public Address Address { get; set; } = default!;

        public DateOnly DOB { get; set; }
        public Gender Gender { get; set; }
    }
}
