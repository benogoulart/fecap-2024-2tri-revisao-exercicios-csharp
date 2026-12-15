using System;

class Program {
  
	public static void Main (string[] args) {
    
	// 	int[,] m = {
	// 		{2, 3, 5},
	// 		{5, 4, 8},
	// 		{3, 1, 8}
	// 	};

	// 	int det;

	// 	int diag1 = m[0, 0] * m[1, 1] * m[2, 2];
	// 	int diag2 = m[0, 1] * m[1, 2] * m[2, 0];
	// 	int diag3 = m[0, 2] * m[1, 0] * m[2, 1];

	// 	int diag4 = m[0, 2] * m[1, 1] * m[2, 0];
	// 	int diag5 = m[0, 0] * m[1, 2] * m[2, 1];
	// 	int diag6 = m[0, 1] * m[1, 0] * m[2, 2];
	// 	det = diag1 + diag2 + diag3 - diag4 - diag5 - diag6;
	
	// 	Console.WriteLine($"O determinante é {det}");
		
  
	// }
}

/*
Você está desenvolvendo um sistema de geometria para ajudar os alunos a aprender sobre figuras geométricas. Neste sistema, você precisa criar uma classe chamada Circulo que representará um círculo. A classe Circulo deve ter um atributo privado chamado raio, que armazena o raio do círculo.
A área de um círculo é calculada usando a seguinte fórmula:
Area = 𝜋 × raio^2
onde 𝜋 (pi) é uma constante com valor aproximadamente igual a 3,14159, e o raio é a distância do centro do círculo até qualquer ponto na sua borda.
Sua tarefa é implementar a classe Circulo com os seguintes requisitos:
Um construtor que inicialize o atributo raio.
Um método público chamado CalcularArea que retorna a área do círculo como um valor do tipo double.

===========================================================

Exercício : Controle de Acesso aos Atributos
Implemente uma classe ContaBancaria com os atributos titular, saldo e numeroConta. O atributo saldo deve ser privado. Crie métodos públicos para:

Depositar um valor no saldo.
Sacar um valor do saldo (garantindo que o valor do saque não seja maior que o saldo).
Exibir o saldo atual da conta.
Desafio: Adicione uma validação para que o valor depositado ou sacado seja sempre maior que zero.

================================================================================

Exercício: Hierarquia de Veículos
Crie uma superclasse Veiculo com atributos como marca, modelo, ano e métodos como ExibirInformacoes. Depois, crie subclasses Carro e Motocicleta, cada uma com atributos e métodos específicos. Por exemplo, a classe Carro pode ter o atributo quantidadePortas, e a classe Motocicleta pode ter o atributo cilindradas.

Desafio: Implemente um método chamado CalcularIdadeDoVeiculo na superclasse, que calcule a idade do veículo com base no ano de fabricação.

===================================================================================

Crie uma superclasse abstrata Funcionario com um método abstrato CalcularSalario(). Implemente duas subclasses, FuncionarioHorista e FuncionarioMensalista, que estendem Funcionario e implementam o método CalcularSalario() de forma diferente. A classe FuncionarioHorista deve calcular o salário com base no número de horas trabalhadas, enquanto a classe FuncionarioMensalista deve calcular um valor fixo mensal.

Desafio: Crie um método que receba uma lista de objetos Funcionario e calcule o total de salários da empresa, usando polimorfismo para chamar o método correto em cada tipo de funcionário.

====================================================================================

Crie uma superclasse Animal com um método virtual chamado EmitirSom(). Em seguida, crie subclasses Cachorro, Gato e Passaro, cada uma implementando o método EmitirSom() de forma diferente (ex.: latir, miar, cantar).

Desafio: Crie uma lista de objetos Animal, instanciando diferentes subclasses, e percorra a lista chamando EmitirSom() para cada objeto, demonstrando o comportamento polimórfico.

=====================================================================================

Implemente uma classe Produto com os atributos nome, preco e quantidadeEmEstoque. O atributo quantidadeEmEstoque deve ser privado. Crie métodos públicos para:

Adicionar mais unidades ao estoque.
Remover unidades do estoque (garantindo que a quantidade nunca fique negativa).
Consultar a quantidade disponível no estoque.
Desafio: Adicione um método para calcular o valor total dos produtos em estoque (preço * quantidade).

=====================================================================================

Crie uma superclasse Pessoa com os atributos nome, cpf e dataDeNascimento. Em seguida, implemente duas subclasses, Aluno e Professor. A classe Aluno deve ter atributos adicionais como matricula e curso, enquanto a classe Professor deve ter atributos como departamento e salario.

Desafio: Implemente um método ExibirDados na superclasse que seja sobrescrito pelas subclasses, mostrando informações específicas de cada uma.

=====================================================================================

Crie uma superclasse Veiculo com um método Mover(). Implemente subclasses Carro, Bicicleta e Aviao, cada uma com uma implementação diferente do método Mover() (ex.: "O carro está se movendo pelas estradas", "A bicicleta está sendo pedalada", "O avião está voando").

Desafio: Crie um método que receba uma lista de objetos Veiculo e, ao percorrer essa lista, chame o método Mover() para cada objeto, demonstrando o comportamento polimórfico.

=====================================================================================

Implemente uma superclasse Forma com um método abstrato CalcularArea(). Em seguida, implemente as subclasses Retangulo, Circulo e Triangulo, cada uma com a sua própria implementação do método CalcularArea().

Desafio: Crie um método que receba uma lista de objetos Forma e calcule a soma das áreas de todas as formas na lista, utilizando polimorfismo para chamar o método correto em cada caso.

=====================================================================================



*/