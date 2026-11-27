using LojaApiDesafio.Dominain.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LojaApiDesafio.Data.Mapping
{
    public class PedidoMap : IEntityTypeConfiguration<Pedido>
    {
        public void Configure(EntityTypeBuilder<Pedido> builder)
        {
            builder.ToTable("tb_Pedido");

            builder.HasKey(p => p.Id);

            builder.Property(p => p.DataCriacao)
                .IsRequired();

            builder.Property(p => p.ClienteNome)
                .IsRequired()
                .HasMaxLength(150);

            builder.Property(p => p.ClienteEmail)
                .IsRequired()
                .HasMaxLength(180);

            builder.Property(p => p.ValorTotal)
                .HasColumnType("decimal(18,2)")
                .IsRequired();

            builder.Property(p => p.Status)
                .IsRequired()
                .HasMaxLength(40);

            builder.Property(p => p.GatewayTransacaoId)
                .HasMaxLength(200);

            // Se a classe ItemPedido tiver a propriedade de navegação "Pedido",
            // você pode trocar .WithOne() por .WithOne(i => i.Pedido)
            builder.HasMany(p => p.Itens)
                .WithOne()
                .HasForeignKey(i => i.PedidoId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}