using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MaisonetteAPI.Entities.Configs
{
    public class HouseStateConfig : IEntityTypeConfiguration<HouseState>
    {
        public void Configure(EntityTypeBuilder<HouseState> builder)
        {
            builder.HasKey(hs => hs.Id);
            builder.Property(hs => hs.Id).ValueGeneratedOnAdd();
        }
    }
}
