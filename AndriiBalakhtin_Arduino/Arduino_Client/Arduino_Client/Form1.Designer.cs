namespace Arduino_Client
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
            BtnOn = new Button();
            BtnOff = new Button();
            LabelClient = new Label();
            SuspendLayout();
            // 
            // BtnOn
            // 
            BtnOn.Location = new Point(141, 17);
            BtnOn.Name = "BtnOn";
            BtnOn.Size = new Size(112, 41);
            BtnOn.TabIndex = 0;
            BtnOn.Text = "ON";
            BtnOn.UseVisualStyleBackColor = true;
            BtnOn.Click += BtnOn_Click;
            // 
            // BtnOff
            // 
            BtnOff.Location = new Point(259, 17);
            BtnOff.Name = "BtnOff";
            BtnOff.Size = new Size(121, 41);
            BtnOff.TabIndex = 1;
            BtnOff.Text = "OFF";
            BtnOff.UseVisualStyleBackColor = true;
            BtnOff.Click += BtnOff_Click;
            // 
            // LabelClient
            // 
            LabelClient.AutoSize = true;
            LabelClient.Location = new Point(12, 30);
            LabelClient.Name = "LabelClient";
            LabelClient.Size = new Size(107, 15);
            LabelClient.TabIndex = 2;
            LabelClient.Text = "By Andrii Balakhtin\r\n";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(392, 62);
            Controls.Add(LabelClient);
            Controls.Add(BtnOff);
            Controls.Add(BtnOn);
            Name = "Form1";
            Text = "Arduino_Client";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button BtnOn;
        private Button BtnOff;
        private Label LabelClient;
    }
}
