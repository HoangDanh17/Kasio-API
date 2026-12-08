using Kasio.Application.Leases;

namespace Kasio.Application.Common.Interfaces;

public interface ILeasePdfGenerator
{
    byte[] Generate(LeasePdfModel model);
}
