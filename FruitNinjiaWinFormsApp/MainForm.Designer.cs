namespace FruitNinjiaWinFormsApp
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
            scoreNameLabel = new Label();
            currentScoreLabel = new Label();
            SuspendLayout();
            // 
            // scoreNameLabel
            // 
            scoreNameLabel.AutoSize = true;
            scoreNameLabel.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            scoreNameLabel.Location = new Point(12, 26);
            scoreNameLabel.Name = "scoreNameLabel";
            scoreNameLabel.Size = new Size(103, 19);
            scoreNameLabel.TabIndex = 0;
            scoreNameLabel.Text = "Текущий счёт:";
            // 
            // currentScoreLabel
            // 
            currentScoreLabel.AutoSize = true;
            currentScoreLabel.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            currentScoreLabel.Location = new Point(158, 30);
            currentScoreLabel.Name = "currentScoreLabel";
            currentScoreLabel.Size = new Size(14, 15);
            currentScoreLabel.TabIndex = 1;
            currentScoreLabel.Text = "0";
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(currentScoreLabel);
            Controls.Add(scoreNameLabel);
            Name = "MainForm";
            Text = "FruitNinjia";
            Load += MainForm_Load;
            MouseMove += MainForm_MouseMove;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label scoreNameLabel;
        private Label currentScoreLabel;
    }
}
