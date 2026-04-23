using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Atividade03
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            lblDiaSemana.ResetText();
           
        }


        private void btnVerificar_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtDia.Text, out int dia))
            {
                lblDiaSemana.Text = "Entrada inválida";
                lblTipoDia.Text = "";
                txtDia.Focus();
                txtDia.SelectAll();
                return;
            }

            switch (dia)
            {
                case 1:
                    lblDiaSemana.Text = "Domingo";
                    lblTipoDia.Text = "Fim de semana";
                    break;

                case 2:
                    lblDiaSemana.Text = "Segunda-feira";
                    lblTipoDia.Text = "Dia útil";
                    break;

                case 3:
                    lblDiaSemana.Text = "Terça-feira";
                    lblTipoDia.Text = "Dia útil";
                    break;

                case 4:
                    lblDiaSemana.Text = "Quarta-feira";
                    lblTipoDia.Text = "Dia útil";
                    break;

                case 5:
                    lblDiaSemana.Text = "Quinta-feira";
                    lblTipoDia.Text = "Dia útil";
                    break;

                case 6:
                    lblDiaSemana.Text = "Sexta-feira";
                    lblTipoDia.Text = "Dia útil";
                    break;

                case 7:
                    lblDiaSemana.Text = "Sábado";
                    lblTipoDia.Text = "Fim de semana";
                    break;

                default:
                    lblDiaSemana.Text = "Dia inválido";
                    lblTipoDia.Text = "";
                    break;
            }

            txtDia.Clear();
            txtDia.Focus();
        }

        private void btnFechar_Click(object sender, EventArgs e)
        {
            this.Close();
            // ou Application.Exit();
        }

        
    }
}
