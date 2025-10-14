namespace WinForms
{
    partial class FormDepartment
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            textBoxDepartmentName = new TextBox();
            buttonSave = new Button();
            buttonCancel = new Button();
            textBoxPurpose = new TextBox();
            customComboBox = new Components.VisualComponents.CustomComboBox();
            labelName = new Label();
            labelPurpose = new Label();
            labelReportDate = new Label();
            controlInputNullableDate = new KryukovLib.DateBoxWithNull();
            SuspendLayout();
            // 
            // textBoxDepartmentName
            // 
            textBoxDepartmentName.Location = new Point(65, 60);
            textBoxDepartmentName.Name = "textBoxDepartmentName";
            textBoxDepartmentName.Size = new Size(250, 23);
            textBoxDepartmentName.TabIndex = 0;
            // 
            // buttonSave
            // 
            buttonSave.Location = new Point(65, 320);
            buttonSave.Name = "buttonSave";
            buttonSave.Size = new Size(75, 23);
            buttonSave.TabIndex = 1;
            buttonSave.Text = "Сохранить";
            buttonSave.UseVisualStyleBackColor = true;
            buttonSave.Click += buttonSave_Click;
            // 
            // buttonCancel
            // 
            buttonCancel.Location = new Point(240, 320);
            buttonCancel.Name = "buttonCancel";
            buttonCancel.Size = new Size(75, 23);
            buttonCancel.TabIndex = 2;
            buttonCancel.Text = "Отмена";
            buttonCancel.UseVisualStyleBackColor = true;
            buttonCancel.Click += buttonCancel_Click;
            // 
            // textBoxPurpose
            // 
            textBoxPurpose.Location = new Point(66, 120);
            textBoxPurpose.Name = "textBoxPurpose";
            textBoxPurpose.Size = new Size(250, 23);
            textBoxPurpose.TabIndex = 3;
            // 
            // customComboBox
            // 
            customComboBox.Location = new Point(65, 150);
            customComboBox.Name = "customComboBox";
            customComboBox.SelectedItem = "";
            customComboBox.Size = new Size(250, 53);
            customComboBox.TabIndex = 4;
            // 
            // labelName
            // 
            labelName.AutoSize = true;
            labelName.Location = new Point(66, 42);
            labelName.Name = "labelName";
            labelName.Size = new Size(181, 15);
            labelName.TabIndex = 6;
            labelName.Text = "Наименование подразделения*";
            // 
            // labelPurpose
            // 
            labelPurpose.AutoSize = true;
            labelPurpose.Location = new Point(66, 102);
            labelPurpose.Name = "labelPurpose";
            labelPurpose.Size = new Size(170, 15);
            labelPurpose.TabIndex = 7;
            labelPurpose.Text = "Цель работы подразделения*";
            // 
            // labelReportDate
            // 
            labelReportDate.AutoSize = true;
            labelReportDate.Location = new Point(66, 222);
            labelReportDate.Name = "labelReportDate";
            labelReportDate.Size = new Size(124, 15);
            labelReportDate.TabIndex = 8;
            labelReportDate.Text = "Дата годового отчёта";
            // 
            // controlInputNullableDate
            // 
            controlInputNullableDate.Location = new Point(65, 240);
            controlInputNullableDate.Margin = new Padding(3, 2, 3, 2);
            controlInputNullableDate.Name = "controlInputNullableDate";
            controlInputNullableDate.Size = new Size(250, 27);
            controlInputNullableDate.TabIndex = 9;
            // 
            // FormDepartment
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(384, 361);
            Controls.Add(controlInputNullableDate);
            Controls.Add(labelReportDate);
            Controls.Add(labelPurpose);
            Controls.Add(labelName);
            Controls.Add(customComboBox);
            Controls.Add(textBoxPurpose);
            Controls.Add(buttonCancel);
            Controls.Add(buttonSave);
            Controls.Add(textBoxDepartmentName);
            Name = "FormDepartment";
            Text = "Счет";
            Load += FormDepartment_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBoxDepartmentName;
        private Button buttonSave;
        private Button buttonCancel;
        private TextBox textBoxPurpose;
        private Components.VisualComponents.CustomComboBox customComboBox;
        private Label labelName;
        private Label labelPurpose;
        private Label labelReportDate;
        private KryukovLib.DateBoxWithNull controlInputNullableDate;
    }
}