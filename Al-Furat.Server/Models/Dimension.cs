using Microsoft.EntityFrameworkCore;

namespace Al_Furat.Server.Models;

[Owned]
public record Dimension(decimal X, decimal Y, decimal Z);
