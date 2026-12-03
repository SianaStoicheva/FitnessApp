namespace FitnessApp.Models
{
    public class RegularMember : Member
    {
        public RegularMember(int id, string fullName, int age):base(id, fullName, age)
        {
        }

        public override string CardType()
        {
            return "Regular";
        }

        public override string Info()
        {
            return "Стандартна карта";
        }
    }
}
