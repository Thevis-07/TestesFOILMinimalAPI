using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TestesFOILMinimalApi.Migrations
{
    /// <inheritdoc />
    /// <summary>
    /// Siglas e descrições das categorias do teste Estilos Parentais (as mesmas do ambiente antigo e do e-mail de resultado).
    /// </summary>
    public partial class AtualizaCategoriasEstilosParentais : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(""""
                UPDATE categorias_perguntas SET abreviacao = 'pe', descricao = 'Pais que eram emocionalmente distantes, frios ou que não conseguiam suprir as necessidades da criança de carinho, empatia e proteção. Eles podiam até cuidar das necessidades físicas, mas falhavam em se conectar emocionalmente, deixando a criança com um sentimento de vazio e solidão.' WHERE id = 'a8db896d-4db6-4fda-b8d7-514c4a68bdfd';
                UPDATE categorias_perguntas SET abreviacao = 'ai', descricao = 'Pais permissivos que não estabeleceram limites, não ensinaram a tolerância à frustração e cederam facilmente aos desejos da criança. A criança não aprendeu a adiar a gratificação ou a lidar com tarefas desconfortáveis para atingir um objetivo maior.' WHERE id = '0e658151-1033-4980-abe7-fd9a9afaafa2';
                UPDATE categorias_perguntas SET abreviacao = 'ei', descricao = 'Pais superenvolvidos, que trataram a criança como uma extensão de si mesmos e sufocaram sua individualidade. Eles podem ter compartilhado informações íntimas em excesso ou se apoiado emocionalmente na criança, dificultando que ela desenvolvesse uma identidade própria e autônoma.' WHERE id = 'faa465df-3b99-4b2e-9db7-e93f76c2c53e';
                UPDATE categorias_perguntas SET abreviacao = 'pr', descricao = 'Pais que valorizavam o desempenho e a perfeição acima de tudo. O amor e o afeto eram condicionais ao sucesso da criança. Havia uma pressão constante por resultados impecáveis e uma forte crítica a qualquer erro, ensinando que "ser bom" não é suficiente, é preciso "ser o melhor".' WHERE id = '6265a38b-6d41-4fff-8b7c-45394b1d6da5';
                UPDATE categorias_perguntas SET abreviacao = 'n/ve', descricao = 'A criança cresceu em um ambiente onde um ou ambos os pais eram cronicamente pessimistas, ansiosos ou reclamões. O foco da família estava sempre nos problemas, perigos e aspectos negativos da vida, e essa visão de mundo foi absorvida pela criança.' WHERE id = '7aea0f34-f0c3-41e7-8495-b598c0ce5af7';
                UPDATE categorias_perguntas SET abreviacao = 'gr', descricao = 'Frequentemente, pais que mimaram a criança, não estabeleceram limites claros ou a trataram como superior aos outros. A criança não aprendeu sobre reciprocidade e respeito mútuo, desenvolvendo a crença de que tem direitos especiais e não precisa seguir as mesmas regras que os demais.' WHERE id = 'bf7f656e-4734-4d94-939f-bd2e01aaf003';
                UPDATE categorias_perguntas SET abreviacao = 'da', descricao = 'A criança sofreu algum tipo de abuso (emocional, físico, verbal ou sexual) por parte dos pais ou de outras figuras importantes. O ambiente era hostil, manipulador ou desonesto, ensinando à criança que não se pode confiar nos outros e que eles irão machucá-la.' WHERE id = '10ae7198-5880-41cd-8c14-312dadf37fa3';
                UPDATE categorias_perguntas SET abreviacao = 'pu', descricao = 'Pais que eram muito severos, intolerantes e punitivos com os erros, tanto os da criança quanto os dos outros. A criança aprende com esse modelo a ser implacável e a acreditar que quem comete erros merece ser duramente castigado.' WHERE id = '52185de2-9d72-4220-a89b-665216346c5e';
                UPDATE categorias_perguntas SET abreviacao = 'ab', descricao = 'Pais que foram instáveis ou ausentes, seja física ou emocionalmente. Isso inclui situações como abandono real, divórcio, morte, ou um cuidador que era emocionalmente imprevisível (uma hora carinhoso, outra hora frio e distante), deixando a criança com uma sensação de que a presença e o afeto não são garantidos.' WHERE id = 'f2c5b4a2-b0ef-4eb5-824d-971e630fd2eb';
                UPDATE categorias_perguntas SET abreviacao = 'vu', descricao = 'Geralmente, pais superprotetores e ansiosos que transmitiram a mensagem de que o mundo é um lugar perigoso. Eles podem ter limitado a autonomia da criança por medo de que algo ruim acontecesse, ou eles próprios eram muito medrosos, servindo de modelo para um comportamento fóbico.' WHERE id = '25b95984-7ee3-4d66-9477-23f6d7e2ecc6';
                UPDATE categorias_perguntas SET abreviacao = 'par', descricao = 'Pais que deram amor e atenção de forma condicional, ou seja, apenas quando a criança correspondia às suas expectativas. A criança aprende que seu valor não é intrínseco, mas depende da aprovação e do reconhecimento que recebe dos outros.' WHERE id = '35375a3c-2495-43bf-9757-a229aafc495d';
                UPDATE categorias_perguntas SET abreviacao = 'ie', descricao = 'Um ambiente familiar onde a expressão de emoções (especialmente raiva, mas também alegria e espontaneidade) era desencorajada, punida ou ignorada. Os pais eram emocionalmente contidos, ensinando à criança que demonstrar sentimentos é inadequado ou um sinal de fraqueza.' WHERE id = '40465fd2-7549-4946-b694-dc035092cc92';
                UPDATE categorias_perguntas SET abreviacao = 'dv', descricao = 'Pais extremamente críticos, rejeitadores ou que comparavam a criança negativamente com os outros. A mensagem central que a criança recebeu foi: "Você não é bom o suficiente" ou "Há algo de errado com você". A crítica era focada no ser da criança, não em seu comportamento.' WHERE id = '5b979aaf-f2fd-48a0-8d7a-a2abe2413ffd';
                UPDATE categorias_perguntas SET abreviacao = 'as', descricao = 'Muitas vezes, a criança foi "parentificada", tendo que assumir responsabilidades de adulto e cuidar das necessidades de um pai frágil, doente ou emocionalmente carente. Ela aprende que seu papel é cuidar dos outros, colocando as necessidades deles sempre à frente das suas.' WHERE id = '6ec51202-d87b-459b-8445-dcb0d8fd69c5';
                UPDATE categorias_perguntas SET abreviacao = 'sb', descricao = 'Pais autoritários, controladores ou dominadores que não permitiam que a criança expressasse suas próprias necessidades, sentimentos ou opiniões. A criança aprendeu que, para evitar conflitos ou punições, era mais seguro reprimir a si mesma e fazer o que os outros queriam.' WHERE id = '471ad7cf-d860-485f-b97e-4ac06a09d2dd';
                UPDATE categorias_perguntas SET abreviacao = 'fr', descricao = 'Semelhante ao anterior, mas com foco no desempenho. Pais que eram críticos em relação às conquistas da criança (na escola, nos esportes), que tinham expectativas irrealistas ou que a rotulavam como "preguiçosa" ou "incapaz". A criança aprende que nunca conseguirá atingir o padrão esperado.' WHERE id = '4c7975e5-e6ea-44ab-9af8-8d4d1e64e69c';
                UPDATE categorias_perguntas SET abreviacao = 'di', descricao = 'Pais que fizeram tudo pela criança, não lhe deram responsabilidades e minaram sua confiança para tomar decisões sozinha. Eles não a prepararam para a vida adulta, tratando-a como se fosse incapaz de lidar com os desafios do dia a dia, o que a fez acreditar nisso.' WHERE id = 'fdaaee73-7180-41f3-b696-20f5e0d5b2ef';
                """");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(""""
                UPDATE categorias_perguntas SET abreviacao = 'False', descricao = '' WHERE id = 'a8db896d-4db6-4fda-b8d7-514c4a68bdfd';
                UPDATE categorias_perguntas SET abreviacao = 'False', descricao = '' WHERE id = '0e658151-1033-4980-abe7-fd9a9afaafa2';
                UPDATE categorias_perguntas SET abreviacao = 'False', descricao = '' WHERE id = 'faa465df-3b99-4b2e-9db7-e93f76c2c53e';
                UPDATE categorias_perguntas SET abreviacao = 'False', descricao = '' WHERE id = '6265a38b-6d41-4fff-8b7c-45394b1d6da5';
                UPDATE categorias_perguntas SET abreviacao = 'False', descricao = '' WHERE id = '7aea0f34-f0c3-41e7-8495-b598c0ce5af7';
                UPDATE categorias_perguntas SET abreviacao = 'False', descricao = '' WHERE id = 'bf7f656e-4734-4d94-939f-bd2e01aaf003';
                UPDATE categorias_perguntas SET abreviacao = 'False', descricao = '' WHERE id = '10ae7198-5880-41cd-8c14-312dadf37fa3';
                UPDATE categorias_perguntas SET abreviacao = 'False', descricao = '' WHERE id = '52185de2-9d72-4220-a89b-665216346c5e';
                UPDATE categorias_perguntas SET abreviacao = 'False', descricao = '' WHERE id = 'f2c5b4a2-b0ef-4eb5-824d-971e630fd2eb';
                UPDATE categorias_perguntas SET abreviacao = 'False', descricao = '' WHERE id = '25b95984-7ee3-4d66-9477-23f6d7e2ecc6';
                UPDATE categorias_perguntas SET abreviacao = 'False', descricao = '' WHERE id = '35375a3c-2495-43bf-9757-a229aafc495d';
                UPDATE categorias_perguntas SET abreviacao = 'False', descricao = '' WHERE id = '40465fd2-7549-4946-b694-dc035092cc92';
                UPDATE categorias_perguntas SET abreviacao = 'False', descricao = '' WHERE id = '5b979aaf-f2fd-48a0-8d7a-a2abe2413ffd';
                UPDATE categorias_perguntas SET abreviacao = 'False', descricao = '' WHERE id = '6ec51202-d87b-459b-8445-dcb0d8fd69c5';
                UPDATE categorias_perguntas SET abreviacao = 'False', descricao = '' WHERE id = '471ad7cf-d860-485f-b97e-4ac06a09d2dd';
                UPDATE categorias_perguntas SET abreviacao = 'False', descricao = '' WHERE id = '4c7975e5-e6ea-44ab-9af8-8d4d1e64e69c';
                UPDATE categorias_perguntas SET abreviacao = 'False', descricao = '' WHERE id = 'fdaaee73-7180-41f3-b696-20f5e0d5b2ef';
                """");
        }
    }
}
