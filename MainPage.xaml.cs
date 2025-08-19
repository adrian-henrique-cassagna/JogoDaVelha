namespace JogoDaVelha
{
    public partial class MainPage : ContentPage
    {
        int pontoX = 0;
        int pontoO = 0;

        string vez = "X";
        public MainPage()
        {
            InitializeComponent();
        }

        private void Button_Clicked(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            btn.IsEnabled = false;

            if(vez == "X")
            {
                btn.Text = "X";
                vez = "O";
            }
            else
            {
                btn.Text = "O";
                vez = "X";
            }

            // quem se o X ganhou em linhas
            if(btn10.Text == "X" && btn11.Text == "X" && btn12.Text == "X")
            {
                DisplayAlert("Ganhador", "X Ganhou a partida", "Fechar");
                resetar();
                pointx();
            }
            if (btn20.Text == "X" && btn21.Text == "X" && btn22.Text == "X")
            {
                DisplayAlert("Ganhador", "X Ganhou a partida", "Fechar");
                resetar();
                pointx();
            }
            if (btn30.Text == "X" && btn31.Text == "X" && btn32.Text == "X")
            {
                DisplayAlert("Ganhador", "X Ganhou a partida", "Fechar");
                resetar();
                pointx();
            }

            // quem se o X ganhou em colunas
            if (btn10.Text == "X" && btn20.Text == "X" && btn30.Text == "X")
            {
                DisplayAlert("Ganhador", "X Ganhou a partida", "Fechar");
                resetar();
                pointx();
            }
            if (btn11.Text == "X" && btn21.Text == "X" && btn31.Text == "X")
            {
                DisplayAlert("Ganhador", "X Ganhou a partida", "Fechar");
                resetar();
                pointx();
            }
            if (btn12.Text == "X" && btn22.Text == "X" && btn32.Text == "X")
            {
                DisplayAlert("Ganhador", "X Ganhou a partida", "Fechar");
                resetar();
                pointx();
            }

            // quem se o X ganhou em diagonais
            if (btn10.Text == "X" && btn21.Text == "X" && btn32.Text == "X")
            {
                DisplayAlert("Ganhador", "X Ganhou a partida", "Fechar");
                resetar();
                pointx();
            }
            if (btn12.Text == "X" && btn21.Text == "X" && btn30.Text == "X")
            {
                DisplayAlert("Ganhador", "X Ganhou a partida", "Fechar");
                resetar();
                pointx();
            }

            // quem se o O ganhou em linhas
            if (btn10.Text == "O" && btn11.Text == "O" && btn12.Text == "O")
            {
                DisplayAlert("Ganhador", "O Ganhou a partida", "Fechar");
                resetar();
                pointo();
            }
            if (btn20.Text == "O" && btn21.Text == "O" && btn22.Text == "O")
            {
                DisplayAlert("Ganhador", "O Ganhou a partida", "Fechar");
                resetar();
                pointo();
            }
            if (btn30.Text == "O" && btn31.Text == "O" && btn32.Text == "O")
            {
                DisplayAlert("Ganhador", "O Ganhou a partida", "Fechar");
                resetar();
                pointo();
            }

            // quem se o O ganhou em colunas
            if (btn10.Text == "O" && btn20.Text == "O" && btn30.Text == "O")
            {
                DisplayAlert("Ganhador", "O Ganhou a partida", "Fechar");
                pointo();
                resetar();
            }
            if (btn11.Text == "O" && btn21.Text == "O" && btn31.Text == "O")
            {
                DisplayAlert("Ganhador", "O Ganhou a partida", "Fechar");
                resetar();
                pointo();
            }
            if (btn12.Text == "O" && btn22.Text == "O" && btn32.Text == "O")
            {
                DisplayAlert("Ganhador", "O Ganhou a partida", "Fechar");
                resetar();
                pointo();
            }

            // quem se o O ganhou em diagonais
            if (btn10.Text == "O" && btn21.Text == "O" && btn32.Text == "O")
            {
                DisplayAlert("Ganhador", "O Ganhou a partida", "Fechar");
                resetar();
                pointo();
            }
            if (btn12.Text == "O" && btn21.Text == "O" && btn30.Text == "O")
            {
                DisplayAlert("Ganhador", "O Ganhou a partida", "Fechar");
                resetar();
                pointo();
            }

        }

        void resetar()
        {
            btn10.Text = "";
            btn11.Text = "";
            btn12.Text = "";

            btn20.Text = "";
            btn21.Text = "";
            btn22.Text = "";

            btn30.Text = "";
            btn31.Text = "";
            btn32.Text = "";

            btn10.IsEnabled = true;
            btn11.IsEnabled = true;
            btn12.IsEnabled = true;

            btn20.IsEnabled = true;
            btn21.IsEnabled = true;
            btn22.IsEnabled = true;

            btn30.IsEnabled = true;
            btn31.IsEnabled = true;
            btn32.IsEnabled = true;
        }
        void pointx()
        {
            pontoX += 1;
            pointX.Text = $"Pontos X: {pontoX}";
        }
        void pointo()
        {
            pontoO += 1;
            pointO.Text = $"Pontos O: {pontoO}";
        }
    }

}
