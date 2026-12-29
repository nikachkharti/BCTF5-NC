namespace Lecture7DesktopApp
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
            loadCardsBtn = new Button();
            SuspendLayout();
            // 
            // loadCardsBtn
            // 
            loadCardsBtn.Location = new Point(237, 109);
            loadCardsBtn.Name = "loadCardsBtn";
            loadCardsBtn.Size = new Size(228, 34);
            loadCardsBtn.TabIndex = 0;
            loadCardsBtn.Text = "მაჩვენე მანქანები";
            loadCardsBtn.UseVisualStyleBackColor = true;
            loadCardsBtn.Click += testBtn_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(loadCardsBtn);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            ResumeLayout(false);
        }

        #endregion

        private Button loadCardsBtn;
    }
}
