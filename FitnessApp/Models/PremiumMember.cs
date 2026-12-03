namespace FitnessApp.Models
{
    public class PremiumMember : Member
    {
        private bool hasLocker;

        public bool HasLocker
        {
            get
            {
                return hasLocker;
            }
            set
            {
                hasLocker = value;
            }
        }

        public PremiumMember(int id, string fullName, int age, bool hasLocker):base(id, fullName, age)
        {
            HasLocker = hasLocker;
        }

        public override decimal MonthlyFee()
        {
            return 65m;
        }

        public override string CardType()
        {
            return "Premium";
        }

        public override string Info()
        {
            if (HasLocker)
            {
                return "С лично шкафче";
            }
            else
            { 
                return "Без шкафче";
            }
        }
    }
}
