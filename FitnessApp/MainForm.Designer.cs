
using System.Drawing;
using System.Windows.Forms;

namespace FitnessApp
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        private Label lblTitle;
        private Label lblId;
        private Label lblName;
        private Label lblAge;
        private Label lblType;
        private Label lblSchool;
        private Label lblSearch;
        private Label lblStatus;
        private Label lblCount;

        private TextBox txtId;
        private TextBox txtName;
        private TextBox txtAge;
        private TextBox txtSchool;
        private TextBox txtSearch;

        private ComboBox cmbType;
        private CheckBox chkLocker;

        private Button btnAdd;
        private Button btnDelete;
        private Button btnTotal;

        private DataGridView dgvMembers;

        private DataGridViewTextBoxColumn colId;
        private DataGridViewTextBoxColumn colName;
        private DataGridViewTextBoxColumn colAge;
        private DataGridViewTextBoxColumn colType;
        private DataGridViewTextBoxColumn colFee;
        private DataGridViewTextBoxColumn colInfo;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblTitle = new Label();
            lblId = new Label();
            lblName = new Label();
            lblAge = new Label();
            lblType = new Label();
            lblSchool = new Label();
            lblSearch = new Label();
            lblStatus = new Label();
            lblCount = new Label();
            txtId = new TextBox();
            txtName = new TextBox();
            txtAge = new TextBox();
            txtSchool = new TextBox();
            txtSearch = new TextBox();
            cmbType = new ComboBox();
            chkLocker = new CheckBox();
            btnAdd = new Button();
            btnDelete = new Button();
            btnTotal = new Button();
            dgvMembers = new DataGridView();
            colId = new DataGridViewTextBoxColumn();
            colName = new DataGridViewTextBoxColumn();
            colAge = new DataGridViewTextBoxColumn();
            colType = new DataGridViewTextBoxColumn();
            colFee = new DataGridViewTextBoxColumn();
            colInfo = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dgvMembers).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.Location = new Point(20, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(324, 30);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Фитнес клуб - членски карти";
            // 
            // lblId
            // 
            lblId.AutoSize = true;
            lblId.Location = new Point(20, 75);
            lblId.Name = "lblId";
            lblId.Size = new Size(21, 15);
            lblId.TabIndex = 1;
            lblId.Text = "ID:";
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Location = new Point(20, 135);
            lblName.Name = "lblName";
            lblName.Size = new Size(98, 15);
            lblName.TabIndex = 3;
            lblName.Text = "Име и фамилия:";
            // 
            // lblAge
            // 
            lblAge.AutoSize = true;
            lblAge.Location = new Point(20, 195);
            lblAge.Name = "lblAge";
            lblAge.Size = new Size(53, 15);
            lblAge.TabIndex = 5;
            lblAge.Text = "Възраст:";
            // 
            // lblType
            // 
            lblType.AutoSize = true;
            lblType.Location = new Point(20, 255);
            lblType.Name = "lblType";
            lblType.Size = new Size(63, 15);
            lblType.TabIndex = 7;
            lblType.Text = "Тип карта:";
            // 
            // lblSchool
            // 
            lblSchool.AutoSize = true;
            lblSchool.Location = new Point(20, 315);
            lblSchool.Name = "lblSchool";
            lblSchool.Size = new Size(62, 15);
            lblSchool.TabIndex = 9;
            lblSchool.Text = "Училище:";
            // 
            // lblSearch
            // 
            lblSearch.AutoSize = true;
            lblSearch.Location = new Point(320, 75);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(97, 15);
            lblSearch.TabIndex = 14;
            lblSearch.Text = "Търсене по име:";
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(20, 530);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(45, 15);
            lblStatus.TabIndex = 19;
            lblStatus.Text = "Готово";
            // 
            // lblCount
            // 
            lblCount.AutoSize = true;
            lblCount.Location = new Point(500, 470);
            lblCount.Name = "lblCount";
            lblCount.Size = new Size(72, 15);
            lblCount.TabIndex = 18;
            lblCount.Text = "Показани: 0";
            // 
            // txtId
            // 
            txtId.Location = new Point(20, 95);
            txtId.Name = "txtId";
            txtId.Size = new Size(260, 23);
            txtId.TabIndex = 2;
            // 
            // txtName
            // 
            txtName.Location = new Point(20, 155);
            txtName.Name = "txtName";
            txtName.Size = new Size(260, 23);
            txtName.TabIndex = 4;
            // 
            // txtAge
            // 
            txtAge.Location = new Point(20, 215);
            txtAge.Name = "txtAge";
            txtAge.Size = new Size(260, 23);
            txtAge.TabIndex = 6;
            // 
            // txtSchool
            // 
            txtSchool.Location = new Point(20, 335);
            txtSchool.Name = "txtSchool";
            txtSchool.Size = new Size(260, 23);
            txtSchool.TabIndex = 10;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(320, 95);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(350, 23);
            txtSearch.TabIndex = 15;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // cmbType
            // 
            cmbType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbType.Location = new Point(20, 275);
            cmbType.Name = "cmbType";
            cmbType.Size = new Size(260, 23);
            cmbType.TabIndex = 8;
            cmbType.SelectedIndexChanged += cmbType_SelectedIndexChanged;
            // 
            // chkLocker
            // 
            chkLocker.AutoSize = true;
            chkLocker.Location = new Point(20, 340);
            chkLocker.Name = "chkLocker";
            chkLocker.Size = new Size(110, 19);
            chkLocker.TabIndex = 11;
            chkLocker.Text = "Лично шкафче";
            chkLocker.Visible = false;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.DarkSeaGreen;
            btnAdd.Location = new Point(20, 390);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(125, 35);
            btnAdd.TabIndex = 12;
            btnAdd.Text = "Добави";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.IndianRed;
            btnDelete.Location = new Point(155, 390);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(125, 35);
            btnDelete.TabIndex = 13;
            btnDelete.Text = "Изтрий избран";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnTotal
            // 
            btnTotal.Location = new Point(320, 460);
            btnTotal.Name = "btnTotal";
            btnTotal.Size = new Size(150, 35);
            btnTotal.TabIndex = 17;
            btnTotal.Text = "Общ приход";
            btnTotal.UseVisualStyleBackColor = true;
            btnTotal.Click += btnTotal_Click;
            // 
            // dgvMembers
            // 
            dgvMembers.AllowUserToAddRows = false;
            dgvMembers.AllowUserToDeleteRows = false;
            dgvMembers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMembers.Columns.AddRange(new DataGridViewColumn[] { colId, colName, colAge, colType, colFee, colInfo });
            dgvMembers.Location = new Point(320, 140);
            dgvMembers.MultiSelect = false;
            dgvMembers.Name = "dgvMembers";
            dgvMembers.ReadOnly = true;
            dgvMembers.RowHeadersVisible = false;
            dgvMembers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMembers.Size = new Size(680, 300);
            dgvMembers.TabIndex = 16;
            dgvMembers.CellClick += dgvMembers_CellClick;
            // 
            // colId
            // 
            colId.FillWeight = 40F;
            colId.HeaderText = "ID";
            colId.Name = "colId";
            colId.ReadOnly = true;
            // 
            // colName
            // 
            colName.FillWeight = 120F;
            colName.HeaderText = "Име";
            colName.Name = "colName";
            colName.ReadOnly = true;
            // 
            // colAge
            // 
            colAge.FillWeight = 65F;
            colAge.HeaderText = "Възраст";
            colAge.Name = "colAge";
            colAge.ReadOnly = true;
            // 
            // colType
            // 
            colType.FillWeight = 85F;
            colType.HeaderText = "Тип карта";
            colType.Name = "colType";
            colType.ReadOnly = true;
            // 
            // colFee
            // 
            colFee.FillWeight = 75F;
            colFee.HeaderText = "Такса";
            colFee.Name = "colFee";
            colFee.ReadOnly = true;
            // 
            // colInfo
            // 
            colInfo.FillWeight = 160F;
            colInfo.HeaderText = "Информация";
            colInfo.Name = "colInfo";
            colInfo.ReadOnly = true;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(1030, 575);
            Controls.Add(lblTitle);
            Controls.Add(lblId);
            Controls.Add(txtId);
            Controls.Add(lblName);
            Controls.Add(txtName);
            Controls.Add(lblAge);
            Controls.Add(txtAge);
            Controls.Add(lblType);
            Controls.Add(cmbType);
            Controls.Add(lblSchool);
            Controls.Add(txtSchool);
            Controls.Add(chkLocker);
            Controls.Add(btnAdd);
            Controls.Add(btnDelete);
            Controls.Add(lblSearch);
            Controls.Add(txtSearch);
            Controls.Add(dgvMembers);
            Controls.Add(btnTotal);
            Controls.Add(lblCount);
            Controls.Add(lblStatus);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Фитнес клуб";
            Load += MainForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvMembers).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
