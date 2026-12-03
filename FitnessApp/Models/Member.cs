namespace FitnessApp.Models
{
    public class Member
    {
        private int id;
        private string fullName;
        private int age;

        public int Id
        {
            get
            {
                return id;
            }
            set
            {
                if (value < 0)
                {
                    throw new ArgumentException("Id не може да бъде отрицателно.");
                }
                id = value;
            }
        }

        public string FullName
        {
            get
            {
                return fullName;
            }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Full name не може да бъде празно.");
                }
                fullName = value;
            }
        }

        public int Age
        {
            get
            {
                return age;
            }
            set
            {
                if (value < 0)
                {
                    throw new ArgumentException("Age не може да бъде отрицателно.");
                }
                age = value;
            }
        }

        public Member(int id, string fullName, int age)
        {
            Id = id;
            FullName = fullName;
            Age = age;
        }

        public virtual decimal MonthlyFee()
        {
            return 40m;
        }

        public virtual string CardType()
        {
            return "Regular";
        }

        public virtual string Info()
        {
            return "Стандартна членска карта";
        }

        public override string ToString()
        {
            return Id + " - " + FullName + " (" + CardType() + ")";
        }
    }
}
