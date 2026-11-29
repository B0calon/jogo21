using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace jogo21.classes
{
    internal class Jogador
    {
        private string _nome;
        private List<Carta> _mao;

        public Jogador(string nome)
        {
            _nome = nome;
            _mao = new List<Carta>();
        }

        public string Nome
        {
            get { return _nome; }
        }

        public List<Carta> Mao
        {
            get { return new List<Carta>(_mao); }
        }

        public void ReceberCarta(Carta carta)
        {
            _mao.Add(carta);
        }

        public int CalcularPontos()
        {
            int total = 0;
            int quantidadeAses = 0;

            foreach (Carta carta in _mao)
            {
                total += carta.Obtpts();   

                if (carta.Valor == "A")
                {
                    quantidadeAses++;
                }
            }

          
            while (total > 21 && quantidadeAses > 0)
            {
                total -= 10;   
                quantidadeAses--;
            }

            return total;
        }

        public bool Estourou()
        {
            return CalcularPontos() > 21;
        }

        public void LimparMao()
        {
            _mao.Clear();
        }

    }
}
