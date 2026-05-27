namespace tran;

public partial class Form1 : Form
{
    public Form1()
    {
        InitializeComponent();
        cmbTransporte.SelectedIndex = 0;
    }

    private void btnCalcular_Click(object sender, EventArgs e)
    {
        if (!decimal.TryParse(txtDistancia.Text, out decimal distancia) || distancia < 0)
        {
            MessageBox.Show("Ingresa una distancia válida mayor o igual a cero.", "Datos inválidos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtDistancia.Focus();
            txtDistancia.SelectAll();
            return;
        }

        Transporte transporte = cmbTransporte.SelectedItem?.ToString() == "Taxi"
            ? new Taxi()
            : new Bus();

        decimal tarifa = transporte.CalcularTarifa(distancia);
        lblResultadoValor.Text = $"${tarifa:0.00}";
    }
}
