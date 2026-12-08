namespace FruitNinja
{
    partial class FruitNinjaForm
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
            deleteBallsLabel = new Label();
            SuspendLayout();
            // 
            // DeleteBallsLabel
            // 
            deleteBallsLabel.AutoSize = true;
            deleteBallsLabel.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 204);
            deleteBallsLabel.Location = new Point(12, 9);
            deleteBallsLabel.Name = "DeleteBallsLabel";
            deleteBallsLabel.Size = new Size(34, 41);
            deleteBallsLabel.TabIndex = 0;
            deleteBallsLabel.Text = "0";
            // 
            // FruitNinjaForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(deleteBallsLabel);
            Name = "FruitNinjaForm";
            Text = "Fruit Ninja";
            Load += MainForm_Load;
            MouseMove += FruitNinjaForm_MouseMove;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label deleteBallsLabel;
    }
}
