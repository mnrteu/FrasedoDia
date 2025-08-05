using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Newtonsoft.Json;

namespace FrasedoDia
{
    public partial class Form1 : Form
    {
        private static readonly HttpClient client = new HttpClient();
        public Form1()
        {
            InitializeComponent();
            btnGerarFrase.Click += btnGerarFrase_Click;
        }

        private async void btnGerarFrase_Click(object sender, EventArgs e)
        {
            string url = "https://estevaorada.com/aulas/api/frases/";
            string resposta = await client.GetStringAsync(url);
            lbldia.Text += "- " + JsonConvert.DeserializeObject<FraseResponse>(resposta).frase + "\n\n";
        }
        public class FraseResponse
        {
            public string frase { get; set; }
        }
    }
}
