namespace ClienteChatForm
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
            button1 = new Button();
            IPtextbox = new TextBox();
            entradaTextbox = new TextBox();
            mostrarTextbox = new TextBox();
            SuspendLayout();
            // 
            // button1
            // 
            button1.ForeColor = Color.Yellow;
            button1.Location = new Point(465, 327);
            button1.Name = "button1";
            button1.Size = new Size(94, 29);
            button1.TabIndex = 0;
            button1.Text = "Conectar";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // IPtextbox
            // 
            IPtextbox.Location = new Point(84, 327);
            IPtextbox.Name = "IPtextbox";
            IPtextbox.Size = new Size(177, 27);
            IPtextbox.TabIndex = 1;
            // 
            // entradaTextbox
            // 
            entradaTextbox.Location = new Point(84, 264);
            entradaTextbox.Name = "entradaTextbox";
            entradaTextbox.Size = new Size(279, 27);
            entradaTextbox.TabIndex = 2;
            entradaTextbox.KeyDown += entradaTextBox_KeyDown;
            // 
            // mostrarTextbox
            // 
            mostrarTextbox.Location = new Point(84, 49);
            mostrarTextbox.Multiline = true;
            mostrarTextbox.Name = "mostrarTextbox";
            mostrarTextbox.ReadOnly = true;
            mostrarTextbox.Size = new Size(534, 136);
            mostrarTextbox.TabIndex = 3;
            mostrarTextbox.TextChanged += textBox3_TextChanged;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Highlight;
            ClientSize = new Size(800, 450);
            Controls.Add(mostrarTextbox);
            Controls.Add(entradaTextbox);
            Controls.Add(IPtextbox);
            Controls.Add(button1);
            ForeColor = SystemColors.ControlText;
            Name = "Form1";
            Text = "Cliente";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private TextBox IPtextbox;
        private TextBox entradaTextbox;
        private TextBox mostrarTextbox;
    }
}
