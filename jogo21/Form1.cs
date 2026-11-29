using jogo21.classes;

namespace jogo21
{
    public partial class Form1 : Form
    {
        private Jogo _jogo;

        public Form1()
        {
            InitializeComponent();
            _jogo = new Jogo();
            AtualizarTela();
        }


        private void btnPedirCarta_Click(object sender, EventArgs e)
        {
            _jogo.JogadorPedeCarta();
            AtualizarTela();
        }

        private async void btnParar_Click(object sender, EventArgs e)
        {
            
            btnPedirCarta.Enabled = false;
            btnParar.Enabled = false;
            btnReiniciar.Enabled = false;

            _jogo.JogadorPara();
            AtualizarTela();            
            await Task.Delay(1000);     

            while (_jogo.BancaJogarPasso())
            {
                AtualizarTela();        
                await Task.Delay(1000);
            }

            AtualizarTela();            
            btnReiniciar.Enabled = true;
        }

        private void btnReiniciar_Click(object sender, EventArgs e)
        {
            _jogo.IniciarPartida();
            AtualizarTela();
        }


        private void AtualizarTela()
        {

            DesenharMao(flpJogador, _jogo.Jogador.Mao, false);
            lblPontosJogador.Text = "Pontos: " + _jogo.Jogador.CalcularPontos();


            bool esconderSegunda = !_jogo.JogoTerminou && !_jogo.VezDaBanca;
            DesenharMao(flpBanca, _jogo.Banca.Mao, esconderSegunda);

            if (_jogo.JogoTerminou || _jogo.VezDaBanca)
                lblPontosBanca.Text = "Pontos: " + _jogo.Banca.CalcularPontos();
            else
                lblPontosBanca.Text = "Pontos: ?";


            lblResultado.Text = _jogo.Resultado;
            btnPedirCarta.Enabled = !_jogo.JogoTerminou && !_jogo.VezDaBanca;
            btnParar.Enabled = !_jogo.JogoTerminou && !_jogo.VezDaBanca;
        }

        private void DesenharMao(FlowLayoutPanel painel, List<Carta> mao, bool esconderSegunda)
        {
            painel.Controls.Clear();

            for (int i = 0; i < mao.Count; i++)
            {
                PictureBox pb = new PictureBox();
                pb.Size = new Size(80, 115);
                pb.SizeMode = PictureBoxSizeMode.Zoom;

                if (esconderSegunda && i == 1)
                {
                    pb.Image = Image.FromFile(
                        Path.Combine(Application.StartupPath, "Imagens", "back-black.png"));
                }
                else
                {
                    pb.Image = Image.FromFile(mao[i].ObterCaminhoImagem());
                }

                painel.Controls.Add(pb);
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}