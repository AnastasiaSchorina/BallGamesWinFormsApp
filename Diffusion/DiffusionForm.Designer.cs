namespace Diffusion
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
            leftRedLabel = new Label();
            topRedLabel = new Label();
            downRedLabel = new Label();
            rightRedLabel = new Label();
            leftGreenLabel = new Label();
            topGreenLabel = new Label();
            rightGreenLabel = new Label();
            downGreenLabel = new Label();
            SuspendLayout();
            // 
            // leftRedLabel
            // 
            leftRedLabel.AutoSize = true;
            leftRedLabel.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            leftRedLabel.ForeColor = Color.Red;
            leftRedLabel.Location = new Point(2, 156);
            leftRedLabel.Name = "leftRedLabel";
            leftRedLabel.Size = new Size(24, 28);
            leftRedLabel.TabIndex = 0;
            leftRedLabel.Text = "0";
            // 
            // topRedLabel
            // 
            topRedLabel.AutoSize = true;
            topRedLabel.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            topRedLabel.ForeColor = Color.Red;
            topRedLabel.Location = new Point(346, 0);
            topRedLabel.Name = "topRedLabel";
            topRedLabel.Size = new Size(24, 28);
            topRedLabel.TabIndex = 1;
            topRedLabel.Text = "0";
            // 
            // downRedLabel
            // 
            downRedLabel.AutoSize = true;
            downRedLabel.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            downRedLabel.ForeColor = Color.Red;
            downRedLabel.Location = new Point(346, 425);
            downRedLabel.Name = "downRedLabel";
            downRedLabel.Size = new Size(24, 28);
            downRedLabel.TabIndex = 2;
            downRedLabel.Text = "0";
            // 
            // rightRedLabel
            // 
            rightRedLabel.AutoSize = true;
            rightRedLabel.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            rightRedLabel.ForeColor = Color.Red;
            rightRedLabel.Location = new Point(774, 156);
            rightRedLabel.Name = "rightRedLabel";
            rightRedLabel.Size = new Size(24, 28);
            rightRedLabel.TabIndex = 3;
            rightRedLabel.Text = "0";
            // 
            // leftGreenLabel
            // 
            leftGreenLabel.AutoSize = true;
            leftGreenLabel.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            leftGreenLabel.ForeColor = Color.Green;
            leftGreenLabel.Location = new Point(2, 208);
            leftGreenLabel.Name = "leftGreenLabel";
            leftGreenLabel.Size = new Size(24, 28);
            leftGreenLabel.TabIndex = 4;
            leftGreenLabel.Text = "0";
            // 
            // topGreenLabel
            // 
            topGreenLabel.AutoSize = true;
            topGreenLabel.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            topGreenLabel.ForeColor = Color.Green;
            topGreenLabel.Location = new Point(379, 0);
            topGreenLabel.Name = "topGreenLabel";
            topGreenLabel.Size = new Size(24, 28);
            topGreenLabel.TabIndex = 5;
            topGreenLabel.Text = "0";
            // 
            // rightGreenLabel
            // 
            rightGreenLabel.AutoSize = true;
            rightGreenLabel.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            rightGreenLabel.ForeColor = Color.Green;
            rightGreenLabel.Location = new Point(774, 208);
            rightGreenLabel.Name = "rightGreenLabel";
            rightGreenLabel.Size = new Size(24, 28);
            rightGreenLabel.TabIndex = 6;
            rightGreenLabel.Text = "0";
            // 
            // downGreenLabel
            // 
            downGreenLabel.AutoSize = true;
            downGreenLabel.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            downGreenLabel.ForeColor = Color.Green;
            downGreenLabel.Location = new Point(379, 425);
            downGreenLabel.Name = "downGreenLabel";
            downGreenLabel.Size = new Size(24, 28);
            downGreenLabel.TabIndex = 7;
            downGreenLabel.Text = "0";
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Control;
            ClientSize = new Size(800, 450);
            Controls.Add(downGreenLabel);
            Controls.Add(rightGreenLabel);
            Controls.Add(topGreenLabel);
            Controls.Add(leftGreenLabel);
            Controls.Add(rightRedLabel);
            Controls.Add(downRedLabel);
            Controls.Add(topRedLabel);
            Controls.Add(leftRedLabel);
            Name = "MainForm";
            Text = "Диффузия";
         //   Load += MainForm_Load;
            Shown += MainForm_Shown;
            MouseDown += MainForm_MouseDown;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label leftRedLabel;
        private Label topRedLabel;
        private Label downRedLabel;
        private Label rightRedLabel;
        private Label leftGreenLabel;
        private Label topGreenLabel;
        private Label rightGreenLabel;
        private Label downGreenLabel;
    }
}
