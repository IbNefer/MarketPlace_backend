using Application.Contracts.Stats;
using Application.DTOs.Response.SystemStats;
using AutoMapper;
using Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services.Stats
{
    public class PublicSystemService(IUnitOfWork _unitOfWork, IMapper _mapper) : IPublicSystemService
    {
        private static readonly DateTime _startTime = DateTime.UtcNow;

        public async Task<PublicSystemStatsDTO> GetPublicSystemStatsAsync()
        {
            var contributors = await _unitOfWork.Contributors.GetAllAsync();
            var totalContributors = contributors.Count();

            var resources = await _unitOfWork.Ressources.GetByFilterAsync(r => r.StatusId == 2);
            var approvedUnsold = resources.Count();

            var uptimeSpan = DateTime.UtcNow - _startTime;

            string formattedUptime = string.Format("{0}d {1:D2}h {2:D2}m",
                uptimeSpan.Days,
                uptimeSpan.Hours,
                uptimeSpan.Minutes);

            return new PublicSystemStatsDTO
            {
                TotalContributors = totalContributors,
                ApprovedUnsoldResources = approvedUnsold,
                Uptime = formattedUptime
            };
        }
    }
}
