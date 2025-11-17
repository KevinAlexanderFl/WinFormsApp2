namespace WinFormsApp2
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label labelEstado;
        private System.Windows.Forms.TextBox textBoxNumeros;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button buttonIniciar;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            labelEstado = new Label();
            textBoxNumeros = new TextBox();
            panel1 = new Panel();
            buttonIniciar = new Button();
            SuspendLayout();
            // 
            // labelEstado
            // 
            labelEstado.AutoSize = true;
            labelEstado.Location = new Point(30, 20);
            labelEstado.Name = "labelEstado";
            labelEstado.Size = new Size(101, 20);
            labelEstado.TabIndex = 0;
            labelEstado.Text = "Estado: Listo...";
            // 
            // textBoxNumeros
            // 
            textBoxNumeros.Location = new Point(30, 60);
            textBoxNumeros.Name = "textBoxNumeros";
            textBoxNumeros.Size = new Size(200, 27);
            textBoxNumeros.TabIndex = 1;
            // 
            // panel1
            // 
            panel1.BackColor = Color.LightGray;
            panel1.Location = new Point(30, 110);
            panel1.Name = "panel1";
            panel1.Size = new Size(300, 200);
            panel1.TabIndex = 2;
            panel1.Paint += panel1_Paint;
            // 
            // buttonIniciar
            // 
            buttonIniciar.Location = new Point(260, 58);
            buttonIniciar.Name = "buttonIniciar";
            buttonIniciar.Size = new Size(94, 29);
            buttonIniciar.TabIndex = 3;
            buttonIniciar.Text = "Iniciar";
            buttonIniciar.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(buttonIniciar);
            Controls.Add(panel1);
            Controls.Add(textBoxNumeros);
            Controls.Add(labelEstado);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion
    }
}