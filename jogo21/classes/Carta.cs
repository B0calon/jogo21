using System;
using System.Collections.Generic;
using System.Linq;
using System.Security;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Windows.Forms;

namespace jogo21.classes
{
    internal class Carta
    {
        private string _valor;
        private string _naipe;

        public Carta(string valor, string naipe)
        {
            _valor = valor;
            _naipe = naipe;
        }


        public string Valor
        {
            get
            {
                return _valor;
            }

            set
            {
                _valor = value;
            }

        }


        public string Naipe
        {
            get { return _naipe; }
            set { _naipe = value; }
        }


        public int Obtpts()
        {
            if (_valor == "Q" || _valor == "K" || _valor == "J")
            {
                return 10;
            } else if (_valor == "A")
            {
                return 11;
            }
            return int.Parse(_valor);

        }

        public override string ToString()
        {
            return Valor + " de " + Naipe;
        }

        public string ObterCaminhoImagem()
        {
            string naipeArquivo = "";
            if (_naipe == "Copas") naipeArquivo = "heart";
            else if (_naipe == "Ouros") naipeArquivo = "diamond";
            else if (_naipe == "Paus") naipeArquivo = "club";
            else if (_naipe == "Espadas") naipeArquivo = "spade";

            string valorArquivo = "";
            if (_valor == "A") valorArquivo = "1";
            else if (_valor == "J") valorArquivo = "jack";
            else if (_valor == "Q") valorArquivo = "queen";
            else if (_valor == "K") valorArquivo = "king";
            else valorArquivo = _valor;

            string nomeArquivo = naipeArquivo + "_" + valorArquivo + ".png";

            return Path.Combine(Application.StartupPath, "Imagens", nomeArquivo);
        }

    }



}
