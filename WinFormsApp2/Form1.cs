using System;
    using System.Drawing;
    using System.Windows.Forms;
namespace WinFormsApp2

{

    public partial class Form1 : Form
    {

        private void Form1_Load(object sender, EventArgs e)
        {
            // Puedes dejarlo vacío
        }
        private System.Windows.Forms.Timer timer;

        public Form1()
        {
            InitializeComponent();

            // Inicializar Timer
            timer = new System.Windows.Forms.Timer();
            timer.Interval = 1000; // 1 segundo
            timer.Tick += Timer_Tick;

            // Habilitar eventos Drag & Drop en Panel
            panel1.AllowDrop = true;
            panel1.DragEnter += Panel1_DragEnter;
            panel1.DragDrop += Panel1_DragDrop;

            // Eventos del Label y del TextBox
            labelEstado.Click += LabelEstado_Click;
            textBoxNumeros.KeyPress += TextBoxNumeros_KeyPress;
            buttonIniciar.Click += ButtonIniciar_Click;
        }

        // Cambia texto del Label al hacer click
        private void LabelEstado_Click(object sender, EventArgs e)
        {
            labelEstado.Text = "¡Has hecho click!";
        }

        // Valida que solo se puedan escribir dígitos
        private void TextBoxNumeros_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Si no es dígito ni backspace, se bloquea
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        // Aceptar archivos arrastrados al Panel
        private void Panel1_DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
                e.Effect = DragDropEffects.Copy;
        }

        // Cargar imagen arrastrada al Panel
        private void Panel1_DragDrop(object sender, DragEventArgs e)
        {
            string[] archivos = (string[])e.Data.GetData(DataFormats.FileDrop);

            if (archivos.Length > 0)
            {
                try
                {
                    panel1.BackgroundImage = Image.FromFile(archivos[0]);
                    panel1.BackgroundImageLayout = ImageLayout.Zoom;
                }
                catch
                {
                    MessageBox.Show("El archivo no es una imagen válida.");
                }
            }
        }

        // Arranca el Timer
        private void ButtonIniciar_Click(object sender, EventArgs e)
        {
            timer.Start();
            labelEstado.Text = "Timer iniciado...";
        }

        // Evento Tick del Timer
        private void Timer_Tick(object sender, EventArgs e)
        {
            labelEstado.Text = "Tiempo: " + DateTime.Now.ToLongTimeString();
        }

        private void labelEstado_Click_1(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}