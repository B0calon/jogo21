namespace jogo21
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblTituloBanca = new Label();
            lblPontosBanca = new Label();
            lblTituloJogador = new Label();
            lblPontosJogador = new Label();
            lblResultado = new Label();
            flpBanca = new FlowLayoutPanel();
            flpJogador = new FlowLayoutPanel();
            btnPedirCarta = new Button();
            btnParar = new Button();
            btnReiniciar = new Button();
            SuspendLayout();
            // 
            // lblTituloBanca
            // 
            lblTituloBanca.AutoSize = true;
            lblTituloBanca.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTituloBanca.ForeColor = Color.White;
            lblTituloBanca.Location = new Point(697, 66);
            lblTituloBanca.Name = "lblTituloBanca";
            lblTituloBanca.Size = new Size(51, 21);
            lblTituloBanca.TabIndex = 0;
            lblTituloBanca.Text = "Banca";
            // 
            // lblPontosBanca
            // 
            lblPontosBanca.AutoSize = true;
            lblPontosBanca.ForeColor = SystemColors.ControlLight;
            lblPontosBanca.Location = new Point(697, 113);
            lblPontosBanca.Name = "lblPontosBanca";
            lblPontosBanca.Size = new Size(55, 15);
            lblPontosBanca.TabIndex = 1;
            lblPontosBanca.Text = "Pontos: ?";
            // 
            // lblTituloJogador
            // 
            lblTituloJogador.AutoSize = true;
            lblTituloJogador.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTituloJogador.ForeColor = SystemColors.ControlLight;
            lblTituloJogador.Location = new Point(581, 66);
            lblTituloJogador.Name = "lblTituloJogador";
            lblTituloJogador.Size = new Size(66, 21);
            lblTituloJogador.TabIndex = 2;
            lblTituloJogador.Text = "Jogador";
            // 
            // lblPontosJogador
            // 
            lblPontosJogador.AutoSize = true;
            lblPontosJogador.ForeColor = SystemColors.ControlLight;
            lblPontosJogador.Location = new Point(581, 113);
            lblPontosJogador.Name = "lblPontosJogador";
            lblPontosJogador.Size = new Size(56, 15);
            lblPontosJogador.TabIndex = 3;
            lblPontosJogador.Text = "Pontos: 0";
            // 
            // lblResultado
            // 
            lblResultado.AutoSize = true;
            lblResultado.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblResultado.ForeColor = Color.Yellow;
            lblResultado.Location = new Point(562, 241);
            lblResultado.Name = "lblResultado";
            lblResultado.Size = new Size(0, 25);
            lblResultado.TabIndex = 4;
            // 
            // flpBanca
            // 
            flpBanca.BackColor = Color.Transparent;
            flpBanca.Location = new Point(32, 42);
            flpBanca.Name = "flpBanca";
            flpBanca.Size = new Size(511, 130);
            flpBanca.TabIndex = 5;
            flpBanca.WrapContents = false;
            // 
            // flpJogador
            // 
            flpJogador.BackColor = Color.Transparent;
            flpJogador.Location = new Point(32, 196);
            flpJogador.Name = "flpJogador";
            flpJogador.Size = new Size(511, 130);
            flpJogador.TabIndex = 6;
            flpJogador.WrapContents = false;
            // 
            // btnPedirCarta
            // 
            btnPedirCarta.Location = new Point(562, 189);
            btnPedirCarta.Name = "btnPedirCarta";
            btnPedirCarta.Size = new Size(75, 23);
            btnPedirCarta.TabIndex = 7;
            btnPedirCarta.Text = "Pedir Carta";
            btnPedirCarta.UseVisualStyleBackColor = true;
            btnPedirCarta.Click += btnPedirCarta_Click;
            // 
            // btnParar
            // 
            btnParar.Location = new Point(673, 189);
            btnParar.Name = "btnParar";
            btnParar.Size = new Size(75, 23);
            btnParar.TabIndex = 8;
            btnParar.Text = "Parar";
            btnParar.UseVisualStyleBackColor = true;
            btnParar.Click += btnParar_Click;
            // 
            // btnReiniciar
            // 
            btnReiniciar.Location = new Point(599, 303);
            btnReiniciar.Name = "btnReiniciar";
            btnReiniciar.Size = new Size(124, 23);
            btnReiniciar.TabIndex = 9;
            btnReiniciar.Text = "Reiniciar o Jogo";
            btnReiniciar.UseVisualStyleBackColor = true;
            btnReiniciar.Click += btnReiniciar_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.DarkGreen;
            ClientSize = new Size(884, 611);
            Controls.Add(btnReiniciar);
            Controls.Add(btnParar);
            Controls.Add(btnPedirCarta);
            Controls.Add(flpJogador);
            Controls.Add(flpBanca);
            Controls.Add(lblResultado);
            Controls.Add(lblPontosJogador);
            Controls.Add(lblTituloJogador);
            Controls.Add(lblPontosBanca);
            Controls.Add(lblTituloBanca);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Jogo de 21";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTituloBanca;
        private Label lblPontosBanca;
        private Label lblTituloJogador;
        private Label lblPontosJogador;
        private Label lblResultado;
        private FlowLayoutPanel flpBanca;
        private FlowLayoutPanel flpJogador;
        private Button btnPedirCarta;
        private Button btnParar;
        private Button btnReiniciar;
    }
}
