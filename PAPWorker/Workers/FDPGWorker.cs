using AutoMapper;
using Microsoft.EntityFrameworkCore;
using PAP.Domain.DAL;
using PAP.Domain.Models.PAP.Files;
using PAP.Domain.Models.PAP.Request;
using PAPWorker.Dtos;
using PAPWorker.Services;

namespace PAPWorker.Workers
{
    public class FdpgWorker(IServiceProvider serviceProvider, IProposalService apiClient, IMapper mapper, ILogger<FdpgWorker> logger) : BackgroundService
    {
        private readonly IProposalService _apiClient = apiClient;
        private readonly IServiceProvider _serviceProvider = serviceProvider;
        private readonly ILogger<FdpgWorker> _logger = logger;
        private readonly IMapper _mapper = mapper;
        
        private volatile bool _paused = false;
        public bool IsPaused => _paused;

        public void Pause()
        {
            _paused = true;
            _logger.LogInformation("Worker paused.");
        }

        public void Resume()
        {
            _paused = false;
            _logger.LogInformation("Worker resumed.");
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Worker started.");

            while (!stoppingToken.IsCancellationRequested)
            {
                if (_paused)
                {
                    await Task.Delay(5000, stoppingToken);
                    continue;
                }

                _logger.LogInformation("Worker tick");

                try
                {
                    using var scope = _serviceProvider.CreateScope();
                    var _dbContext = scope.ServiceProvider.GetRequiredService<PAPContext>();
                    var _idContext = scope.ServiceProvider.GetRequiredService<IdentityContext>();

                    var requester = await _dbContext.Persons.FirstOrDefaultAsync(p => p.Email.Equals("lukas.steinmann@pap.de"), stoppingToken);
                    var tenant = await _idContext.Tenants.FirstOrDefaultAsync(t => t.Name.Equals("DIZ"), stoppingToken);

                    ArgumentNullException.ThrowIfNull(nameof(tenant));
                    ArgumentNullException.ThrowIfNull(nameof(requester));

                    // wie need here DIZ_REQUESTED AND  "locationState": "DIZ_CHECK",
                    // DIZ
                    // Requested   Active DIZ Check FDPG_CHECK  LOCATION_CHECK + OPEN - DIZ - CHECK

                    var proposalsDto = await _apiClient.GetAllAsync(PanelQuery.DIZ_PENDING, stoppingToken);
                    var importProjects = proposalsDto.ToList();//Where(p => p.LocationState == ProposalDto.LocationStateEnum.DIZCHECK);

                    foreach (var proposal in importProjects)
                    {
                        var proposalDeatilsDto = await _apiClient.GetByIdAsync(proposal.Id, stoppingToken);

                        var prop = _mapper.Map<Project>(proposalDeatilsDto);

                        // if project already exists ignore it

                        // maybe check only projects that were created by the interface for higher performance
                        if (_dbContext.Projects.Any(p => p.Timeline.Any(t => t.Comment!.Contains(proposalDeatilsDto!.Id)))) continue;

                        // create project
                        prop.Requester = requester!;
                        prop.Tenant = tenant!.Id;
                        prop = _dbContext.Projects.Add(prop).Entity;
                        await _dbContext.SaveChangesAsync(stoppingToken);

                        // add timeline entry to project
                        prop.Timeline.Add(new ProjectTimeline
                        {
                            CreationDate = DateTime.UtcNow,
                            Status = prop.Status,
                            Person = prop.Requester,
                            Comment = $"Projekt ({proposalDeatilsDto!.Id}) durch FDPG-Schnittstelle angelegt"
                        });
                        await _dbContext.SaveChangesAsync(stoppingToken);

                        _logger.LogInformation("Project with id {ProjectId} created.", prop.ID);

                        // get upload files
                        foreach (var upload in proposalDeatilsDto!.Uploads)
                        {
                            var fileBytes = await _apiClient.DownloadUploadAsync(proposal.Id, upload.Id, stoppingToken);
                            FileType fileType = upload.Type.Equals("ETHIC_VOTE") ? FileType.EthicsCommittee : FileType.ProjectDescription;
                            
                            if (upload.FileName is { } fn)
                                upload.FileName = fn.Replace("\uFFFD", "");

                            var file = new PAPFile()
                            {
                                UploaderPerson = requester!,
                                FileType = fileType,
                                Content = fileBytes,
                                ContentType = UploadGetDto.MimetypeEnumToJsonValue(upload.Mimetype),
                                FileName = upload.FileName,
                                UploadDate = upload.CreatedAt,
                            };
                            prop.Files.Add(file);

                            await _dbContext.SaveChangesAsync(stoppingToken);
                            _logger.LogInformation("Upload file {FileName} for project {ProjectId} saved.", file.FileName, prop.ID);
                        }

                        // create datarequest
                        var request = _mapper.Map<DataRequest>(proposalDeatilsDto);
                        prop.DataRequests.Add(request);
                        await _dbContext.SaveChangesAsync(stoppingToken);
                    }

                    _logger.LogInformation("Proposals successfully synchronised.");
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error synchronising proposals.");
                }

                await Task.Delay(TimeSpan.FromMinutes(5), stoppingToken);
            }
        }
    }
}
