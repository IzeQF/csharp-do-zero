class Usuario
{
    public string Nome { get; set; }
    public string Email { get; set; }
    public bool Ativo { get; set; }

    public Usuario(string nome, string email)
    {
        Nome = nome;
        Email = email;
        Ativo = true;
    }

    public void Apresentar()
    {
        Console.WriteLine($"Usuário: {Nome} | Email: {Email} | Ativo: {Ativo}");
    }

    public bool EmailValido()
    {
        return Email.Contains("@");
    }
}