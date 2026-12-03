using System;
using System.Collections.Generic;
using FitnessApp.Models;

namespace FitnessApp.Services
{
    public class FitnessClub
    {
        private List<Member> members = new List<Member>();

        public List<Member> Members
        {
            get
            {
                return members;
            }
            set
            {
                if(value == null)
                {
                    throw new ArgumentException("Този член не съществува!");
                }
            }
        }

        public void Add(Member m)
        {
            if (m == null)
            {
                throw new ArgumentException("Не е избран член за добавяне.");
            }
            foreach (Member member in members)
            {
                if (member.Id == m.Id)
                {
                    throw new ArgumentException("Вече съществува член с този номер (ID)!");
                }
            }

            members.Add(m);
        }

        public bool RemoveById(int id)
        {
            for (int i = 0; i < members.Count; i++)
            {
                if (members[i].Id == id)
                {
                    members.RemoveAt(i);
                    return true;
                }
            }
            return false;
        }

        public List<Member> FindByName(string query)
        {
            List<Member> result = new List<Member>();
            string search = query.Trim().ToUpper();

            foreach (Member m in members)
            {
                if (m.FullName.ToUpper().Contains(search))
                {

                    result.Add(m);
                }
            }

            return result;
        }

        public decimal TotalMonthlyIncome()
        {
            decimal total = 0m;

            foreach (Member m in members)
            {
                total += m.MonthlyFee();
            }

            return total;
        }
    }
}
