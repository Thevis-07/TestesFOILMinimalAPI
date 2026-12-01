using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TestesFOILMinimalApi.Migrations
{
    /// <summary>
    /// Cadastra as categorias e perguntas do teste Estilos Parentais (mesmos IDs do ambiente antigo).
    /// Idempotente: não sobrescreve registros já existentes.
    /// </summary>
    public partial class SeedEstilosParentais : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(""""
                INSERT INTO categorias_perguntas (id, nome, vale_um, abreviacao, descricao) VALUES ('a8db896d-4db6-4fda-b8d7-514c4a68bdfd', 'Privação emocional', true, 'PE', '') ON CONFLICT (id) DO NOTHING;
                INSERT INTO categorias_perguntas (id, nome, vale_um, abreviacao, descricao) VALUES ('f2c5b4a2-b0ef-4eb5-824d-971e630fd2eb', 'Abandono', false, 'AB', '') ON CONFLICT (id) DO NOTHING;
                INSERT INTO categorias_perguntas (id, nome, vale_um, abreviacao, descricao) VALUES ('10ae7198-5880-41cd-8c14-312dadf37fa3', 'Desconfiança/abuso', false, 'DA', '') ON CONFLICT (id) DO NOTHING;
                INSERT INTO categorias_perguntas (id, nome, vale_um, abreviacao, descricao) VALUES ('25b95984-7ee3-4d66-9477-23f6d7e2ecc6', 'Vulnerabilidade', false, 'VU', '') ON CONFLICT (id) DO NOTHING;
                INSERT INTO categorias_perguntas (id, nome, vale_um, abreviacao, descricao) VALUES ('fdaaee73-7180-41f3-b696-20f5e0d5b2ef', 'Dependência/incompetência', false, 'DI', '') ON CONFLICT (id) DO NOTHING;
                INSERT INTO categorias_perguntas (id, nome, vale_um, abreviacao, descricao) VALUES ('5b979aaf-f2fd-48a0-8d7a-a2abe2413ffd', 'Defectividade/vergonha', false, 'DV', '') ON CONFLICT (id) DO NOTHING;
                INSERT INTO categorias_perguntas (id, nome, vale_um, abreviacao, descricao) VALUES ('4c7975e5-e6ea-44ab-9af8-8d4d1e64e69c', 'Fracasso', false, 'FR', '') ON CONFLICT (id) DO NOTHING;
                INSERT INTO categorias_perguntas (id, nome, vale_um, abreviacao, descricao) VALUES ('471ad7cf-d860-485f-b97e-4ac06a09d2dd', 'Subjugação', false, 'SUB', '') ON CONFLICT (id) DO NOTHING;
                INSERT INTO categorias_perguntas (id, nome, vale_um, abreviacao, descricao) VALUES ('6ec51202-d87b-459b-8445-dcb0d8fd69c5', 'Autossacrifício', false, 'AS', '') ON CONFLICT (id) DO NOTHING;
                INSERT INTO categorias_perguntas (id, nome, vale_um, abreviacao, descricao) VALUES ('6265a38b-6d41-4fff-8b7c-45394b1d6da5', 'Padrões inflexíveis', false, 'PI', '') ON CONFLICT (id) DO NOTHING;
                INSERT INTO categorias_perguntas (id, nome, vale_um, abreviacao, descricao) VALUES ('bf7f656e-4734-4d94-939f-bd2e01aaf003', 'Grandiosidade/arrogo', false, 'GR', '') ON CONFLICT (id) DO NOTHING;
                INSERT INTO categorias_perguntas (id, nome, vale_um, abreviacao, descricao) VALUES ('0e658151-1033-4980-abe7-fd9a9afaafa2', 'Autodisciplina e autocontrole insuficientes', false, 'AI', '') ON CONFLICT (id) DO NOTHING;
                INSERT INTO categorias_perguntas (id, nome, vale_um, abreviacao, descricao) VALUES ('faa465df-3b99-4b2e-9db7-e93f76c2c53e', 'Emaranhamento', false, 'EM', '') ON CONFLICT (id) DO NOTHING;
                INSERT INTO categorias_perguntas (id, nome, vale_um, abreviacao, descricao) VALUES ('7aea0f34-f0c3-41e7-8495-b598c0ce5af7', 'Negativismo', false, 'NP', '') ON CONFLICT (id) DO NOTHING;
                INSERT INTO categorias_perguntas (id, nome, vale_um, abreviacao, descricao) VALUES ('40465fd2-7549-4946-b694-dc035092cc92', 'Inibição emocional', false, 'IE', '') ON CONFLICT (id) DO NOTHING;
                INSERT INTO categorias_perguntas (id, nome, vale_um, abreviacao, descricao) VALUES ('52185de2-9d72-4220-a89b-665216346c5e', 'Postura punitiva', false, 'PP', '') ON CONFLICT (id) DO NOTHING;
                INSERT INTO categorias_perguntas (id, nome, vale_um, abreviacao, descricao) VALUES ('35375a3c-2495-43bf-9757-a229aafc495d', 'Busca de aprovação', false, 'BA', '') ON CONFLICT (id) DO NOTHING;
                INSERT INTO pergunta (id, texto, categoria_pergunta_id, ordem) VALUES ('6d12de05-9bc1-4a54-b3b2-81c3ef367f03', 'Gostava de mim e tratava-me como uma pessoa especial.', 'a8db896d-4db6-4fda-b8d7-514c4a68bdfd', 1) ON CONFLICT (id) DO NOTHING;
                INSERT INTO pergunta (id, texto, categoria_pergunta_id, ordem) VALUES ('8841165c-30ac-496b-aeed-9fe7aa5d5fbd', 'Prestava-me atenção, passando bastante tempo comigo.', 'a8db896d-4db6-4fda-b8d7-514c4a68bdfd', 2) ON CONFLICT (id) DO NOTHING;
                INSERT INTO pergunta (id, texto, categoria_pergunta_id, ordem) VALUES ('21e21c6b-8d89-43f5-8dec-2f30709ab92b', 'Dava-me conselhos e orientações úteis.', 'a8db896d-4db6-4fda-b8d7-514c4a68bdfd', 3) ON CONFLICT (id) DO NOTHING;
                INSERT INTO pergunta (id, texto, categoria_pergunta_id, ordem) VALUES ('630142fd-8601-4e28-ac02-e0e6d4e5d2a1', 'Ouvia-me, compreendia-me e partilhava sentimentos comigo.', 'a8db896d-4db6-4fda-b8d7-514c4a68bdfd', 4) ON CONFLICT (id) DO NOTHING;
                INSERT INTO pergunta (id, texto, categoria_pergunta_id, ordem) VALUES ('05460c82-eb75-444a-8955-f70840028075', 'Era calorosa(o) e fisicamente afetuosa(o).', 'a8db896d-4db6-4fda-b8d7-514c4a68bdfd', 5) ON CONFLICT (id) DO NOTHING;
                INSERT INTO pergunta (id, texto, categoria_pergunta_id, ordem) VALUES ('6a5021df-a4e6-45fa-ae8b-cf1889dbf4aa', 'Morreu ou abandonou a casa permanentemente quando eu era criança.', 'f2c5b4a2-b0ef-4eb5-824d-971e630fd2eb', 6) ON CONFLICT (id) DO NOTHING;
                INSERT INTO pergunta (id, texto, categoria_pergunta_id, ordem) VALUES ('13a71d34-14b4-4eba-accd-4de8625bceb8', 'Tinha mau humor, era imprevisível ou era alcoólica(o).', 'f2c5b4a2-b0ef-4eb5-824d-971e630fd2eb', 7) ON CONFLICT (id) DO NOTHING;
                INSERT INTO pergunta (id, texto, categoria_pergunta_id, ordem) VALUES ('43428918-a1fd-43fd-b954-4d36f7614058', 'Preferia os meus irmãos a mim.', 'f2c5b4a2-b0ef-4eb5-824d-971e630fd2eb', 8) ON CONFLICT (id) DO NOTHING;
                INSERT INTO pergunta (id, texto, categoria_pergunta_id, ordem) VALUES ('0eacc190-5229-4001-bbb1-9fab57179677', 'Isolava-se ou deixava-me sozinho(a) pôr longos períodos de tempo.', 'f2c5b4a2-b0ef-4eb5-824d-971e630fd2eb', 9) ON CONFLICT (id) DO NOTHING;
                INSERT INTO pergunta (id, texto, categoria_pergunta_id, ordem) VALUES ('704f7ec5-ee8c-4751-bbbf-9670f263c351', 'Mentia-me, enganava-me ou traía-me.', '10ae7198-5880-41cd-8c14-312dadf37fa3', 10) ON CONFLICT (id) DO NOTHING;
                INSERT INTO pergunta (id, texto, categoria_pergunta_id, ordem) VALUES ('68a2dda4-80ab-4131-a0e6-11f2b0f87457', 'Abusava física, emocional ou sexualmente de mim.', '10ae7198-5880-41cd-8c14-312dadf37fa3', 11) ON CONFLICT (id) DO NOTHING;
                INSERT INTO pergunta (id, texto, categoria_pergunta_id, ordem) VALUES ('8404643d-aff1-490a-9f8d-59e227cbb7c2', 'Usava-me para satisfazer as suas necessidades emocionais.', '10ae7198-5880-41cd-8c14-312dadf37fa3', 12) ON CONFLICT (id) DO NOTHING;
                INSERT INTO pergunta (id, texto, categoria_pergunta_id, ordem) VALUES ('83c71a14-d849-4a18-b792-bb57f937a43d', 'Parecia ter prazer em magoar os outros.', '10ae7198-5880-41cd-8c14-312dadf37fa3', 13) ON CONFLICT (id) DO NOTHING;
                INSERT INTO pergunta (id, texto, categoria_pergunta_id, ordem) VALUES ('b1077373-2f0d-4654-9e31-2f623fde38b8', 'Preocupava-se excessivamente com o fato de eu poder me magoar.', '25b95984-7ee3-4d66-9477-23f6d7e2ecc6', 14) ON CONFLICT (id) DO NOTHING;
                INSERT INTO pergunta (id, texto, categoria_pergunta_id, ordem) VALUES ('51414d7a-ad7d-4d64-922f-ea1354f9757d', 'Preocupava-se excessivamente com o fato de eu poder ficar doente.', '25b95984-7ee3-4d66-9477-23f6d7e2ecc6', 15) ON CONFLICT (id) DO NOTHING;
                INSERT INTO pergunta (id, texto, categoria_pergunta_id, ordem) VALUES ('6926debf-7ea0-4b0f-a52e-6bfc8c1555ac', 'Era uma pessoa medrosa ou fóbica.', '25b95984-7ee3-4d66-9477-23f6d7e2ecc6', 16) ON CONFLICT (id) DO NOTHING;
                INSERT INTO pergunta (id, texto, categoria_pergunta_id, ordem) VALUES ('aece85d4-4231-40a7-9405-71fe64ea359a', 'Sobreprotegia-me.', '25b95984-7ee3-4d66-9477-23f6d7e2ecc6', 17) ON CONFLICT (id) DO NOTHING;
                INSERT INTO pergunta (id, texto, categoria_pergunta_id, ordem) VALUES ('2de74ea2-23b5-4318-b215-dfbd8f51ddc0', 'Fazia-me sentir que eu não podia confiar nas minhas decisões nem opiniões.', 'fdaaee73-7180-41f3-b696-20f5e0d5b2ef', 18) ON CONFLICT (id) DO NOTHING;
                INSERT INTO pergunta (id, texto, categoria_pergunta_id, ordem) VALUES ('fe332c5b-86d9-4435-bc59-78a52f555618', 'Fazia as coisas pôr mim em vez de me deixar tentar fazê-las sozinho(a).', 'fdaaee73-7180-41f3-b696-20f5e0d5b2ef', 19) ON CONFLICT (id) DO NOTHING;
                INSERT INTO pergunta (id, texto, categoria_pergunta_id, ordem) VALUES ('b6b1ad4a-0a68-4b07-8c69-2a2b4d1fbb3e', 'Tratava-me como se eu fosse mais novo(a) do que realmente era.', 'fdaaee73-7180-41f3-b696-20f5e0d5b2ef', 20) ON CONFLICT (id) DO NOTHING;
                INSERT INTO pergunta (id, texto, categoria_pergunta_id, ordem) VALUES ('3cce2f04-9a7e-46ce-809d-28807ce3a45a', 'Criticava-me bastante.', '5b979aaf-f2fd-48a0-8d7a-a2abe2413ffd', 21) ON CONFLICT (id) DO NOTHING;
                INSERT INTO pergunta (id, texto, categoria_pergunta_id, ordem) VALUES ('dfd575d9-34aa-4962-bbde-9d5bc022ce2d', 'Não me fazia sentir amado(a) ou fazia-me sentir rejeitado(a).', '5b979aaf-f2fd-48a0-8d7a-a2abe2413ffd', 22) ON CONFLICT (id) DO NOTHING;
                INSERT INTO pergunta (id, texto, categoria_pergunta_id, ordem) VALUES ('1526ea3e-7b91-4a53-8040-53ee0ea7e587', 'Tratava-me como se houvesse algo errado comigo.', '5b979aaf-f2fd-48a0-8d7a-a2abe2413ffd', 23) ON CONFLICT (id) DO NOTHING;
                INSERT INTO pergunta (id, texto, categoria_pergunta_id, ordem) VALUES ('2b6a070c-24bb-46fe-8ebb-e1eecca678ab', 'Fazia-me ter vergonha de mim próprio(a) em aspectos importantes.', '5b979aaf-f2fd-48a0-8d7a-a2abe2413ffd', 24) ON CONFLICT (id) DO NOTHING;
                INSERT INTO pergunta (id, texto, categoria_pergunta_id, ordem) VALUES ('978f18bb-4a1d-4e28-9194-3c3e790bf12d', 'Nunca me ensinou a ter disciplina suficiente para ser bem sucedido(a) na escola.', '4c7975e5-e6ea-44ab-9af8-8d4d1e64e69c', 25) ON CONFLICT (id) DO NOTHING;
                INSERT INTO pergunta (id, texto, categoria_pergunta_id, ordem) VALUES ('420fc926-f732-429f-a114-79a01b6dbef1', 'Tratava-me como se eu fosse estúpido(a) ou não tivesse jeito para nada.', '4c7975e5-e6ea-44ab-9af8-8d4d1e64e69c', 26) ON CONFLICT (id) DO NOTHING;
                INSERT INTO pergunta (id, texto, categoria_pergunta_id, ordem) VALUES ('d8e66460-67cb-4900-840d-70eb5dcbdbba', 'No fundo não queria que eu fosse bem sucedido(a).', '4c7975e5-e6ea-44ab-9af8-8d4d1e64e69c', 27) ON CONFLICT (id) DO NOTHING;
                INSERT INTO pergunta (id, texto, categoria_pergunta_id, ordem) VALUES ('802407f8-9d8c-4c1d-997c-85c292997a20', 'Esperava que eu fosse um fracasso na vida.', '4c7975e5-e6ea-44ab-9af8-8d4d1e64e69c', 28) ON CONFLICT (id) DO NOTHING;
                INSERT INTO pergunta (id, texto, categoria_pergunta_id, ordem) VALUES ('7fd82124-3e13-434f-acea-1a045c736d35', 'Tratava-me como se as minhas opiniões ou desejos não contassem.', '471ad7cf-d860-485f-b97e-4ac06a09d2dd', 29) ON CONFLICT (id) DO NOTHING;
                INSERT INTO pergunta (id, texto, categoria_pergunta_id, ordem) VALUES ('cffc640d-b254-4823-bc93-3fbd1623f08e', 'Fazia o que queria, independentemente das minhas necessidades.', '471ad7cf-d860-485f-b97e-4ac06a09d2dd', 30) ON CONFLICT (id) DO NOTHING;
                INSERT INTO pergunta (id, texto, categoria_pergunta_id, ordem) VALUES ('d4bf6dde-d5db-4434-816f-311935cc8d3e', 'Controlava tanto minha vida que eu tinha pouca liberdade de escolha.', '471ad7cf-d860-485f-b97e-4ac06a09d2dd', 31) ON CONFLICT (id) DO NOTHING;
                INSERT INTO pergunta (id, texto, categoria_pergunta_id, ordem) VALUES ('bff0f4a4-6673-4825-baec-090ced4f7f86', 'Tudo tinha que ser como ela(e) queria.', '471ad7cf-d860-485f-b97e-4ac06a09d2dd', 32) ON CONFLICT (id) DO NOTHING;
                INSERT INTO pergunta (id, texto, categoria_pergunta_id, ordem) VALUES ('9c3b9f80-6de8-45df-9a82-f39c826f7ef5', 'Sacrificava as suas necessidades para o bem da família.', '6ec51202-d87b-459b-8445-dcb0d8fd69c5', 33) ON CONFLICT (id) DO NOTHING;
                INSERT INTO pergunta (id, texto, categoria_pergunta_id, ordem) VALUES ('827e98ae-4d8f-41eb-8c62-b51955d38519', 'Era incapaz de lidar com a maior parte das responsabilidades diárias, de maneira que eu tinha que fazer mais que a minha parte.', '6ec51202-d87b-459b-8445-dcb0d8fd69c5', 34) ON CONFLICT (id) DO NOTHING;
                INSERT INTO pergunta (id, texto, categoria_pergunta_id, ordem) VALUES ('58d77e9b-8b30-4952-9c72-f2b24a95232d', 'Era bastante infeliz e apoiava-se em mim para a (o) confortar e compreender.', '6ec51202-d87b-459b-8445-dcb0d8fd69c5', 35) ON CONFLICT (id) DO NOTHING;
                INSERT INTO pergunta (id, texto, categoria_pergunta_id, ordem) VALUES ('407eb71c-3fac-493f-ac8d-e3b6c8fd0ec1', 'Fazia-me sentir que eu era forte e que devia cuidar dos outros.', '6ec51202-d87b-459b-8445-dcb0d8fd69c5', 36) ON CONFLICT (id) DO NOTHING;
                INSERT INTO pergunta (id, texto, categoria_pergunta_id, ordem) VALUES ('adc1f6fa-be5a-4137-a8c4-04cd6d62c8a6', 'Tinha expectativas muito elevadas em relação a si própria (o).', '6265a38b-6d41-4fff-8b7c-45394b1d6da5', 37) ON CONFLICT (id) DO NOTHING;
                INSERT INTO pergunta (id, texto, categoria_pergunta_id, ordem) VALUES ('e1b81034-3790-4db9-8734-0cc7aa100045', 'Esperava que eu fizesse sempre o meu melhor.', '6265a38b-6d41-4fff-8b7c-45394b1d6da5', 38) ON CONFLICT (id) DO NOTHING;
                INSERT INTO pergunta (id, texto, categoria_pergunta_id, ordem) VALUES ('ef0b057d-d89f-4c1f-a49e-1e60431cc0dd', 'Era perfeccionista em muitas áreas; as coisas tinham que ser daquela maneira e não doutra.', '6265a38b-6d41-4fff-8b7c-45394b1d6da5', 39) ON CONFLICT (id) DO NOTHING;
                INSERT INTO pergunta (id, texto, categoria_pergunta_id, ordem) VALUES ('e5851cc6-e7a9-4cd6-8cc6-7e6203f702c2', 'Fazia-me sentir que quase nada do que eu fazia era suficientemente bom.', '6265a38b-6d41-4fff-8b7c-45394b1d6da5', 40) ON CONFLICT (id) DO NOTHING;
                INSERT INTO pergunta (id, texto, categoria_pergunta_id, ordem) VALUES ('767a4a55-f178-4638-a91a-2bf0868106c5', 'Tinha regras rígidas e estritas acerca do que era correto e do que era errado.', '6265a38b-6d41-4fff-8b7c-45394b1d6da5', 41) ON CONFLICT (id) DO NOTHING;
                INSERT INTO pergunta (id, texto, categoria_pergunta_id, ordem) VALUES ('bc28af80-e56f-4836-bb1c-6dd01900503f', 'Ficava impaciente se as coisas não fossem feitas da forma adequada ou suficientemente rápida.', '6265a38b-6d41-4fff-8b7c-45394b1d6da5', 42) ON CONFLICT (id) DO NOTHING;
                INSERT INTO pergunta (id, texto, categoria_pergunta_id, ordem) VALUES ('2bb0a5fb-8927-4e0d-a766-746fecb2c53e', 'Dava mais importância ao fazer as coisas bem do que ao divertir-se ou relaxar.', '6265a38b-6d41-4fff-8b7c-45394b1d6da5', 43) ON CONFLICT (id) DO NOTHING;
                INSERT INTO pergunta (id, texto, categoria_pergunta_id, ordem) VALUES ('9b43bc1f-0107-4efd-81cf-015629f39f18', 'Estragou-me com mimos ou era demasiado indulgente em muitos aspectos.', 'bf7f656e-4734-4d94-939f-bd2e01aaf003', 44) ON CONFLICT (id) DO NOTHING;
                INSERT INTO pergunta (id, texto, categoria_pergunta_id, ordem) VALUES ('35552f3d-9e83-429e-8b71-3890b8dfa033', 'Fazia-me sentir que eu era especial, melhor que a maioria das outras pessoas.', 'bf7f656e-4734-4d94-939f-bd2e01aaf003', 45) ON CONFLICT (id) DO NOTHING;
                INSERT INTO pergunta (id, texto, categoria_pergunta_id, ordem) VALUES ('1d61d32b-51f8-4325-bd6a-7dfa1745169a', 'Era exigente, esperava que as coisas corressem à sua maneira.', 'bf7f656e-4734-4d94-939f-bd2e01aaf003', 46) ON CONFLICT (id) DO NOTHING;
                INSERT INTO pergunta (id, texto, categoria_pergunta_id, ordem) VALUES ('e3209de8-5d75-4b5d-97a5-f3562629c2b5', 'Não me ensinou que eu tinha responsabilidades para com os outros.', 'bf7f656e-4734-4d94-939f-bd2e01aaf003', 47) ON CONFLICT (id) DO NOTHING;
                INSERT INTO pergunta (id, texto, categoria_pergunta_id, ordem) VALUES ('44a9ffa1-7202-4a16-9316-925186d17fa7', 'Forneceu-me muito pouca disciplina ou limites.', '0e658151-1033-4980-abe7-fd9a9afaafa2', 48) ON CONFLICT (id) DO NOTHING;
                INSERT INTO pergunta (id, texto, categoria_pergunta_id, ordem) VALUES ('7ed7062a-7cf3-4fb3-8eee-298968e6d71b', 'Estabeleceu-me poucas regras ou responsabilidades.', '0e658151-1033-4980-abe7-fd9a9afaafa2', 49) ON CONFLICT (id) DO NOTHING;
                INSERT INTO pergunta (id, texto, categoria_pergunta_id, ordem) VALUES ('e415b908-8830-40d5-a776-c83537dd486a', 'Permitia-me ficar muito zangado(a) ou perder o controle.', '0e658151-1033-4980-abe7-fd9a9afaafa2', 50) ON CONFLICT (id) DO NOTHING;
                INSERT INTO pergunta (id, texto, categoria_pergunta_id, ordem) VALUES ('07739efa-9704-4bc0-ae9d-a36b3dc2438e', 'Era uma pessoa indisciplinada.', '0e658151-1033-4980-abe7-fd9a9afaafa2', 51) ON CONFLICT (id) DO NOTHING;
                INSERT INTO pergunta (id, texto, categoria_pergunta_id, ordem) VALUES ('2fe68301-59eb-4d80-966c-5e6f0b6e22ee', 'Éramos tão chegados que nos compreendíamos um ao outro de uma maneira quase perfeita.', 'faa465df-3b99-4b2e-9db7-e93f76c2c53e', 52) ON CONFLICT (id) DO NOTHING;
                INSERT INTO pergunta (id, texto, categoria_pergunta_id, ordem) VALUES ('08c5535b-0b9c-4e14-9b6c-46cef533cd23', 'Eu sentia que não tinha individualidade suficiente, não me sentindo eu próprio separado dela(e).', 'faa465df-3b99-4b2e-9db7-e93f76c2c53e', 53) ON CONFLICT (id) DO NOTHING;
                INSERT INTO pergunta (id, texto, categoria_pergunta_id, ordem) VALUES ('a8e86b23-0f44-4a3b-9177-82a74915aa32', 'Ao longo do meu crescimento, tinha a sensação que não tinha o meu próprio sentido de orientação de tal forma estava ligado a ela (e).', 'faa465df-3b99-4b2e-9db7-e93f76c2c53e', 54) ON CONFLICT (id) DO NOTHING;
                INSERT INTO pergunta (id, texto, categoria_pergunta_id, ordem) VALUES ('6dbd3abb-1bba-4b9d-92a1-f662acd7764b', 'Eu sentia que nos magoaríamos um ao outro se algum de nós se afastasse do outro.', 'faa465df-3b99-4b2e-9db7-e93f76c2c53e', 55) ON CONFLICT (id) DO NOTHING;
                INSERT INTO pergunta (id, texto, categoria_pergunta_id, ordem) VALUES ('72a94ddb-f8b4-4e07-8693-fd949eb36601', 'Preocupava-me muito com os problemas financeiros da família.', '7aea0f34-f0c3-41e7-8495-b598c0ce5af7', 56) ON CONFLICT (id) DO NOTHING;
                INSERT INTO pergunta (id, texto, categoria_pergunta_id, ordem) VALUES ('e05013f7-b2fd-4ef2-88a2-d4cf3f5f3c74', 'Fazia-me sentir que se eu cometesse um erro, mesmo que pequeno, algo de mal poderia acontecer.', '7aea0f34-f0c3-41e7-8495-b598c0ce5af7', 57) ON CONFLICT (id) DO NOTHING;
                INSERT INTO pergunta (id, texto, categoria_pergunta_id, ordem) VALUES ('5ce0610c-cd61-4410-9bdd-e95aa40e2fe7', 'Tinha uma perspectiva pessimista, esperava freqüentemente o pior resultado.', '7aea0f34-f0c3-41e7-8495-b598c0ce5af7', 58) ON CONFLICT (id) DO NOTHING;
                INSERT INTO pergunta (id, texto, categoria_pergunta_id, ordem) VALUES ('ca280e72-6f4d-4bad-9b23-86b9c640fa90', 'Focava-se nos aspectos negativos da vida ou nas coisas que estavam a correr mal.', '7aea0f34-f0c3-41e7-8495-b598c0ce5af7', 59) ON CONFLICT (id) DO NOTHING;
                INSERT INTO pergunta (id, texto, categoria_pergunta_id, ordem) VALUES ('fe236a81-7332-499a-a781-8a8f8bdae874', 'Tinha que ter tudo sob controle.', '40465fd2-7549-4946-b694-dc035092cc92', 60) ON CONFLICT (id) DO NOTHING;
                INSERT INTO pergunta (id, texto, categoria_pergunta_id, ordem) VALUES ('b9c15f3a-d37a-4b79-bcae-09d200c778b3', 'Sentia-se desconfortável ao exprimir afeto ou vulnerabilidade.', '40465fd2-7549-4946-b694-dc035092cc92', 61) ON CONFLICT (id) DO NOTHING;
                INSERT INTO pergunta (id, texto, categoria_pergunta_id, ordem) VALUES ('01e9adff-145c-479d-bafe-b55b36ba261c', 'Era estruturada(o) e organizada(o), preferia o que era habitual a mudança.', '40465fd2-7549-4946-b694-dc035092cc92', 62) ON CONFLICT (id) DO NOTHING;
                INSERT INTO pergunta (id, texto, categoria_pergunta_id, ordem) VALUES ('5c92ffb2-f2b3-49e9-8728-7e6c07ca8e38', 'Raramente expressava raiva.', '40465fd2-7549-4946-b694-dc035092cc92', 63) ON CONFLICT (id) DO NOTHING;
                INSERT INTO pergunta (id, texto, categoria_pergunta_id, ordem) VALUES ('83c6ffc6-9527-40e4-acca-3692965c8878', 'Era reservada(o), raramente discutia os seus sentimentos.', '40465fd2-7549-4946-b694-dc035092cc92', 64) ON CONFLICT (id) DO NOTHING;
                INSERT INTO pergunta (id, texto, categoria_pergunta_id, ordem) VALUES ('a6ad19db-2ab2-4114-b227-cf9cde90fb00', 'Zangar-se-ia ou seria bastante crítica(o) se eu fizesse algo errado.', '52185de2-9d72-4220-a89b-665216346c5e', 65) ON CONFLICT (id) DO NOTHING;
                INSERT INTO pergunta (id, texto, categoria_pergunta_id, ordem) VALUES ('cd8b78ec-47a2-46c4-aa2a-9a157b054288', 'Punir-me-ia se eu fizesse algo errado.', '52185de2-9d72-4220-a89b-665216346c5e', 66) ON CONFLICT (id) DO NOTHING;
                INSERT INTO pergunta (id, texto, categoria_pergunta_id, ordem) VALUES ('31ae10cd-67e8-4d4e-ad5b-e2126bd82460', 'Chamar-me-ia nomes (como pôr exemplo "estúpido" ou "idiota") se eu cometesse algum erro.', '52185de2-9d72-4220-a89b-665216346c5e', 67) ON CONFLICT (id) DO NOTHING;
                INSERT INTO pergunta (id, texto, categoria_pergunta_id, ordem) VALUES ('b73d9fcf-4148-4245-a9f5-4c747090f401', 'Culpava as pessoas quando as coisas corriam mal.', '52185de2-9d72-4220-a89b-665216346c5e', 68) ON CONFLICT (id) DO NOTHING;
                INSERT INTO pergunta (id, texto, categoria_pergunta_id, ordem) VALUES ('b2b35d1b-bc0b-4b6d-9ee0-1b2b3d3c2b9b', 'Preocupava-se com as aparências e o status social.', '35375a3c-2495-43bf-9757-a229aafc495d', 69) ON CONFLICT (id) DO NOTHING;
                INSERT INTO pergunta (id, texto, categoria_pergunta_id, ordem) VALUES ('f9f3f9d0-0f6e-4c1a-9e4e-a9b7b1ab8a2a', 'Dava muita importância ao sucesso e à competição.', '35375a3c-2495-43bf-9757-a229aafc495d', 70) ON CONFLICT (id) DO NOTHING;
                INSERT INTO pergunta (id, texto, categoria_pergunta_id, ordem) VALUES ('d447e59c-ed87-477f-811e-66691470ef79', 'Preocupava-se com o que os outros pensariam dela(e) pôr causa do meu comportamento.', '35375a3c-2495-43bf-9757-a229aafc495d', 71) ON CONFLICT (id) DO NOTHING;
                INSERT INTO pergunta (id, texto, categoria_pergunta_id, ordem) VALUES ('4b95822d-c43d-4705-be38-84b9fbe21509', 'Parecia dar-me mais atenção quando eu sobressaia.', '35375a3c-2495-43bf-9757-a229aafc495d', 72) ON CONFLICT (id) DO NOTHING;
                SELECT setval(pg_get_serial_sequence('pergunta','ordem'), GREATEST((SELECT COALESCE(MAX(ordem),1) FROM pergunta), 1));
                """");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(""""
                DELETE FROM pergunta WHERE id = '6d12de05-9bc1-4a54-b3b2-81c3ef367f03';
                DELETE FROM pergunta WHERE id = '8841165c-30ac-496b-aeed-9fe7aa5d5fbd';
                DELETE FROM pergunta WHERE id = '21e21c6b-8d89-43f5-8dec-2f30709ab92b';
                DELETE FROM pergunta WHERE id = '630142fd-8601-4e28-ac02-e0e6d4e5d2a1';
                DELETE FROM pergunta WHERE id = '05460c82-eb75-444a-8955-f70840028075';
                DELETE FROM pergunta WHERE id = '6a5021df-a4e6-45fa-ae8b-cf1889dbf4aa';
                DELETE FROM pergunta WHERE id = '13a71d34-14b4-4eba-accd-4de8625bceb8';
                DELETE FROM pergunta WHERE id = '43428918-a1fd-43fd-b954-4d36f7614058';
                DELETE FROM pergunta WHERE id = '0eacc190-5229-4001-bbb1-9fab57179677';
                DELETE FROM pergunta WHERE id = '704f7ec5-ee8c-4751-bbbf-9670f263c351';
                DELETE FROM pergunta WHERE id = '68a2dda4-80ab-4131-a0e6-11f2b0f87457';
                DELETE FROM pergunta WHERE id = '8404643d-aff1-490a-9f8d-59e227cbb7c2';
                DELETE FROM pergunta WHERE id = '83c71a14-d849-4a18-b792-bb57f937a43d';
                DELETE FROM pergunta WHERE id = 'b1077373-2f0d-4654-9e31-2f623fde38b8';
                DELETE FROM pergunta WHERE id = '51414d7a-ad7d-4d64-922f-ea1354f9757d';
                DELETE FROM pergunta WHERE id = '6926debf-7ea0-4b0f-a52e-6bfc8c1555ac';
                DELETE FROM pergunta WHERE id = 'aece85d4-4231-40a7-9405-71fe64ea359a';
                DELETE FROM pergunta WHERE id = '2de74ea2-23b5-4318-b215-dfbd8f51ddc0';
                DELETE FROM pergunta WHERE id = 'fe332c5b-86d9-4435-bc59-78a52f555618';
                DELETE FROM pergunta WHERE id = 'b6b1ad4a-0a68-4b07-8c69-2a2b4d1fbb3e';
                DELETE FROM pergunta WHERE id = '3cce2f04-9a7e-46ce-809d-28807ce3a45a';
                DELETE FROM pergunta WHERE id = 'dfd575d9-34aa-4962-bbde-9d5bc022ce2d';
                DELETE FROM pergunta WHERE id = '1526ea3e-7b91-4a53-8040-53ee0ea7e587';
                DELETE FROM pergunta WHERE id = '2b6a070c-24bb-46fe-8ebb-e1eecca678ab';
                DELETE FROM pergunta WHERE id = '978f18bb-4a1d-4e28-9194-3c3e790bf12d';
                DELETE FROM pergunta WHERE id = '420fc926-f732-429f-a114-79a01b6dbef1';
                DELETE FROM pergunta WHERE id = 'd8e66460-67cb-4900-840d-70eb5dcbdbba';
                DELETE FROM pergunta WHERE id = '802407f8-9d8c-4c1d-997c-85c292997a20';
                DELETE FROM pergunta WHERE id = '7fd82124-3e13-434f-acea-1a045c736d35';
                DELETE FROM pergunta WHERE id = 'cffc640d-b254-4823-bc93-3fbd1623f08e';
                DELETE FROM pergunta WHERE id = 'd4bf6dde-d5db-4434-816f-311935cc8d3e';
                DELETE FROM pergunta WHERE id = 'bff0f4a4-6673-4825-baec-090ced4f7f86';
                DELETE FROM pergunta WHERE id = '9c3b9f80-6de8-45df-9a82-f39c826f7ef5';
                DELETE FROM pergunta WHERE id = '827e98ae-4d8f-41eb-8c62-b51955d38519';
                DELETE FROM pergunta WHERE id = '58d77e9b-8b30-4952-9c72-f2b24a95232d';
                DELETE FROM pergunta WHERE id = '407eb71c-3fac-493f-ac8d-e3b6c8fd0ec1';
                DELETE FROM pergunta WHERE id = 'adc1f6fa-be5a-4137-a8c4-04cd6d62c8a6';
                DELETE FROM pergunta WHERE id = 'e1b81034-3790-4db9-8734-0cc7aa100045';
                DELETE FROM pergunta WHERE id = 'ef0b057d-d89f-4c1f-a49e-1e60431cc0dd';
                DELETE FROM pergunta WHERE id = 'e5851cc6-e7a9-4cd6-8cc6-7e6203f702c2';
                DELETE FROM pergunta WHERE id = '767a4a55-f178-4638-a91a-2bf0868106c5';
                DELETE FROM pergunta WHERE id = 'bc28af80-e56f-4836-bb1c-6dd01900503f';
                DELETE FROM pergunta WHERE id = '2bb0a5fb-8927-4e0d-a766-746fecb2c53e';
                DELETE FROM pergunta WHERE id = '9b43bc1f-0107-4efd-81cf-015629f39f18';
                DELETE FROM pergunta WHERE id = '35552f3d-9e83-429e-8b71-3890b8dfa033';
                DELETE FROM pergunta WHERE id = '1d61d32b-51f8-4325-bd6a-7dfa1745169a';
                DELETE FROM pergunta WHERE id = 'e3209de8-5d75-4b5d-97a5-f3562629c2b5';
                DELETE FROM pergunta WHERE id = '44a9ffa1-7202-4a16-9316-925186d17fa7';
                DELETE FROM pergunta WHERE id = '7ed7062a-7cf3-4fb3-8eee-298968e6d71b';
                DELETE FROM pergunta WHERE id = 'e415b908-8830-40d5-a776-c83537dd486a';
                DELETE FROM pergunta WHERE id = '07739efa-9704-4bc0-ae9d-a36b3dc2438e';
                DELETE FROM pergunta WHERE id = '2fe68301-59eb-4d80-966c-5e6f0b6e22ee';
                DELETE FROM pergunta WHERE id = '08c5535b-0b9c-4e14-9b6c-46cef533cd23';
                DELETE FROM pergunta WHERE id = 'a8e86b23-0f44-4a3b-9177-82a74915aa32';
                DELETE FROM pergunta WHERE id = '6dbd3abb-1bba-4b9d-92a1-f662acd7764b';
                DELETE FROM pergunta WHERE id = '72a94ddb-f8b4-4e07-8693-fd949eb36601';
                DELETE FROM pergunta WHERE id = 'e05013f7-b2fd-4ef2-88a2-d4cf3f5f3c74';
                DELETE FROM pergunta WHERE id = '5ce0610c-cd61-4410-9bdd-e95aa40e2fe7';
                DELETE FROM pergunta WHERE id = 'ca280e72-6f4d-4bad-9b23-86b9c640fa90';
                DELETE FROM pergunta WHERE id = 'fe236a81-7332-499a-a781-8a8f8bdae874';
                DELETE FROM pergunta WHERE id = 'b9c15f3a-d37a-4b79-bcae-09d200c778b3';
                DELETE FROM pergunta WHERE id = '01e9adff-145c-479d-bafe-b55b36ba261c';
                DELETE FROM pergunta WHERE id = '5c92ffb2-f2b3-49e9-8728-7e6c07ca8e38';
                DELETE FROM pergunta WHERE id = '83c6ffc6-9527-40e4-acca-3692965c8878';
                DELETE FROM pergunta WHERE id = 'a6ad19db-2ab2-4114-b227-cf9cde90fb00';
                DELETE FROM pergunta WHERE id = 'cd8b78ec-47a2-46c4-aa2a-9a157b054288';
                DELETE FROM pergunta WHERE id = '31ae10cd-67e8-4d4e-ad5b-e2126bd82460';
                DELETE FROM pergunta WHERE id = 'b73d9fcf-4148-4245-a9f5-4c747090f401';
                DELETE FROM pergunta WHERE id = 'b2b35d1b-bc0b-4b6d-9ee0-1b2b3d3c2b9b';
                DELETE FROM pergunta WHERE id = 'f9f3f9d0-0f6e-4c1a-9e4e-a9b7b1ab8a2a';
                DELETE FROM pergunta WHERE id = 'd447e59c-ed87-477f-811e-66691470ef79';
                DELETE FROM pergunta WHERE id = '4b95822d-c43d-4705-be38-84b9fbe21509';
                DELETE FROM categorias_perguntas WHERE id = 'a8db896d-4db6-4fda-b8d7-514c4a68bdfd';
                DELETE FROM categorias_perguntas WHERE id = 'f2c5b4a2-b0ef-4eb5-824d-971e630fd2eb';
                DELETE FROM categorias_perguntas WHERE id = '10ae7198-5880-41cd-8c14-312dadf37fa3';
                DELETE FROM categorias_perguntas WHERE id = '25b95984-7ee3-4d66-9477-23f6d7e2ecc6';
                DELETE FROM categorias_perguntas WHERE id = 'fdaaee73-7180-41f3-b696-20f5e0d5b2ef';
                DELETE FROM categorias_perguntas WHERE id = '5b979aaf-f2fd-48a0-8d7a-a2abe2413ffd';
                DELETE FROM categorias_perguntas WHERE id = '4c7975e5-e6ea-44ab-9af8-8d4d1e64e69c';
                DELETE FROM categorias_perguntas WHERE id = '471ad7cf-d860-485f-b97e-4ac06a09d2dd';
                DELETE FROM categorias_perguntas WHERE id = '6ec51202-d87b-459b-8445-dcb0d8fd69c5';
                DELETE FROM categorias_perguntas WHERE id = '6265a38b-6d41-4fff-8b7c-45394b1d6da5';
                DELETE FROM categorias_perguntas WHERE id = 'bf7f656e-4734-4d94-939f-bd2e01aaf003';
                DELETE FROM categorias_perguntas WHERE id = '0e658151-1033-4980-abe7-fd9a9afaafa2';
                DELETE FROM categorias_perguntas WHERE id = 'faa465df-3b99-4b2e-9db7-e93f76c2c53e';
                DELETE FROM categorias_perguntas WHERE id = '7aea0f34-f0c3-41e7-8495-b598c0ce5af7';
                DELETE FROM categorias_perguntas WHERE id = '40465fd2-7549-4946-b694-dc035092cc92';
                DELETE FROM categorias_perguntas WHERE id = '52185de2-9d72-4220-a89b-665216346c5e';
                DELETE FROM categorias_perguntas WHERE id = '35375a3c-2495-43bf-9757-a229aafc495d';
                """");
        }
    }
}
