using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TDA_Cola
{
  public partial class Form1 : Form
  {
    Cola cola = new Cola(10);
    public Form1()
    {
      InitializeComponent();
    }

    private void Form1_Load(object sender, EventArgs e)
    {
      lblCola.Text = cola.MostrarCola();
    }

    private void btnEncolar_Click(object sender, EventArgs e)
    {
      cola.Encolar(Convert.ToInt32(txtEncolar.Text));
      lblCola.Text = cola.MostrarCola();
      txtEncolar.Text = "";
    }

    private void btnDesencolar_Click(object sender, EventArgs e)
    {
      cola.Desencolar();
      lblCola.Text = cola.MostrarCola();
    }

    private void btnVerPeek_Click(object sender, EventArgs e)
    {
      MessageBox.Show("El peek es: " + cola.Peek().ToString());
    }

    private void btnVerificar_Click(object sender, EventArgs e)
    {
      if (cola.estaVacia())
      {
        MessageBox.Show("La cola está vacía.");
      }
      else
      {
        MessageBox.Show("La cola no está vacía.");
      }
    }
  }
}
