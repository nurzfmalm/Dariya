namespace Dariya
{
    partial class Form1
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
            this.buttonImageViewer = new System.Windows.Forms.Button();
            this.buttonControls = new System.Windows.Forms.Button();
            this.buttonSoundPlayer = new System.Windows.Forms.Button();
            this.buttonExit = new System.Windows.Forms.Button();
            SuspendLayout();
            // 
            // buttonImageViewer
            // 
            this.buttonImageViewer.Location = new System.Drawing.Point(50, 40);
            this.buttonImageViewer.Name = "buttonImageViewer";
            this.buttonImageViewer.Size = new System.Drawing.Size(200, 40);
            this.buttonImageViewer.Text = "Image Viewer";
            this.buttonImageViewer.UseVisualStyleBackColor = true;
            this.buttonImageViewer.Click += new System.EventHandler(this.buttonOpenForm2_Click);
            // 
            // buttonControls
            // 
            this.buttonControls.Location = new System.Drawing.Point(50, 100);
            this.buttonControls.Name = "buttonControls";
            this.buttonControls.Size = new System.Drawing.Size(200, 40);
            this.buttonControls.Text = "Logic";
            this.buttonControls.UseVisualStyleBackColor = true;
            this.buttonControls.Click += new System.EventHandler(this.buttonOpenForm3_Click);
            // 
            // buttonSoundPlayer
            // 
            this.buttonSoundPlayer.Location = new System.Drawing.Point(50, 160);
            this.buttonSoundPlayer.Name = "buttonSoundPlayer";
            this.buttonSoundPlayer.Size = new System.Drawing.Size(200, 40);
            this.buttonSoundPlayer.Text = "Sound Player";
            this.buttonSoundPlayer.UseVisualStyleBackColor = true;
            this.buttonSoundPlayer.Click += new System.EventHandler(this.buttonOpenForm4_Click);
            // 
            // buttonExit
            // 
            this.buttonExit.Location = new System.Drawing.Point(50, 220);
            this.buttonExit.Name = "buttonExit";
            this.buttonExit.Size = new System.Drawing.Size(200, 40);
            this.buttonExit.Text = "Exit";
            this.buttonExit.UseVisualStyleBackColor = true;
            this.buttonExit.Click += new System.EventHandler(this.buttonExit_Click);
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(300, 320);
            Controls.Add(this.buttonImageViewer);
            Controls.Add(this.buttonControls);
            Controls.Add(this.buttonSoundPlayer);
            Controls.Add(this.buttonExit);
            Name = "Form1";
            Text = "Mini Player";
            Load += Form1_Load;
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Button buttonImageViewer;
        private System.Windows.Forms.Button buttonControls;
        private System.Windows.Forms.Button buttonSoundPlayer;
        private System.Windows.Forms.Button buttonExit;
    }
}
