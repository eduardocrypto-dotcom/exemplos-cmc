using exemplos_cmc;

internal class Program
{
    private static void Main(string[] args)
    {
        Janela janelaDaSala;
        Janela janelaDaCozinha;

        janelaDaSala = new Janela();//Instanciando a Janela da Sala
        janelaDaCozinha = new Janela();//Instanciando a Janela da Cozinha

        janelaDaSala.cor = "Branca";//Atribuindo a cor da Janela da Sala
        janelaDaCozinha.cor = "Preta";//Atribuindo a cor da Janela da Cozinha

        janelaDaSala.mostrarInformacoes();
        janelaDaCozinha.mostrarInformacoes();

        janelaDaSala.altura = 20 ;//Atribuindo a altura da Janela da Sala
        janelaDaCozinha.altura = 35 ;//Atribuindo a altura da Janela da Cozinha

        janelaDaSala.mostrarInformacoes();
        janelaDaCozinha.mostrarInformacoes();



        janelaDaSala.largura = 40;//Atribuindo a largura da Janela da Sala
        janelaDaCozinha.largura = 70 ;//Atribuindo a largura da Janela da Cozinha

        janelaDaSala.mostrarInformacoes();
        janelaDaCozinha.mostrarInformacoes();



        janelaDaSala.material= "vidro temperado";//Atribuindo o material da Janela da Sala
        janelaDaCozinha.material = "vidro temperado";//Atribuindo o material da material da Janela da Cozinha

        janelaDaSala.mostrarInformacoes();
        janelaDaCozinha.mostrarInformacoes();


        janelaDaSala.tipoDeAbertura= "interna";//Atribuindo o tipo de abertura da Janela da Sala
        janelaDaCozinha.tipoDeAbertura = "externa";//Atribuindo o tipo de abertura da  Janela da Cozinha

        janelaDaSala.mostrarInformacoes();
        janelaDaCozinha.mostrarInformacoes();

    }
}
