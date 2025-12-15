using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Restaurante
{
    public partial class frmRestaurante : Form
    {
        public frmRestaurante()
        {
            InitializeComponent();
        }

        private void lblPrato_Click(object sender, EventArgs e)
        {

        }

        private void checkBox3_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void frmRestaurante_Load(object sender, EventArgs e)
        {
            lstIngredientes.Items.Add("Arroz");
            lstIngredientes.Items.Add("Feijão");
            lstIngredientes.Items.Add("Biffe");
            lstIngredientes.Items.Add("Frango");
            lstIngredientes.Items.Add("Batata");
            lstIngredientes.Items.Add("Macarrão");
            lstIngredientes.Items.Add("Tilapia");
            lstIngredientes.Items.Add("Amburguer");
            lstIngredientes.Items.Add("Ovo");
            lstIngredientes.Items.Add("Sushi");

            grbEmbalagem.Enabled = false;

            rbtComerAqui.Checked = true;
            txtNomePrato.Focus();
        }

        private void rbtComerAqui_CheckedChanged(object sender, EventArgs e)
        {
            grbEmbalagem.Enabled = false;
            chkAluminio.Checked = false;
            chkIsopor.Checked = false;
            chkPlastica.Checked = false;
        }

        private void rbtViagem_CheckedChanged(object sender, EventArgs e)
        {
            grbEmbalagem.Enabled = true;
        }

        private void btnFinalizar_Click(object sender, EventArgs e)
        {
            if (lstPrato.Items.Count == 0)
            {
                MessageBox.Show("Atenção... não existe ingredientes adicionais", "Excluir", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (string.IsNullOrEmpty(txtNomePrato.Text))
            {
                MessageBox.Show("Informe o nome do produto");
                txtNomePrato.Focus();
                return;
            }
            MessageBox.Show("Bom Apetite");
            Application.Exit();
        }

        private void btnAdicionar_Click(object sender, EventArgs e)
        {
            if (txtNomePrato.Text == "")
            {
                MessageBox.Show("O nome do prato não pode ser vazio", "ERRO", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtNomePrato.Focus();
                return;
            }
            if (lstIngredientes.SelectedIndex == -1)
            {
                MessageBox.Show("Nenhum ingrediente selecionado!", "ERRO", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (lstPrato.Items.Contains(lstIngredientes.SelectedItem)) // Contains funciona desse jeito, Contains(mais de onde vai vir o item + .SelectedItem)
            {
                if(MessageBox.Show("Ingrediente já adicionado, deseja adicionar outro?", "Ingrediente", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    lstPrato.Items.Add(lstIngredientes.SelectedItem);
                }
                return;
            }
            else
            {
                lstPrato.Items.Add(lstIngredientes.SelectedItem); // Adiciona o ingrediente na lista do prato montado
            }
            txtTotalIngredientes.Text = lstPrato.Items.Count.ToString(); // Faz a contagem que adiciona a quantidade de itens
        }

        private void btnExcluir_Click(object sender, EventArgs e)
        {
            if (lstPrato.Items.Count == 0)
            {
                MessageBox.Show("Nenhum item selecionado", "Prato", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (lstPrato.SelectedIndex != -1)
            {
                lstPrato.Items.RemoveAt(lstPrato.SelectedIndex);
                txtTotalIngredientes.Text = lstPrato.Items.Count.ToString();
            }
            else
            {
                MessageBox.Show("Por favor, selecione o ingrediente!", "Excluir", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            
        }

        private void btnNovoPrato_Click(object sender, EventArgs e)
        {
            txtNomePrato.Focus();
            txtNomePrato.Clear();
            txtTotalIngredientes.Clear();
            lstPrato.Items.Clear();
            rbtComerAqui.Checked = true;
            grbEmbalagem.Enabled = false;
            chkAluminio.Checked = false;
            chkIsopor.Checked = false;
            chkPlastica.Checked = false;
            chkSuco.Checked = false;
            chkRefrigerante.Checked = false;
            chkVinho.Checked = false;
            chkAgua.Checked = false;
            lstIngredientes.SelectedIndex = -1;

        }

        private void btnEspecial_Click(object sender, EventArgs e)
        {
            string ingrediente = Microsoft.VisualBasic.Interaction.InputBox("Dígite o ingrediente especial:", "Ingrediente Especial Food!");
            if (ingrediente.Length > 3)
            {
                lstPrato.Items.Add(ingrediente);
                txtTotalIngredientes.Text = lstPrato.Items.Count.ToString(); // Faz a contagem que adiciona a quantidade de itens
            }
            else
            {
                MessageBox.Show("O ingrediente deve ter no minimo 3 caracteres", "ERRO", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void txtTotalIngredientes_TextChanged(object sender, EventArgs e)
        {

        }

        private void lstPrato_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
