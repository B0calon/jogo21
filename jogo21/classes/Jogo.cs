using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace jogo21.classes
{
    internal class Jogo
    {
        private Baralho _baralho;
        private Jogador _jogador;
        private Banca _banca;
        private bool _jogoTerminou;
        private string _resultado;
        private bool _vezDaBanca;


        public bool VezDaBanca
        {
            get { return _vezDaBanca; }
        }

        public Jogo()
        {
            _jogador = new Jogador("Jogador");
            _banca = new Banca();
            IniciarPartida();
        }

        public Jogador Jogador
        {
            get { return _jogador; }
        }

        public Banca Banca
        {
            get { return _banca; }
        }

        public bool JogoTerminou
        {
            get { return _jogoTerminou; }
        }

        public string Resultado
        {
            get { return _resultado; }
        }

        
        public void IniciarPartida()
        {
            _baralho = new Baralho();
            _jogador.LimparMao();
            _banca.LimparMao();
            _jogoTerminou = false;
            _vezDaBanca = false;
            _resultado = "";

            
            _jogador.ReceberCarta(_baralho.ComprarCarta());
            _banca.ReceberCarta(_baralho.ComprarCarta());
            _jogador.ReceberCarta(_baralho.ComprarCarta());
            _banca.ReceberCarta(_baralho.ComprarCarta());
        }

       
        public Carta JogadorPedeCarta()
        {
            if (_jogoTerminou || _vezDaBanca)
            {
                return null;
            }

            Carta carta = _baralho.ComprarCarta();
            _jogador.ReceberCarta(carta);

            if (_jogador.Estourou())
            {
                _jogoTerminou = true;
                _resultado = "Você estourou! A banca venceu.";
            }

            return carta;
        }

        
        public void JogadorPara()
        {
            if (_jogoTerminou)
            {
                return;
            }

            _vezDaBanca = true;
        }

        
        public bool BancaJogarPasso()
        {
            if (_jogoTerminou)
            {
                return false;
            }

            if (_banca.DeveComprar(_jogador.CalcularPontos()))
            {
                _banca.ReceberCarta(_baralho.ComprarCarta());
                return true;
            }

            DefinirVencedor();
            return false;
        }

        private void DefinirVencedor()
        {
            int pontosJogador = _jogador.CalcularPontos();
            int pontosBanca = _banca.CalcularPontos();

            if (_banca.Estourou())
            {
                _resultado = "A banca estourou! Você venceu!";
            }
            else if (pontosJogador > pontosBanca)
            {
                _resultado = "Você venceu!";
            }
            else
            {
                
                _resultado = "A banca venceu.";
            }

            _jogoTerminou = true;
        }
    }

}

