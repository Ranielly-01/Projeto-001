public class Program
{
    public static void Main(string[] args)
    {
        string[,] tabuleiro = new string[3, 3];
        int posicaoLinha, posicaocoluna, gnddjogadas;
        string jogadordavez = "X";

        Console.WriteLine("  |   |  ");
        Console.WriteLine("--|---|--");
        Console.WriteLine("  |   |  ");
        Console.WriteLine("--|---|--");
        Console.WriteLine("  |   |  ");

        do
        {   Console.WriteLine("O jogador da vez, escolha a linha: ");
            posicaoLinha = int.Parse(Console.ReadLine()) - 1;

            Console.WriteLine("O jogador da vez, escolha a coluna: ");
            posicaocoluna = int.Parse(Console.ReadLine()) - 1;

            if (posicaocoluna >= 3 || posicaoLinha >= 3 || posicaocoluna < 0 || posicaoLinha < 0)
            {
                Console.WriteLine("");
                Console.WriteLine("Jogada inválida, tente novamente.");
                Console.WriteLine("");
                continue;
                }
            if (tabuleiro[posicaoLinha, posicaocoluna] == "X" || tabuleiro[posicaoLinha, posicaocoluna] == "O")
            {
                Console.WriteLine("");
                Console.WriteLine("Jogada inválida, tente novamente.");
                Console.WriteLine("");
                continue;
            }
            tabuleiro[posicaoLinha, posicaocoluna] = jogadordavez;
            gnddjogadas = 0;
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    if (tabuleiro[i, j] == "X" || tabuleiro[i, j] == "O")
                    {
                        gnddjogadas++;
                    }
                }
            }
            Console.Clear();
            Console.WriteLine($" {tabuleiro[0, 0]} | {tabuleiro[0, 1]} | {tabuleiro[0, 2]} ");
            Console.WriteLine("---|---|---");
            Console.WriteLine($" {tabuleiro[1, 0]} | {tabuleiro[1, 1]} | {tabuleiro[1, 2]} ");
            Console.WriteLine("---|---|---");
            Console.WriteLine($" {tabuleiro[2, 0]} | {tabuleiro[2, 1]} | {tabuleiro[2, 2]} ");

            if (
                (tabuleiro[0, 0] == jogadordavez && tabuleiro[0, 1] == jogadordavez && tabuleiro[0, 2] == jogadordavez) ||
                (tabuleiro[1, 0] == jogadordavez && tabuleiro[1, 1] == jogadordavez && tabuleiro[1, 2] == jogadordavez) ||
                (tabuleiro[2, 0] == jogadordavez && tabuleiro[2, 1] == jogadordavez && tabuleiro[2, 2] == jogadordavez) ||
                (tabuleiro[0, 0] == jogadordavez && tabuleiro[1, 0] == jogadordavez && tabuleiro[2, 0] == jogadordavez) ||
                (tabuleiro[0, 1] == jogadordavez && tabuleiro[1, 1] == jogadordavez && tabuleiro[2, 1] == jogadordavez) ||
                (tabuleiro[0, 2] == jogadordavez && tabuleiro[1, 2] == jogadordavez && tabuleiro[2, 2] == jogadordavez) ||
                (tabuleiro[0, 0] == jogadordavez && tabuleiro[1, 1] == jogadordavez && tabuleiro[2, 2] == jogadordavez) ||
                (tabuleiro[0, 2] == jogadordavez && tabuleiro[1, 1] == jogadordavez && tabuleiro[2, 0] == jogadordavez)
            )
            {
                Console.WriteLine($"O jogador {jogadordavez} venceu!");
                break;
            }

            if (gnddjogadas == 9)
            {
                Console.WriteLine("Deu velha!");
                break;
            }
            if (jogadordavez == "X")
            {
                jogadordavez = "O";
            }
            else
            {
                jogadordavez = "X";
            }
        } while (true);
    }
}




















