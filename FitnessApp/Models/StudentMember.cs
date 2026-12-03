namespace FitnessApp.Models
{
    public class StudentMember : Member
    {
        private string school;

        public string School
        {
            get
            {
                return school;
            }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Училището не може да бъде празно.");
                }
                school = value;
            }
        }

        public StudentMember(int id, string fullName, int age, string school):base(id, fullName, age)
        {
            School = school;
        }

        public override decimal MonthlyFee()
        {
            return 40m * 0.70m;
        }

        public override string CardType()
        {
            return "Student";
        }

        public override string Info()
        {
            return "Училище: " + School;
        }
    }
}
