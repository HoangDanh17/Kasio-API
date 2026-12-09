using Kasio.Application.ConditionReports;

namespace Kasio.Application.Common.Interfaces;

public interface IConditionReportPdfGenerator
{
    byte[] Generate(ConditionReportPdfModel model);
}
