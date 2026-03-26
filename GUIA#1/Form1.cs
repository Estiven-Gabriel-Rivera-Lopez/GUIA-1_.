namespace GUIA_1
{
    public partial class Form1 : Form
    {
        double n1, n2, n3, promedio;
        string estado;


        public Form1()
        {
            InitializeComponent();
        }


        private double CalcularPromedio(double a, double b, double c)
        {
            return (a + b + c) / 3;
        }

        private string DeterminarEstado(double prom)
        {
            if (prom >= 60)
                return "Aprobado";
            else
                return "Reprobado";
        }

        private bool ValidarNota(double a, double b, double c)
        {
            if (a < 0 || a > 100 || b < 0 || b > 100 || c < 0 || c > 100)
            {
                MessageBox.Show("Las notas deben estar entre 0 y 100.");
                return false;
            }
            return true;

        }

        private void btn1_Click(object sender, EventArgs e)
        {
            try
            {
                n1 = Convert.ToDouble(txt1.Text);
                n2 = Convert.ToDouble(txt2.Text);
                n3 = Convert.ToDouble(txt3.Text);

                if (!ValidarNota(n1, n2, n3))
                    return;

                promedio = CalcularPromedio(n1, n2, n3);
                estado = DeterminarEstado(promedio);

                lblPromedio.Text = "Promedio: " + promedio.ToString("0.00");
                lblEstado.Text = "Estado: " + estado;


                if (estado == "Aprobado")
                    lblEstado.ForeColor = Color.Green;
                else
                    lblEstado.ForeColor = Color.Red;
            }
            catch
            {
                MessageBox.Show("Ingrese valores numéricos válidos");
            }
        }

        private void btn2_Click(object sender, EventArgs e)
        {
            txt1.Clear();
            txt2.Clear();
            txt3.Clear();

            lblPromedio.Text = "Promedio:";
            lblEstado.Text = "Estado:";

            lblEstado.ForeColor = Color.Black;

            txt1.Focus();
        }
    }
}
