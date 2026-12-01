using System.Security.Cryptography;

namespace TestesFOILMinimalApi.Helpers;

// Mesmo alfabeto do nanoid usado no backend NestJS, para manter o formato dos hashes já existentes.
public static class HashGenerator
{
    private const string Alfabeto = "useandom26T198340PX75pxJACKVERYMINDBUSHWOLFGQZbfghjklqvwyzrict";

    public static string Gerar(int tamanho) =>
        new(RandomNumberGenerator.GetItems<char>(Alfabeto, tamanho));
}
