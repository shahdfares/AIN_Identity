using AIN.Core.Entities.Enums;
using AIN.Core.Entities.Reports;


namespace AIN.Core.Specification.ReportSpecs
{
    public class ReportWithAllSpecs : BaseSpecification<Report, Guid>
    {
        public ReportWithAllSpecs(ReportSpecParams specParams)
            : base(P => 
                        (string.IsNullOrEmpty(specParams.Search) || P.Title.ToLower().Contains(specParams.Search)))
        {

            ApplyInclude();


            // Sort
            if (specParams.Sort.HasValue)
            {
                switch (specParams.Sort)
                {
                    case ReportSort.CreatedAtAsc:
                        AddOrderBy(P => P.CreatedAt);
                        break;

                    case ReportSort.CreatedAtDes:
                        AddOrderByDes(P => P.CreatedAt);
                        break;

                    case ReportSort.TitleAsc:
                        AddOrderBy(P => P.CreatedAt);
                        break;

                    case ReportSort.TitleDes:
                        AddOrderByDes(P => P.CreatedAt);
                        break;

                    default:
                        AddOrderByDes(P => P.CreatedAt);
                        break;
                }
            }

            else
                AddOrderByDes(P => P.CreatedAt);


            // Pagination

            /*
             * Page Size = 5
             * Page Index = 3
             * Skip = 10 
             * Take = 5 in 3 Index
             */


            ApplyPagination(specParams.PageIndex - 1 * specParams.PageSize, specParams.PageSize);

        }

        private void ApplyInclude()
        {

        }

    }
}
