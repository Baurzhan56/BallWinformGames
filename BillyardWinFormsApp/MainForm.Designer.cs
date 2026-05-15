namespace BillyardWinFormsApp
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
            LeftLabel = new Label();
            TopLabel = new Label();
            RightLabel = new Label();
            BottomLabel = new Label();
            SuspendLayout();
            // 
            // LeftLabel
            // 
            LeftLabel.AutoSize = true;
            LeftLabel.Location = new Point(12, 203);
            LeftLabel.Name = "LeftLabel";
            LeftLabel.Size = new Size(13, 15);
            LeftLabel.TabIndex = 0;
            LeftLabel.Text = "0";
            // 
            // TopLabel
            // 
            TopLabel.AutoSize = true;
            TopLabel.Location = new Point(375, 9);
            TopLabel.Name = "TopLabel";
            TopLabel.Size = new Size(13, 15);
            TopLabel.TabIndex = 1;
            TopLabel.Text = "0";
            // 
            // RightLabel
            // 
            RightLabel.AutoSize = true;
            RightLabel.Location = new Point(750, 203);
            RightLabel.Name = "RightLabel";
            RightLabel.Size = new Size(13, 15);
            RightLabel.TabIndex = 2;
            RightLabel.Text = "0";
            // 
            // BottomLabel
            // 
            BottomLabel.AutoSize = true;
            BottomLabel.Location = new Point(375, 426);
            BottomLabel.Name = "BottomLabel";
            BottomLabel.Size = new Size(13, 15);
            BottomLabel.TabIndex = 3;
            BottomLabel.Text = "0";
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(BottomLabel);
            Controls.Add(RightLabel);
            Controls.Add(TopLabel);
            Controls.Add(LeftLabel);
            Name = "MainForm";
            Text = "MainForm";
            Load += MainForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label LeftLabel;
        private Label TopLabel;
        private Label RightLabel;
        private Label BottomLabel;
    }
}
