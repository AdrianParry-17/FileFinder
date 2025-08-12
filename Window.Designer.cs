namespace FileFinder
{
    partial class Window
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
            this.TargetDirectoryLabel = new System.Windows.Forms.Label();
            this.TargetDirectoryTextBox = new System.Windows.Forms.TextBox();
            this.TargetDirectoryButton = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // TargetDirectoryLabel
            // 
            this.TargetDirectoryLabel.AutoSize = true;
            this.TargetDirectoryLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TargetDirectoryLabel.Location = new System.Drawing.Point(13, 13);
            this.TargetDirectoryLabel.Name = "TargetDirectoryLabel";
            this.TargetDirectoryLabel.Size = new System.Drawing.Size(107, 16);
            this.TargetDirectoryLabel.TabIndex = 0;
            this.TargetDirectoryLabel.Text = "Target Directory:";
            // 
            // TargetDirectoryTextBox
            // 
            this.TargetDirectoryTextBox.Location = new System.Drawing.Point(126, 10);
            this.TargetDirectoryTextBox.Name = "TargetDirectoryTextBox";
            this.TargetDirectoryTextBox.ReadOnly = true;
            this.TargetDirectoryTextBox.Size = new System.Drawing.Size(978, 22);
            this.TargetDirectoryTextBox.TabIndex = 1;
            // 
            // TargetDirectoryButton
            // 
            this.TargetDirectoryButton.Location = new System.Drawing.Point(1110, 10);
            this.TargetDirectoryButton.Name = "TargetDirectoryButton";
            this.TargetDirectoryButton.Size = new System.Drawing.Size(60, 23);
            this.TargetDirectoryButton.TabIndex = 2;
            this.TargetDirectoryButton.Text = ". . .";
            this.TargetDirectoryButton.UseVisualStyleBackColor = true;
            // 
            // Window
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.ClientSize = new System.Drawing.Size(1182, 653);
            this.Controls.Add(this.TargetDirectoryButton);
            this.Controls.Add(this.TargetDirectoryTextBox);
            this.Controls.Add(this.TargetDirectoryLabel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Window";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "File Finder";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label TargetDirectoryLabel;
        private System.Windows.Forms.TextBox TargetDirectoryTextBox;
        private System.Windows.Forms.Button TargetDirectoryButton;
    }
}

