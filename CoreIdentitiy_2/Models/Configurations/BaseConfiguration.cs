using CoreIdentitiy_2.Models.Entities;
using CoreIdentitiy_2.Models.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CoreIdentitiy_2.Models.Configurations
{
    public abstract class BaseConfiguration<T> : IEntityTypeConfiguration<T> where T :class, IEntity
    {
        public virtual void Configure(EntityTypeBuilder<T> builder)
        {
    
        }
    }
}
