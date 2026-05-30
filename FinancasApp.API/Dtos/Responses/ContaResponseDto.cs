namespace FinancasApp.API.Dtos.Responses {
    public record ContaResponseDto(

        Guid id,
        string nome,
        DateOnly data,
        double valor,
        int tipo,
        bool pago,
        CategoriaResponseDto categoria

        );
}
