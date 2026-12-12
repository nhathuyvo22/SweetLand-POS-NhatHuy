namespace MiniSupermarket.WinForms
{
    partial class FormCategoryManagement
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            txtId = new TextBox();
            txtDescription = new TextBox();
            txtKeyword = new TextBox();
            dgvCategories = new DataGridView();
            btnLoad = new Button();
            btnAdd = new Button();
            btnSearch = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            txtCategoryName = new TextBox();
            button1 = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvCategories).BeginInit();
            SuspendLayout();
            // 
            // txtId
            // 
            txtId.Location = new Point(208, 23);
            txtId.Name = "txtId";
            txtId.Size = new Size(100, 23);
            txtId.TabIndex = 0;
            // 
            // txtDescription
            // 
            txtDescription.Location = new Point(208, 89);
            txtDescription.Name = "txtDescription";
            txtDescription.Size = new Size(100, 23);
            txtDescription.TabIndex = 1;
            // 
            // txtKeyword
            // 
            txtKeyword.Location = new Point(439, 89);
            txtKeyword.Name = "txtKeyword";
            txtKeyword.Size = new Size(100, 23);
            txtKeyword.TabIndex = 2;
            // 
            // dgvCategories
            // 
            dgvCategories.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCategories.Location = new Point(26, 191);
            dgvCategories.Name = "dgvCategories";
            dgvCategories.Size = new Size(681, 173);
            dgvCategories.TabIndex = 3;
            // 
            // btnLoad
            // 
            btnLoad.Location = new Point(101, 148);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(90, 23);
            btnLoad.TabIndex = 4;
            btnLoad.Text = "Load";
            btnLoad.UseVisualStyleBackColor = true;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(213, 148);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(75, 23);
            btnAdd.TabIndex = 5;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(403, 148);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(75, 23);
            btnSearch.TabIndex = 6;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = true;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(309, 148);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(75, 23);
            btnUpdate.TabIndex = 7;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(495, 148);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(75, 23);
            btnDelete.TabIndex = 8;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click_1;
            // 
            // txtCategoryName
            // 
            txtCategoryName.Location = new Point(439, 23);
            txtCategoryName.Name = "txtCategoryName";
            txtCategoryName.Size = new Size(100, 23);
            txtCategoryName.TabIndex = 9;
            // 
            // button1
            // 
            button1.Location = new Point(634, 12);
            button1.Name = "button1";
            button1.Size = new Size(134, 23);
            button1.TabIndex = 10;
            button1.Text = "Quản Lý Khách Hàng";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // FormCategoryManagement
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(780, 386);
            Controls.Add(button1);
            Controls.Add(txtCategoryName);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnSearch);
            Controls.Add(btnAdd);
            Controls.Add(btnLoad);
            Controls.Add(dgvCategories);
            Controls.Add(txtKeyword);
            Controls.Add(txtDescription);
            Controls.Add(txtId);
            Name = "FormCategoryManagement";
            Text = "FormCategoryManagament";
            ((System.ComponentModel.ISupportInitialize)dgvCategories).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtId;
        private TextBox txtDescription;
        private TextBox txtKeyword;
        private DataGridView dgvCategories;
        private Button btnLoad;
        private Button btnAdd;
        private Button btnSearch;
        private Button btnUpdate;
        private Button btnDelete;
        private TextBox txtCategoryName;
        private Button button1;
    }
}
