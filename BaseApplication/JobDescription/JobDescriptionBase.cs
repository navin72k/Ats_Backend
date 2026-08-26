using BusinessModelLayer.EntityDto;
using BusinessModelLayer.Response;
using BusinessService.IService;

namespace BaseApplication.JobDescription
{
    public sealed class JobDescriptionBase
    {
        private readonly IJobDescriptionService _jobDescriptionService;
        private readonly IitemListService _itemListService;

        public JobDescriptionBase(
            IJobDescriptionService jobDescriptionService,
            IitemListService itemListService)
        {
            _jobDescriptionService = jobDescriptionService;
            _itemListService = itemListService;
        }

        public async Task<JobDescriptionApiResponse> GenerateAsync(
            JobDescriptionGenerateDto request,
            CancellationToken cancellationToken = default)
        {
            if (request.ExperienceMin > request.ExperienceMax)
            {
                throw new ArgumentException(
                    "Minimum experience cannot be greater than maximum experience.");
            }

            // These calls are deliberately sequential because the registered lookup services
            // use scoped EF Core contexts, which do not support concurrent operations.
            var companies = (await _itemListService.GetCompanyList()).ToList();
            var departments = (await _itemListService.GetDepartmentList()).ToList();
            var designations = (await _itemListService.GetDesignationList()).ToList();
            var sections = (await _itemListService.GetSectionList()).ToList();
            var locations = (await _itemListService.GetLocationList()).ToList();
            var criticalSkills = (await _itemListService.GetGenericListByType("CriticalSkill")).ToList();
            var softSkills = (await _itemListService.GetGenericListByType("SoftSkill")).ToList();
            var optionalSkills = (await _itemListService.GetGenericListByType("OptionalSkill")).ToList();

            var payload = new JobDescriptionApiPayload
            {
                ExternalJobId = request.ExternalJobId,
                CompanyName = ResolveRequiredName(companies, request.CompanyId, "companyId"),
                DepartmentName = ResolveRequiredName(departments, request.DepartmentId, "departmentId"),
                DesignationName = ResolveRequiredName(designations, request.DesignationId, "designationId"),
                JobTitle = request.JobTitle,
                SectionName = !string.IsNullOrWhiteSpace(request.SectionId)
                    ? ResolveRequiredName(sections, request.SectionId, "sectionId")
                    : string.Empty,
                CriticalSkills = ResolveNames(criticalSkills, request.CriticalSkillIds, "criticalSkillIds"),
                SoftSkills = ResolveNames(softSkills, request.SoftSkillIds, "softSkillIds"),
                OptionalSkills = ResolveNames(optionalSkills, request.OptionalSkillIds, "optionalSkillIds"),
                ExperienceMin = request.ExperienceMin,
                ExperienceMax = request.ExperienceMax,
                Qualification = request.Qualification,
                Location = ResolveRequiredName(locations, request.LocationId, "locationId"),
                EmploymentType = request.EmploymentType,
                WorkMode = request.WorkMode,
                AdditionalInstructions = request.AdditionalInstructions,
                CreatedBy = request.CreatedBy
            };

            return await _jobDescriptionService.GenerateAsync(payload, cancellationToken);
        }

        private static string ResolveRequiredName(
            IEnumerable<ItemListTableDto> items,
            string? id,
            string fieldName)
        {
            var item = items.FirstOrDefault(value => value.Item == id);
            if (item == null || string.IsNullOrWhiteSpace(item.ItemDescription))
            {
                throw new ArgumentException($"Invalid {fieldName}: {id}.");
            }

            return item.ItemDescription.Trim();
        }

        private static IReadOnlyCollection<string> ResolveNames(
            IEnumerable<ItemListTableDto> items,
            IReadOnlyCollection<string?> ids,
            string fieldName)
        {
            if (ids.Count == 0)
            {
                return [];
            }

            var lookup = items
                .Where(item =>
                    !string.IsNullOrWhiteSpace(item.Item) &&
                    !string.IsNullOrWhiteSpace(item.ItemDescription))
                .GroupBy(item => item.Item!)
                .ToDictionary(group => group.Key, group => group.First().ItemDescription!.Trim());

            var distinctIds = ids.Distinct().ToArray();
            if (distinctIds.Any(string.IsNullOrWhiteSpace))
            {
                throw new ArgumentException($"Invalid {fieldName}: ID cannot be null or empty.");
            }

            var validIds = distinctIds.Select(id => id!).ToArray();
            var missingIds = validIds.Where(id => !lookup.ContainsKey(id)).ToArray();
            if (missingIds.Length > 0)
            {
                throw new ArgumentException(
                    $"Invalid {fieldName}: {string.Join(", ", missingIds)}.");
            }

            return validIds.Select(id => lookup[id]).ToArray();
        }
    }
}
