namespace FinancasApp.API.Dtos.Requests {
    public record ContaRequestDto(

            string nome,
            DateOnly data,
            double valor,
            int tipo,
            bool pago,
            Guid categoriaId
        );
}
