using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Windows.Forms;

namespace jogo21.classes
{
    internal class Baralho
    {
        private List<Carta> _cartas;
        private Random _random;

        public Baralho()
        {
            _cartas = new List<Carta>();
            _random = new Random();
            CriarBaralho();
            Embaralhar();
        }

        private void CriarBaralho()
        {
            string[] naipes = { "Copas", "Ouros", "Paus", "Espadas" };
            string[] valores = { "2", "3", "4", "5", "6", "7", "8", "9", "10", "J", "Q", "K", "A" };

            foreach (string naipe in naipes)
            {
                foreach (string valor in valores)
                {
                    _cartas.Add(new Carta(valor, naipe));
                }
            }
        }

        public void Embaralhar()
        {
            for (int i = _cartas.Count - 1; i > 0; i--)
            {
                int j = _random.Next(i + 1);
                Carta temp = _cartas[i];
                _cartas[i] = _cartas[j];
                _cartas[j] = temp;
            }
        }

        public Carta ComprarCarta()
        {
            Carta carta = _cartas[0];
            _cartas.RemoveAt(0);
            return carta;
        }

        public int QuantidadeCartas
        {
            get { return _cartas.Count; }
        }
    }

}       

