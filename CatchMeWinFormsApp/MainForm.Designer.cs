namespace CatchMeWinFormsApp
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
            CreateButton = new Button();
            ClearButton = new Button();
            countBallLabel = new Label();
            label1 = new Label();
            SuspendLayout();
            // 
            // CreateButton
            // 
            CreateButton.Location = new Point(657, 28);
            CreateButton.Name = "CreateButton";
            CreateButton.Size = new Size(119, 39);
            CreateButton.TabIndex = 0;
            CreateButton.Text = "Создать";
            CreateButton.UseVisualStyleBackColor = true;
            CreateButton.Click += CreateButton_Click;
            // 
            // ClearButton
            // 
            ClearButton.Location = new Point(657, 97);
            ClearButton.Name = "ClearButton";
            ClearButton.Size = new Size(119, 39);
            ClearButton.TabIndex = 1;
            ClearButton.Text = "Очистить";
            ClearButton.UseVisualStyleBackColor = true;
            ClearButton.Click += ClearButton_Click;
            // 
            // countBallLabel
            // 
            countBallLabel.AutoSize = true;
            countBallLabel.Location = new Point(357, 28);
            countBallLabel.Name = "countBallLabel";
            countBallLabel.RightToLeft = RightToLeft.No;
            countBallLabel.Size = new Size(13, 15);
            countBallLabel.TabIndex = 2;
            countBallLabel.Text = "0";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(376, 28);
            label1.Name = "label1";
            label1.Size = new Size(110, 15);
            label1.TabIndex = 3;
            label1.Text = "поймано шариков";
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label1);
            Controls.Add(countBallLabel);
            Controls.Add(ClearButton);
            Controls.Add(CreateButton);
            Name = "MainForm";
            Text = "MainForm";
            Load += MainForm_Load;
            MouseDown += MainForm_MouseDown;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button CreateButton;
        private Button ClearButton;
        private Label countBallLabel;
        private Label label1;
    }
}
