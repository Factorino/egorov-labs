namespace WinForms
{
    partial class FormMain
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
            components = new System.ComponentModel.Container();
            contextMenuStrip = new ContextMenuStrip(components);
            createElementToolStripMenuItem = new ToolStripMenuItem();
            updateElementToolStripMenuItem = new ToolStripMenuItem();
            deleteElementToolStripMenuItem = new ToolStripMenuItem();
            createWordDocumentToolStripMenuItem = new ToolStripMenuItem();
            createExcelDocumentToolStripMenuItem = new ToolStripMenuItem();
            createPdfDocumentToolStripMenuItem = new ToolStripMenuItem();
            departmentTypesToolStripMenuItem = new ToolStripMenuItem();
            userTreeView = new ComponentsLibrary.VisualComponents.UserTreeView();
            largeTextComponent = new Components.NonVisualComponents.LargeTextComponent(components);
            componentDocumentWithTableMultiHeaderExcel = new ComponentsLibraryNet60.DocumentWithTable.ComponentDocumentWithTableMultiHeaderExcel(components);
            wordWithDiagram = new MyCustomComponents.WordWithDiagram(components);
            contextMenuStrip.SuspendLayout();
            SuspendLayout();
            // 
            // contextMenuStrip
            // 
            contextMenuStrip.Items.AddRange(new ToolStripItem[] { createElementToolStripMenuItem, updateElementToolStripMenuItem, deleteElementToolStripMenuItem, createWordDocumentToolStripMenuItem, createExcelDocumentToolStripMenuItem, createPdfDocumentToolStripMenuItem, departmentTypesToolStripMenuItem });
            contextMenuStrip.Name = "contextMenuStrip";
            contextMenuStrip.Size = new Size(295, 180);
            contextMenuStrip.Text = "Контекстное меню";
            // 
            // createElementToolStripMenuItem
            // 
            createElementToolStripMenuItem.Name = "createElementToolStripMenuItem";
            createElementToolStripMenuItem.Size = new Size(294, 22);
            createElementToolStripMenuItem.Text = "Добавить запись";
            createElementToolStripMenuItem.Click += createElementToolStripMenuItem_Click;
            // 
            // updateElementToolStripMenuItem
            // 
            updateElementToolStripMenuItem.Name = "updateElementToolStripMenuItem";
            updateElementToolStripMenuItem.Size = new Size(294, 22);
            updateElementToolStripMenuItem.Text = "Редактировать запись";
            updateElementToolStripMenuItem.Click += updateElementToolStripMenuItem_Click;
            // 
            // deleteElementToolStripMenuItem
            // 
            deleteElementToolStripMenuItem.Name = "deleteElementToolStripMenuItem";
            deleteElementToolStripMenuItem.Size = new Size(294, 22);
            deleteElementToolStripMenuItem.Text = "Удалить запись";
            deleteElementToolStripMenuItem.Click += deleteElementToolStripMenuItem_Click;
            // 
            // createWordDocumentToolStripMenuItem
            // 
            createWordDocumentToolStripMenuItem.Name = "createWordDocumentToolStripMenuItem";
            createWordDocumentToolStripMenuItem.Size = new Size(294, 22);
            createWordDocumentToolStripMenuItem.Text = "Создать документ с диаграммой в Word";
            createWordDocumentToolStripMenuItem.Click += createWordDocumentToolStripMenuItem_Click;
            // 
            // createExcelDocumentToolStripMenuItem
            // 
            createExcelDocumentToolStripMenuItem.Name = "createExcelDocumentToolStripMenuItem";
            createExcelDocumentToolStripMenuItem.Size = new Size(294, 22);
            createExcelDocumentToolStripMenuItem.Text = "Создать документ с таблицей Excel";
            createExcelDocumentToolStripMenuItem.Click += createExcelDocumentToolStripMenuItem_Click;
            // 
            // createPdfDocumentToolStripMenuItem
            // 
            createPdfDocumentToolStripMenuItem.Name = "createPdfDocumentToolStripMenuItem";
            createPdfDocumentToolStripMenuItem.Size = new Size(294, 22);
            createPdfDocumentToolStripMenuItem.Text = "Создать документ с текстом в Pdf";
            createPdfDocumentToolStripMenuItem.Click += createPdfDocumentToolStripMenuItem_Click;
            // 
            // departmentTypesToolStripMenuItem
            // 
            departmentTypesToolStripMenuItem.Name = "departmentTypesToolStripMenuItem";
            departmentTypesToolStripMenuItem.Size = new Size(294, 22);
            departmentTypesToolStripMenuItem.Text = "Типы подразделений";
            departmentTypesToolStripMenuItem.Click += departmentTypesToolStripMenuItem_Click;
            // 
            // userTreeView
            // 
            userTreeView.Dock = DockStyle.Fill;
            userTreeView.Location = new Point(0, 0);
            userTreeView.Margin = new Padding(3, 2, 3, 2);
            userTreeView.Name = "userTreeView";
            userTreeView.SelectedNodeIndex = -1;
            userTreeView.Size = new Size(800, 450);
            userTreeView.TabIndex = 1;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(userTreeView);
            Name = "FormMain";
            Text = "Основная форма";
            Load += FormMain_Load;
            contextMenuStrip.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private ContextMenuStrip contextMenuStrip;
        private ComponentsLibrary.VisualComponents.UserTreeView userTreeView;
        private ToolStripMenuItem createElementToolStripMenuItem;
        private ToolStripMenuItem updateElementToolStripMenuItem;
        private ToolStripMenuItem deleteElementToolStripMenuItem;
        private ToolStripMenuItem createWordDocumentToolStripMenuItem;
        private ToolStripMenuItem createExcelDocumentToolStripMenuItem;
        private ToolStripMenuItem createPdfDocumentToolStripMenuItem;
        private ToolStripMenuItem departmentTypesToolStripMenuItem;
        private Components.NonVisualComponents.LargeTextComponent largeTextComponent;
        private ComponentsLibraryNet60.DocumentWithTable.ComponentDocumentWithTableMultiHeaderExcel componentDocumentWithTableMultiHeaderExcel;
        private MyCustomComponents.WordWithDiagram wordWithDiagram;
    }
}