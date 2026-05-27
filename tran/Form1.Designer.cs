namespace tran;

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
        lblTitulo = new Label();
        lblTransporte = new Label();
        lblDistancia = new Label();
        cmbTransporte = new ComboBox();
        txtDistancia = new TextBox();
        btnCalcular = new Button();
        lblResultado = new Label();
        lblResultadoValor = new Label();
        SuspendLayout();
        // 
        // lblTitulo
        // 
        lblTitulo.AutoSize = true;
        lblTitulo.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point);
        lblTitulo.Location = new Point(24, 20);
        lblTitulo.Name = "lblTitulo";
        lblTitulo.Size = new Size(347, 32);
        lblTitulo.TabIndex = 0;
        lblTitulo.Text = "Sistema de Transporte";
        // 
        // lblTransporte
        // 
        lblTransporte.AutoSize = true;
        lblTransporte.Location = new Point(28, 84);
        lblTransporte.Name = "lblTransporte";
        lblTransporte.Size = new Size(67, 15);
        lblTransporte.TabIndex = 1;
        lblTransporte.Text = "Transporte";
        // 
        // lblDistancia
        // 
        lblDistancia.AutoSize = true;
        lblDistancia.Location = new Point(28, 145);
        lblDistancia.Name = "lblDistancia";
        lblDistancia.Size = new Size(119, 15);
        lblDistancia.TabIndex = 2;
        lblDistancia.Text = "Distancia (kilómetros)";
        // 
        // cmbTransporte
        // 
        cmbTransporte.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbTransporte.FormattingEnabled = true;
        cmbTransporte.Items.AddRange(new object[] { "Bus", "Taxi" });
        cmbTransporte.Location = new Point(28, 102);
        cmbTransporte.Name = "cmbTransporte";
        cmbTransporte.Size = new Size(220, 23);
        cmbTransporte.TabIndex = 3;
        // 
        // txtDistancia
        // 
        txtDistancia.Location = new Point(28, 163);
        txtDistancia.Name = "txtDistancia";
        txtDistancia.PlaceholderText = "Ejemplo: 10.5";
        txtDistancia.Size = new Size(220, 23);
        txtDistancia.TabIndex = 4;
        // 
        // btnCalcular
        // 
        btnCalcular.Location = new Point(28, 208);
        btnCalcular.Name = "btnCalcular";
        btnCalcular.Size = new Size(220, 32);
        btnCalcular.TabIndex = 5;
        btnCalcular.Text = "Calcular tarifa";
        btnCalcular.UseVisualStyleBackColor = true;
        btnCalcular.Click += btnCalcular_Click;
        // 
        // lblResultado
        // 
        lblResultado.AutoSize = true;
        lblResultado.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
        lblResultado.Location = new Point(28, 268);
        lblResultado.Name = "lblResultado";
        lblResultado.Size = new Size(72, 19);
        lblResultado.TabIndex = 6;
        lblResultado.Text = "Total a pagar";
        // 
        // lblResultadoValor
        // 
        lblResultadoValor.AutoSize = true;
        lblResultadoValor.Font = new Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Point);
        lblResultadoValor.ForeColor = Color.MidnightBlue;
        lblResultadoValor.Location = new Point(28, 292);
        lblResultadoValor.Name = "lblResultadoValor";
        lblResultadoValor.Size = new Size(49, 30);
        lblResultadoValor.TabIndex = 7;
        lblResultadoValor.Text = "---";
        // 
        // Form1
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(420, 360);
        Controls.Add(lblResultadoValor);
        Controls.Add(lblResultado);
        Controls.Add(btnCalcular);
        Controls.Add(txtDistancia);
        Controls.Add(cmbTransporte);
        Controls.Add(lblDistancia);
        Controls.Add(lblTransporte);
        Controls.Add(lblTitulo);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Name = "Form1";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Sistema de Transporte";
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label lblTitulo;
    private Label lblTransporte;
    private Label lblDistancia;
    private ComboBox cmbTransporte;
    private TextBox txtDistancia;
    private Button btnCalcular;
    private Label lblResultado;
    private Label lblResultadoValor;
}
