using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SistemaCadastro
{
    public partial class Form1 : Form
    {
        List<Pessoa> pessoas;
        public Form1()
        {
            InitializeComponent();

            pessoas = new List<Pessoa>();

            comboBox1.Items.Add("Casado");
            comboBox1.Items.Add("Solterio");
            comboBox1.Items.Add("Viúvo");
            comboBox1.Items.Add("Separado");

            comboBox1.SelectedIndex = 0;
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void maskedTextBox1_FontChanged(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

            int index = -1;

            foreach (Pessoa pessoa in pessoas) 
            {
               if(pessoa.Nome == Name.Text) 
                
                { 
                  index = pessoas.IndexOf(pessoa);
                }
            }

            if (txtNome.Text == "")

            {
                MessageBox.Show("Preencha o campo nome.");
                txtNome.focus();
                return;
            }

            if (txtTelefone.Text == "")

            {
                MessageBox.Show("Preencha o campo telefone.");
                txtTelefone.focus();
                return;
            }

            char sexo;

            if (radioM.Checked)
            {
                sexo = 'M';
            }

            else if (radioF.Checked) 
            {
                sexo = 'F';
            }

            else 
            {
                sexo = 'O';
            }

            Pessoa p = new Pessoa();
            p.Nome = txtNome.Text;
            p.DataNascimento = txtData.Text;
            p.EstadoCivil = comboBox1.SelectedItem.ToString();
            p.Telefone = txtTelefone.Text;
            p.Veículo = checkVeiculo.Checked;

            if (index < 0) 
            
            {
                pessoas.Add(p);
            }
            else
            {
                pessoas[index] = p;
            }


            button3_Click(object sender, EventArgs.Empty e);



        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            txtNome.Text = "";
            txtData
            txtta.Text = "";



        }

        private void Listar() 
        {

            lista().Items.Clear();

            foreach (Pessoa p in pessoas) 
            {
                Listar.Items.Add(p.Nome);
            }

        }
    }
}
