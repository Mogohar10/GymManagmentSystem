using GymManagmentSystem.Entities.Enums;

namespace GymManagmentSystem.Entities
{
    public class Trainer : GymUser
    {
        //CreatedAt : HireDate
        public Speciality Speciality { get; set; }
        public ICollection<Session> Sessions { get; set; }
    }
}
