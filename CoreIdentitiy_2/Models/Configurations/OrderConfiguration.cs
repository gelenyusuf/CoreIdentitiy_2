using CoreIdentitiy_2.Models.Entities;

namespace CoreIdentitiy_2.Models.Configurations
{
    public class OrderConfiguration:BaseConfiguration<Order>
    {
        public override void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<Order> builder)
        {
            base.Configure(builder);
            builder.HasMany(x => x.OrderDetails).WithOne(x => x.Order).HasForeignKey(x => x.OrderID).IsRequired();
        }
    }
}
