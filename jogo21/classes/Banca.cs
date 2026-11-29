using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace jogo21.classes
{
    internal class Banca : Jogador
    {
        public Banca() : base("Banca")
        {
        }

        
        public bool DeveComprar(int pontosJogador)
        {
            int meusPontos = CalcularPontos();

           
            if (meusPontos >= pontosJogador)
            {
                return false;
            }

            return true;
        }
    }

}

