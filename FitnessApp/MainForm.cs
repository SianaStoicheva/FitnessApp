using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using FitnessApp.Models;
using FitnessApp.Services;

namespace FitnessApp
{
    public partial class MainForm : Form
    {
        private FitnessClub club = new FitnessClub();
        private int selectedMemberId = -1;

        public MainForm()
        {
            InitializeComponent();
        }
        private void MainForm_Load(object sender, EventArgs e)
        {
            cmbType.Items.Add("Student");
            cmbType.Items.Add("Regular");
            cmbType.Items.Add("Premium");
            cmbType.SelectedIndex = 0;

            ShowMembers(club.Members);
            lblStatus.Text = "Готово за добавяне на членове.";
        }

        private void cmbType_SelectedIndexChanged(object sender, EventArgs e)
        {
            bool isStudent = cmbType.Text == "Student";
            bool isPremium = cmbType.Text == "Premium";

            lblSchool.Visible = isStudent;
            txtSchool.Visible = isStudent;
            chkLocker.Visible = isPremium;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                int id;
                int age;

                if (!int.TryParse(txtId.Text.Trim(), out id) || id <= 0)
                {
                    MessageBox.Show("Въведете валиден положителен номер (ID)!", "Грешка",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string fullName = txtName.Text.Trim().ToUpper();
                if (fullName == "")
                {
                    MessageBox.Show("Моля, въведете име и фамилия!", "Грешка",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!int.TryParse(txtAge.Text.Trim(), out age) || age <= 0 || age > 90)
                {
                    MessageBox.Show("Въведете валидна възраст между 1 и 90!", "Грешка",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Member member;

                switch (cmbType.Text)
                {
                    case "Student":
                        string school = txtSchool.Text.Trim();
                        if (school == "")
                        {
                            MessageBox.Show("Моля, въведете училище!", "Грешка",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                        member = new StudentMember(id, fullName, age, school);
                        break;

                    case "Regular":
                        member = new RegularMember(id, fullName, age);
                        break;

                    case "Premium":
                        member = new PremiumMember(id, fullName, age, chkLocker.Checked);
                        break;

                    default:
                        MessageBox.Show("Изберете тип членска карта!", "Грешка",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                }

                club.Add(member);
                ShowMembers(club.FindByName(txtSearch.Text));
                lblStatus.Text = "Успешно добавен: " + fullName;
                ClearInputFields();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show("Грешка: " + ex.Message, "Грешка при добавяне",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Възникна грешка: " + ex.Message, "Грешка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (selectedMemberId == -1)
                {
                    MessageBox.Show("Изберете член от таблицата!", "Внимание",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                DialogResult answer = MessageBox.Show("Сигурни ли сте, че искате да изтриете избрания член?",
                    "Потвърждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (answer == DialogResult.Yes)
                {
                    bool deleted = club.RemoveById(selectedMemberId);

                    if (deleted)
                    {
                        ShowMembers(club.FindByName(txtSearch.Text));
                        lblStatus.Text = "Членът е изтрит успешно.";
                    }
                    else
                    {
                        MessageBox.Show("Членът не е намерен.", "Грешка",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Грешка при изтриване: " + ex.Message, "Грешка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnTotal_Click(object sender, EventArgs e)
        {
            try
            {
                decimal total = club.TotalMonthlyIncome();
                lblStatus.Text = "Общ месечен приход: " + total.ToString("F2") + " €";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Грешка при изчисление: " + ex.Message, "Грешка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            try
            {
                ShowMembers(club.FindByName(txtSearch.Text));
                lblStatus.Text = "Намерени членове: " + dgvMembers.Rows.Count;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Грешка при търсене: " + ex.Message, "Грешка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvMembers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < dgvMembers.Rows.Count)
            {
                selectedMemberId = Convert.ToInt32(dgvMembers.Rows[e.RowIndex].Cells["colId"].Value);
                lblStatus.Text = "Избран член с ID: " + selectedMemberId;
            }
        }

        private void ShowMembers(List<Member> members)
        {
            dgvMembers.Rows.Clear();

            foreach (Member m in members)
            {
                dgvMembers.Rows.Add(m.Id, m.FullName, m.Age,
                    m.CardType(), m.MonthlyFee().ToString("F2") + " €", m.Info());
            }

            dgvMembers.ClearSelection();
            selectedMemberId = -1;
            lblCount.Text = "Показани: " + dgvMembers.Rows.Count + "  |  Всички: " + club.Members.Count;
        }

        private void ClearInputFields()
        {
            txtId.Clear();
            txtName.Clear();
            txtAge.Clear();
            txtSchool.Clear();
            chkLocker.Checked = false;
            txtId.Focus();
        }
    }
}
