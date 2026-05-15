namespace BallGameApp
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
            StopBalls = new Button();
            CreateBalls = new Button();
            SuspendLayout();
            // 
            // StopBalls
            // 
            StopBalls.Location = new Point(649, 12);
            StopBalls.Name = "StopBalls";
            StopBalls.Size = new Size(116, 23);
            StopBalls.TabIndex = 2;
            StopBalls.Text = "Остановить шарики";
            StopBalls.UseVisualStyleBackColor = true;
            StopBalls.Click += StopBalls_Click;
            // 
            // CreateBalls
            // 
            CreateBalls.Location = new Point(41, 12);
            CreateBalls.Name = "CreateBalls";
            CreateBalls.Size = new Size(165, 23);
            CreateBalls.TabIndex = 3;
            CreateBalls.Text = "Создать шарики";
            CreateBalls.UseVisualStyleBackColor = true;
            CreateBalls.Click += CreateBalls_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(CreateBalls);
            Controls.Add(StopBalls);
            Name = "MainForm";
            Text = "MainForm";
            Load += MainForm_Load;
            ResumeLayout(false);
        }

        #endregion
        private Button button2;
        private Button CreateBalls;
        protected internal Button StopBalls;
    }
}
