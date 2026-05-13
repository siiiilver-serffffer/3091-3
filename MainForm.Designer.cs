namespace TaskManagerApp
{
    partial class MainForm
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
            toggleButton = new Button();
            removeButton = new Button();
            addButton = new Button();
            tasksListBox = new ListBox();
            descriptionTextBox = new TextBox();
            SuspendLayout();
            // 
            // toggleButton
            // 
            toggleButton.Location = new Point(239, 249);
            toggleButton.Name = "toggleButton";
            toggleButton.Size = new Size(75, 23);
            toggleButton.TabIndex = 0;
            toggleButton.Text = "Отметить";
            toggleButton.UseVisualStyleBackColor = true;
            // 
            // removeButton
            // 
            removeButton.Location = new Point(131, 249);
            removeButton.Name = "removeButton";
            removeButton.Size = new Size(75, 23);
            removeButton.TabIndex = 1;
            removeButton.Text = "Удалить";
            removeButton.UseVisualStyleBackColor = true;
            // 
            // addButton
            // 
            addButton.Location = new Point(23, 249);
            addButton.Name = "addButton";
            addButton.Size = new Size(75, 23);
            addButton.TabIndex = 2;
            addButton.Text = "Добавить";
            addButton.UseVisualStyleBackColor = true;
            addButton.Click += addButton_Click;
            // 
            // tasksListBox
            // 
            tasksListBox.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 204);
            tasksListBox.FormattingEnabled = true;
            tasksListBox.Location = new Point(20, 30);
            tasksListBox.Name = "tasksListBox";
            tasksListBox.Size = new Size(300, 244);
            tasksListBox.TabIndex = 3;
            tasksListBox.SelectedIndexChanged += tasksListBox_SelectedIndexChanged;
            // 
            // descriptionTextBox
            // 
            descriptionTextBox.Location = new Point(104, 184);
            descriptionTextBox.Name = "descriptionTextBox";
            descriptionTextBox.Size = new Size(135, 23);
            descriptionTextBox.TabIndex = 4;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(434, 361);
            Controls.Add(descriptionTextBox);
            Controls.Add(tasksListBox);
            Controls.Add(addButton);
            Controls.Add(removeButton);
            Controls.Add(toggleButton);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Управление задачами";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button toggleButton;
        private Button removeButton;
        private Button addButton;
        private ListBox tasksListBox;
        private TextBox descriptionTextBox;
    }
}
