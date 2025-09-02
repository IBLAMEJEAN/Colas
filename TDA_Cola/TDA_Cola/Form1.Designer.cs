namespace TDA_Cola
{
  partial class Form1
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
      this.btnEncolar = new System.Windows.Forms.Button();
      this.txtEncolar = new System.Windows.Forms.TextBox();
      this.btnDesencolar = new System.Windows.Forms.Button();
      this.lblCola = new System.Windows.Forms.Label();
      this.btnVerPeek = new System.Windows.Forms.Button();
      this.btnVerificar = new System.Windows.Forms.Button();
      this.SuspendLayout();
      // 
      // btnEncolar
      // 
      this.btnEncolar.Location = new System.Drawing.Point(194, 81);
      this.btnEncolar.Name = "btnEncolar";
      this.btnEncolar.Size = new System.Drawing.Size(75, 23);
      this.btnEncolar.TabIndex = 0;
      this.btnEncolar.Text = "Encolar";
      this.btnEncolar.UseVisualStyleBackColor = true;
      this.btnEncolar.Click += new System.EventHandler(this.btnEncolar_Click);
      // 
      // txtEncolar
      // 
      this.txtEncolar.Location = new System.Drawing.Point(60, 81);
      this.txtEncolar.Name = "txtEncolar";
      this.txtEncolar.Size = new System.Drawing.Size(100, 20);
      this.txtEncolar.TabIndex = 1;
      // 
      // btnDesencolar
      // 
      this.btnDesencolar.Location = new System.Drawing.Point(348, 81);
      this.btnDesencolar.Name = "btnDesencolar";
      this.btnDesencolar.Size = new System.Drawing.Size(75, 23);
      this.btnDesencolar.TabIndex = 2;
      this.btnDesencolar.Text = "Desencolar";
      this.btnDesencolar.UseVisualStyleBackColor = true;
      this.btnDesencolar.Click += new System.EventHandler(this.btnDesencolar_Click);
      // 
      // lblCola
      // 
      this.lblCola.AutoSize = true;
      this.lblCola.Location = new System.Drawing.Point(57, 186);
      this.lblCola.Name = "lblCola";
      this.lblCola.Size = new System.Drawing.Size(35, 13);
      this.lblCola.TabIndex = 3;
      this.lblCola.Text = "label1";
      // 
      // btnVerPeek
      // 
      this.btnVerPeek.Location = new System.Drawing.Point(60, 366);
      this.btnVerPeek.Name = "btnVerPeek";
      this.btnVerPeek.Size = new System.Drawing.Size(75, 23);
      this.btnVerPeek.TabIndex = 4;
      this.btnVerPeek.Text = "Ver peek";
      this.btnVerPeek.UseVisualStyleBackColor = true;
      this.btnVerPeek.Click += new System.EventHandler(this.btnVerPeek_Click);
      // 
      // btnVerificar
      // 
      this.btnVerificar.Location = new System.Drawing.Point(223, 365);
      this.btnVerificar.Name = "btnVerificar";
      this.btnVerificar.Size = new System.Drawing.Size(75, 23);
      this.btnVerificar.TabIndex = 5;
      this.btnVerificar.Text = "Verificar cola";
      this.btnVerificar.UseVisualStyleBackColor = true;
      this.btnVerificar.Click += new System.EventHandler(this.btnVerificar_Click);
      // 
      // Form1
      // 
      this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
      this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
      this.ClientSize = new System.Drawing.Size(800, 450);
      this.Controls.Add(this.btnVerificar);
      this.Controls.Add(this.btnVerPeek);
      this.Controls.Add(this.lblCola);
      this.Controls.Add(this.btnDesencolar);
      this.Controls.Add(this.txtEncolar);
      this.Controls.Add(this.btnEncolar);
      this.Name = "Form1";
      this.Text = "Form1";
      this.Load += new System.EventHandler(this.Form1_Load);
      this.ResumeLayout(false);
      this.PerformLayout();

    }

    #endregion

    private System.Windows.Forms.Button btnEncolar;
    private System.Windows.Forms.TextBox txtEncolar;
    private System.Windows.Forms.Button btnDesencolar;
    private System.Windows.Forms.Label lblCola;
    private System.Windows.Forms.Button btnVerPeek;
    private System.Windows.Forms.Button btnVerificar;
  }
}

