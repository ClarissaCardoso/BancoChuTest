namespace BancoChu.Domain.Enums
{
    public enum TransactionType
    {
        Credit = 1,  // Entrada de valor (depósito, transferência recebida)
        Debit = 2    // Saída de valor (saque, transferência enviada)
    }
}